IF DB_ID(N'SporSalonuTakipDB') IS NULL
    CREATE DATABASE SporSalonuTakipDB;
GO

USE SporSalonuTakipDB;
GO

/* ---------- 1) PAKETLER ---------- */
IF OBJECT_ID(N'dbo.Paketler', N'U') IS NULL
CREATE TABLE dbo.Paketler
(
    PaketID   int IDENTITY(1,1) PRIMARY KEY,
    PaketAdi  nvarchar(100) NOT NULL UNIQUE,
    SureAy    int           NOT NULL CHECK (SureAy BETWEEN 1 AND 120),
    Ucret     decimal(18,2) NOT NULL CHECK (Ucret > 0),
    Aciklama  nvarchar(500) NULL,
    Aktif     bit           NOT NULL DEFAULT (1)
);
GO

/* ---------- 2) ANTRENÖRLER ---------- */
IF OBJECT_ID(N'dbo.Antrenorler', N'U') IS NULL
CREATE TABLE dbo.Antrenorler
(
    AntrenorID int IDENTITY(1,1) PRIMARY KEY,
    Ad         nvarchar(80)  NOT NULL,
    Soyad      nvarchar(80)  NOT NULL,
    Telefon    nvarchar(25)  NOT NULL,
    Email      nvarchar(150) NULL,
    Uzmanlik   nvarchar(150) NULL,
    Aciklama   nvarchar(500) NULL,
    Aktif      bit           NOT NULL DEFAULT (1)
);
GO

/* ---------- 3) ÜYELER ---------- */
IF OBJECT_ID(N'dbo.Uyeler', N'U') IS NULL
CREATE TABLE dbo.Uyeler
(
    UyeID           int IDENTITY(1,1) PRIMARY KEY,
    Ad              nvarchar(80)  NOT NULL,
    Soyad           nvarchar(80)  NOT NULL,
    Telefon         nvarchar(25)  NOT NULL,
    Email           nvarchar(150) NULL,
    DogumTarihi     date          NOT NULL,
    Cinsiyet        nvarchar(30)  NOT NULL,
    Adres           nvarchar(250) NULL,
    PaketID         int           NOT NULL REFERENCES dbo.Paketler(PaketID),
    AntrenorID      int           NULL     REFERENCES dbo.Antrenorler(AntrenorID),
    BaslangicTarihi date          NOT NULL,
    BitisTarihi     date          NOT NULL,
    Aktif           bit           NOT NULL DEFAULT (1),
    CONSTRAINT CK_Uyeler_Tarih CHECK (BitisTarihi > BaslangicTarihi)
);
GO

-- Eski sürümden gelen veritabanında Adres kolonu yoksa ekle
IF COL_LENGTH(N'dbo.Uyeler', N'Adres') IS NULL
    ALTER TABLE dbo.Uyeler ADD Adres nvarchar(250) NULL;
GO

/* ---------- 4) ÖDEMELER ---------- */
-- Üye silinince ödemeleri de silinir (ON DELETE CASCADE)
IF OBJECT_ID(N'dbo.Odemeler', N'U') IS NULL
CREATE TABLE dbo.Odemeler
(
    OdemeID  int IDENTITY(1,1) PRIMARY KEY,
    UyeID    int           NOT NULL REFERENCES dbo.Uyeler(UyeID) ON DELETE CASCADE,
    Tarih    datetime2(0)  NOT NULL DEFAULT (SYSDATETIME()),
    Tutar    decimal(18,2) NOT NULL CHECK (Tutar > 0),
    Yontem   nvarchar(30)  NOT NULL CHECK (Yontem IN (N'Nakit', N'Kredi Kartı', N'Havale/EFT')),
    Aciklama nvarchar(500) NULL
);
GO

