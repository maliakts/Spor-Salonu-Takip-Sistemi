using System.Data;
using System.Data.SqlClient;

namespace SporSalonuTakip
{
    /// <summary>
    /// Üyeler ile ilgili veritabanı işlemleri.
    /// Listeleme için veritabanındaki "vUyeler" görünümü kullanılır;
    /// üyenin Durum ve Kalan Gün bilgisi orada hesaplanır.
    /// </summary>
    public static class UyeServisi
    {
        /// <summary>Üye listesi. Ad/soyad/telefona göre arama ve duruma göre filtre.</summary>
        public static DataTable Liste(string arama, string durum)
        {
            return Veritabani.Getir(@"
                SELECT UyeID AS ID, (SELECT UyeNo FROM Uyeler x WHERE x.UyeID = vUyeler.UyeID) AS [Üye No], Ad, Soyad, Telefon, PaketAdi AS Paket, AntrenorAdi AS [Antrenör],
                       BaslangicTarihi AS [Başlangıç], BitisTarihi AS [Bitiş], KalanGun AS [Kalan Gün], Durum
                FROM vUyeler
                WHERE (AdSoyad LIKE @ara OR Telefon LIKE @ara)
                  AND (@durum = N'Tümü' OR Durum = @durum)
                ORDER BY UyeID DESC",
                Veritabani.P("@ara", "%" + arama + "%"),
                Veritabani.P("@durum", durum));
        }

        /// <summary>Ödeme formundaki üye listesi.</summary>
        public static DataTable Secenekler()
        {
            return Veritabani.Getir("SELECT UyeID, AdSoyad + N'  (' + Telefon + N')' AS Gosterim FROM vUyeler ORDER BY AdSoyad");
        }

        public static DataRow Getir(int id)
        {
            DataTable t = Veritabani.Getir("SELECT * FROM Uyeler WHERE UyeID = @id", Veritabani.P("@id", id));
            return t.Rows.Count > 0 ? t.Rows[0] : null;
        }

        /// <summary>
        /// Üyeyi kaydeder (UyeID = 0 ise yeni üye ekler, değilse günceller).
        /// Ödeme tutarı 0'dan büyükse aynı anda bir ödeme kaydı da eklenir.
        /// İki işlem tek "transaction" içindedir: biri hata verirse hiçbiri kaydedilmez.
        /// </summary>
        public static void Kaydet(Uye uye, decimal odemeTutari, string odemeYontemi)
        {
            string sql;
            if (uye.UyeID == 0)
            {
                sql = @"
                    SET XACT_ABORT ON;
                    BEGIN TRAN;
                        DECLARE @no int;   -- kullanılmayan rastgele 4 haneli üye numarası
                        WHILE @no IS NULL OR EXISTS (SELECT 1 FROM Uyeler WHERE UyeNo = @no)
                            SET @no = 1000 + ABS(CHECKSUM(NEWID()) % 9000);
                        INSERT INTO Uyeler (UyeNo, Ad, Soyad, Telefon, Email, DogumTarihi, Cinsiyet, Adres,
                                            PaketID, AntrenorID, BaslangicTarihi, BitisTarihi, Aktif)
                        VALUES (@no, @ad, @soyad, @tel, @email, @dogum, @cinsiyet, @adres,
                                @paket, @antrenor, @baslangic, @bitis, @aktif);
                        SET @id = SCOPE_IDENTITY();   -- yeni eklenen üyenin numarası
                        IF @tutar > 0
                            INSERT INTO Odemeler (UyeID, Tutar, Yontem, Aciklama)
                            VALUES (@id, @tutar, @yontem, N'Üyelik ödemesi');
                    COMMIT;";
            }
            else
            {
                sql = @"
                    SET XACT_ABORT ON;
                    BEGIN TRAN;
                        UPDATE Uyeler SET Ad = @ad, Soyad = @soyad, Telefon = @tel, Email = @email,
                               DogumTarihi = @dogum, Cinsiyet = @cinsiyet, Adres = @adres,
                               PaketID = @paket, AntrenorID = @antrenor,
                               BaslangicTarihi = @baslangic, BitisTarihi = @bitis, Aktif = @aktif
                        WHERE UyeID = @id;
                        IF @tutar > 0
                            INSERT INTO Odemeler (UyeID, Tutar, Yontem, Aciklama)
                            VALUES (@id, @tutar, @yontem, N'Üyelik yenileme / ödeme');
                    COMMIT;";
            }

            Veritabani.Calistir(sql,
                new SqlParameter("@id", uye.UyeID),
                Veritabani.P("@ad", uye.Ad),
                Veritabani.P("@soyad", uye.Soyad),
                Veritabani.P("@tel", uye.Telefon),
                Veritabani.P("@email", uye.Email),
                Veritabani.P("@dogum", uye.DogumTarihi.Date),
                Veritabani.P("@cinsiyet", uye.Cinsiyet),
                Veritabani.P("@adres", uye.Adres),
                Veritabani.P("@paket", uye.PaketID),
                Veritabani.P("@antrenor", uye.AntrenorID),
                Veritabani.P("@baslangic", uye.BaslangicTarihi.Date),
                Veritabani.P("@bitis", uye.BitisTarihi.Date),
                Veritabani.P("@aktif", uye.Aktif),
                Veritabani.P("@tutar", odemeTutari),
                Veritabani.P("@yontem", odemeYontemi));
        }

        /// <summary>Üyeyi siler. Üyenin ödemeleri de otomatik silinir (ON DELETE CASCADE).</summary>
        public static void Sil(int id)
        {
            Veritabani.Calistir("DELETE FROM Uyeler WHERE UyeID = @id", Veritabani.P("@id", id));
        }
    }
}
