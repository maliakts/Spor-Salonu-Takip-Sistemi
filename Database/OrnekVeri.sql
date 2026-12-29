/* Sunum için örnek üyeler, ödemeler ve giriş - çıkış kayıtları. Yalnızca BİR KEZ eklenir.
   Örnek üyelerin e-postası "@ornek.test" ile biter; silmek için OrnekVeriyiSil.sql çalıştırın. */
IF OBJECT_ID(N'dbo.OrnekVeri', N'U') IS NULL
BEGIN
    SET XACT_ABORT ON;
    BEGIN TRANSACTION;

    CREATE TABLE dbo.OrnekVeri (EklenmeTarihi datetime NOT NULL DEFAULT (GETDATE()));

    DECLARE @bugun date = CAST(GETDATE() AS date);
    DECLARE @ornek TABLE (Sira int, Ad nvarchar(80), Soyad nvarchar(80), Cinsiyet nvarchar(30), GunOnce int, Eposta nvarchar(150));

    INSERT INTO @ornek (Sira, Ad, Soyad, Cinsiyet, GunOnce, Eposta)
    VALUES
        (1, N'Mert', N'Aydın', N'Erkek', 0, N'uye01@ornek.test'),
        (2, N'Elif', N'Koç', N'Kadın', 1, N'uye02@ornek.test'),
        (3, N'Burak', N'Şahin', N'Erkek', 2, N'uye03@ornek.test'),
        (4, N'Ece', N'Yıldız', N'Kadın', 3, N'uye04@ornek.test'),
        (5, N'Can', N'Öztürk', N'Erkek', 5, N'uye05@ornek.test'),
        (6, N'Selin', N'Aksoy', N'Kadın', 6, N'uye06@ornek.test'),
        (7, N'Onur', N'Polat', N'Erkek', 8, N'uye07@ornek.test'),
        (8, N'İrem', N'Güneş', N'Kadın', 9, N'uye08@ornek.test'),
        (9, N'Kaan', N'Doğan', N'Erkek', 11, N'uye09@ornek.test'),
        (10, N'Buse', N'Kurt', N'Kadın', 13, N'uye10@ornek.test'),
        (11, N'Yusuf', N'Acar', N'Erkek', 16, N'uye11@ornek.test'),
        (12, N'Deniz', N'Taş', N'Kadın', 19, N'uye12@ornek.test'),
        (13, N'Oğuz', N'Bulut', N'Erkek', 23, N'uye13@ornek.test'),
        (14, N'Melis', N'Er', N'Kadın', 27, N'uye14@ornek.test'),
        (15, N'Hakan', N'Uçar', N'Erkek', 34, N'uye15@ornek.test'),
        (16, N'Gizem', N'Sarı', N'Kadın', 41, N'uye16@ornek.test'),
        (17, N'Serkan', N'Tunç', N'Erkek', 55, N'uye17@ornek.test'),
        (18, N'Derya', N'Akın', N'Kadın', 70, N'uye18@ornek.test');

    /* ---------- üyeler: paketler sırayla dağıtılır ---------- */
    INSERT INTO dbo.Uyeler (Ad, Soyad, Telefon, Email, DogumTarihi, Cinsiyet, PaketID, AntrenorID, BaslangicTarihi, BitisTarihi)
    SELECT o.Ad, o.Soyad, N'05550000' + RIGHT(N'000' + CAST(o.Sira AS nvarchar(3)), 3), o.Eposta,
           DATEADD(year, -(20 + o.Sira % 12), @bugun), o.Cinsiyet, p.PaketID,
           (SELECT TOP (1) AntrenorID FROM dbo.Antrenorler WHERE Aktif = 1 ORDER BY (AntrenorID + o.Sira) % 3, AntrenorID),
           DATEADD(day, -o.GunOnce, @bugun),
           DATEADD(month, p.SureAy, DATEADD(day, -o.GunOnce, @bugun))
    FROM @ornek o
    JOIN (SELECT PaketID, SureAy,
                 ROW_NUMBER() OVER (ORDER BY PaketID) - 1 AS No,
                 COUNT(*) OVER () AS Adet
          FROM dbo.Paketler WHERE Aktif = 1) p ON p.No = o.Sira % p.Adet;

    /* ---------- her örnek üyenin üyelik ödemesi ---------- */
    INSERT INTO dbo.Odemeler (UyeID, Tarih, Tutar, Yontem, Aciklama)
    SELECT u.UyeID, DATEADD(hour, 10 + u.UyeID % 8, CAST(u.BaslangicTarihi AS datetime2(0))), p.Ucret,
           CASE u.UyeID % 3 WHEN 0 THEN N'Nakit' WHEN 1 THEN N'Kredi Kartı' ELSE N'Havale/EFT' END,
           N'Örnek veri'
    FROM dbo.Uyeler u
    JOIN dbo.Paketler p ON p.PaketID = u.PaketID
    WHERE u.Email LIKE N'%@ornek.test';

    /* ---------- son 6 günün giriş - çıkışları ---------- */
    INSERT INTO dbo.Girisler (UyeID, Tarih, CikisTarihi)
    SELECT u.UyeID, x.Giris, DATEADD(minute, 55 + u.UyeID % 40, x.Giris)
    FROM dbo.Uyeler u
    CROSS JOIN (VALUES (1), (2), (3), (4), (5), (6)) g(Gun)
    CROSS APPLY (SELECT DATEADD(minute, (u.UyeID * 47) % 720,
                        DATEADD(hour, 8, DATEADD(day, -g.Gun, CAST(@bugun AS datetime)))) AS Giris) x
    WHERE u.Email LIKE N'%@ornek.test'
      AND (u.UyeID + g.Gun) % 3 = 0
      AND g.Gun <= DATEDIFF(day, u.BaslangicTarihi, @bugun);

    /* ---------- bugün: 2 kişi içeride, 3 kişi çıkmış ---------- */
    INSERT INTO dbo.Girisler (UyeID, Tarih, CikisTarihi)
    SELECT s.UyeID,
           DATEADD(minute, -(25 * s.No + 20), GETDATE()),
           CASE WHEN s.No <= 2 THEN NULL ELSE DATEADD(minute, 40 - 25 * s.No, GETDATE()) END
    FROM (SELECT UyeID, ROW_NUMBER() OVER (ORDER BY BaslangicTarihi DESC, UyeID) AS No
          FROM dbo.Uyeler
          WHERE Email LIKE N'%@ornek.test' AND BitisTarihi >= @bugun) s
    WHERE s.No <= 5;

    COMMIT TRANSACTION;
END

-- Örnek üyelere de üye numarası ver
UPDATE dbo.Uyeler SET UyeNo = UyeID WHERE UyeNo IS NULL;