/* ---------- 5) KULLANICILAR (giriş ekranı) ---------- */
-- Şifre düz metin değil, PBKDF2 ile şifrelenmiş olarak tutulur.
IF OBJECT_ID(N'dbo.Kullanicilar', N'U') IS NULL
CREATE TABLE dbo.Kullanicilar
(
    KullaniciID  int IDENTITY(1,1) PRIMARY KEY,
    KullaniciAdi nvarchar(80)   NOT NULL UNIQUE,
    PasswordHash varbinary(32)  NOT NULL,
    PasswordSalt varbinary(16)  NOT NULL,
    Aktif        bit            NOT NULL DEFAULT (1)
);
GO

/* ---------- 6) ÜYE GÖRÜNÜMÜ (VIEW) ----------
   Üyenin paket adını, antrenörünü, kalan gününü ve DURUMUNU hesaplar.
   Durum kuralı:
     - Aktif = 0                      -> PASİF
     - Bitiş tarihi geçmiş            -> SÜRESİ DOLMUŞ
     - Bitişe 7 gün veya daha az var  -> YAKINDA BİTECEK
     - Diğer                          -> AKTİF
   Programdaki listeler bu görünümü kullanır. */
CREATE OR ALTER VIEW dbo.vUyeler
AS
SELECT
    u.UyeID,
    u.Ad,
    u.Soyad,
    u.Ad + N' ' + u.Soyad AS AdSoyad,
    u.Telefon,
    u.Email,
    u.DogumTarihi,
    u.Cinsiyet,
    u.Adres,
    u.PaketID,
    p.PaketAdi,
    u.AntrenorID,
    ISNULL(a.Ad + N' ' + a.Soyad, N'-') AS AntrenorAdi,
    u.BaslangicTarihi,
    u.BitisTarihi,
    u.Aktif,
    DATEDIFF(day, CAST(GETDATE() AS date), u.BitisTarihi) AS KalanGun,
    CASE
        WHEN u.Aktif = 0                                        THEN N'PASİF'
        WHEN u.BitisTarihi <  CAST(GETDATE() AS date)           THEN N'SÜRESİ DOLMUŞ'
        WHEN u.BitisTarihi <= DATEADD(day, 7, CAST(GETDATE() AS date)) THEN N'YAKINDA BİTECEK'
        ELSE N'AKTİF'
    END AS Durum
FROM dbo.Uyeler u
JOIN dbo.Paketler p         ON p.PaketID    = u.PaketID
LEFT JOIN dbo.Antrenorler a ON a.AntrenorID = u.AntrenorID;
GO

/* ---------- 6b) GİRİŞ - ÇIKIŞ ----------
   Girisler  : salon giriş - çıkış kayıtları
   Üye silinince bu kayıtlar da silinir (ON DELETE CASCADE). */
IF OBJECT_ID(N'dbo.Girisler', N'U') IS NULL
CREATE TABLE dbo.Girisler
(
    GirisID int IDENTITY(1,1) PRIMARY KEY,
    UyeID   int      NOT NULL REFERENCES dbo.Uyeler(UyeID) ON DELETE CASCADE,
    Tarih   datetime NOT NULL DEFAULT (GETDATE())
);
GO

/* ---------- 7) BAŞLANGIÇ VERİLERİ ---------- */

-- Varsayılan giriş:  kullanıcı adı = admin   şifre = 1234
IF NOT EXISTS (SELECT 1 FROM dbo.Kullanicilar WHERE KullaniciAdi = N'admin')
    INSERT dbo.Kullanicilar (KullaniciAdi, PasswordHash, PasswordSalt)
    VALUES (N'admin',
            0x38414976c7689e538ed0144d94c9d9177c49604ce8e10e31f3cf7a65ecf8dddb,
            0xce2a97107a8d3542b99cf63080d002b5);

IF NOT EXISTS (SELECT 1 FROM dbo.Paketler)
BEGIN
    INSERT dbo.Paketler (PaketAdi, SureAy, Ucret, Aciklama) VALUES
    (N'1 Aylık',  1, 1000, N'Başlangıç paketi'),
    (N'Standart', 3, 2700, N'Üç aylık üyelik'),
    (N'Premium',  6, 4800, N'Altı aylık üyelik'),
    (N'Yıllık',  12, 8500, N'Yıllık üyelik');
END

IF NOT EXISTS (SELECT 1 FROM dbo.Antrenorler)
BEGIN
    INSERT dbo.Antrenorler (Ad, Soyad, Telefon, Email, Uzmanlik, Aciklama) VALUES
    (N'Mehmet', N'Kaya',  N'05321234567', N'mehmet@example.com', N'Fitness / Vücut Geliştirme', N'Örnek antrenör'),
    (N'Ayşe',   N'Demir', N'05339876543', N'ayse@example.com',   N'Pilates / Yoga',             N'Örnek antrenör');
END

-- Örnek üyeler ve ödemeleri (sadece hiç üye yoksa eklenir)
IF NOT EXISTS (SELECT 1 FROM dbo.Uyeler)
BEGIN
    DECLARE @bugun date = CAST(GETDATE() AS date);
    DECLARE @paket1 int = (SELECT TOP 1 PaketID FROM dbo.Paketler ORDER BY SureAy);      -- en kısa paket
    DECLARE @paket2 int = (SELECT TOP 1 PaketID FROM dbo.Paketler ORDER BY SureAy DESC); -- en uzun paket
    DECLARE @hoca1  int = (SELECT MIN(AntrenorID) FROM dbo.Antrenorler);
    DECLARE @hoca2  int = (SELECT MAX(AntrenorID) FROM dbo.Antrenorler);
    DECLARE @sure2  int = (SELECT SureAy FROM dbo.Paketler WHERE PaketID = @paket2);

    INSERT dbo.Uyeler (Ad, Soyad, Telefon, Email, DogumTarihi, Cinsiyet, PaketID, AntrenorID, BaslangicTarihi, BitisTarihi)
    VALUES
    (N'Ali',    N'Yılmaz', N'05551112233', N'ali@example.com',  '2000-05-14', N'Erkek', @paket2, @hoca1, DATEADD(day, -20, @bugun), DATEADD(month, @sure2, DATEADD(day, -20, @bugun))), -- aktif
    (N'Zeynep', N'Arslan', N'05552223344', NULL,                '1998-11-02', N'Kadın', @paket1, @hoca2, DATEADD(day, -27, @bugun), DATEADD(month, 1, DATEADD(day, -27, @bugun))),      -- yakında bitecek
    (N'Emre',   N'Çelik',  N'05553334455', N'emre@example.com', '2002-03-21', N'Erkek', @paket1, NULL,   DATEADD(day, -45, @bugun), DATEADD(month, 1, DATEADD(day, -45, @bugun)));      -- süresi dolmuş

    INSERT dbo.Odemeler (UyeID, Tarih, Tutar, Yontem, Aciklama)
    SELECT u.UyeID, u.BaslangicTarihi, p.Ucret, N'Nakit', N'Üyelik ödemesi'
    FROM dbo.Uyeler u JOIN dbo.Paketler p ON p.PaketID = u.PaketID;
END
GO

/* ---------- GİRİŞ KAYITLARINA ÇIKIŞ SAATİ ---------- */
IF COL_LENGTH(N'dbo.Girisler', N'CikisTarihi') IS NULL
    ALTER TABLE dbo.Girisler ADD CikisTarihi datetime NULL;
GO

/* ---------- ÜYE NUMARASI (giriş - çıkışta kullanılır) ----------
   Eski üyelerin numarası aynı kalır; yeni üyelere rastgele 4 haneli numara verilir. */
IF COL_LENGTH(N'dbo.Uyeler', N'UyeNo') IS NULL
    ALTER TABLE dbo.Uyeler ADD UyeNo int NULL;
GO

UPDATE dbo.Uyeler SET UyeNo = UyeID WHERE UyeNo IS NULL;
GO
