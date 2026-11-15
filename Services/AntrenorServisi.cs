using System.Data;

namespace SporSalonuTakip
{
    /// <summary>Antrenörler ile ilgili veritabanı işlemleri.</summary>
    public static class AntrenorServisi
    {
        public static DataTable Liste()
        {
            return Veritabani.Getir(@"
                SELECT a.AntrenorID AS ID, a.Ad, a.Soyad, a.Telefon, a.Email AS [E-posta],
                       a.Uzmanlik AS [Uzmanlık],
                       CASE WHEN a.Aktif = 1 THEN N'Evet' ELSE N'Hayır' END AS [Aktif],
                       (SELECT COUNT(*) FROM Uyeler u WHERE u.AntrenorID = a.AntrenorID) AS [Üye Sayısı]
                FROM Antrenorler a
                ORDER BY a.Ad, a.Soyad");
        }

        /// <summary>
        /// Üye formundaki antrenör listesi. En başta "(Antrenör yok)" seçeneği vardır (ID = 0).
        /// Aktif antrenörler + (varsa) üyenin mevcut antrenörü listelenir.
        /// </summary>
        public static DataTable Secenekler(int mevcutAntrenorId)
        {
            return Veritabani.Getir(@"
                SELECT 0 AS AntrenorID, N'(Antrenör yok)' AS AdSoyad, 0 AS Sira
                UNION ALL
                SELECT AntrenorID, Ad + N' ' + Soyad, 1 FROM Antrenorler WHERE Aktif = 1 OR AntrenorID = @id
                ORDER BY Sira, AdSoyad",
                Veritabani.P("@id", mevcutAntrenorId));
        }

        public static DataRow Getir(int id)
        {
            DataTable t = Veritabani.Getir("SELECT * FROM Antrenorler WHERE AntrenorID = @id", Veritabani.P("@id", id));
            return t.Rows.Count > 0 ? t.Rows[0] : null;
        }

        /// <summary>id = 0 ise yeni antrenör ekler, değilse günceller.</summary>
        public static void Kaydet(int id, string ad, string soyad, string telefon, string email,
                                  string uzmanlik, string aciklama, bool aktif)
        {
            string sql = id == 0
                ? @"INSERT INTO Antrenorler (Ad, Soyad, Telefon, Email, Uzmanlik, Aciklama, Aktif)
                    VALUES (@ad, @soyad, @tel, @email, @uzmanlik, @aciklama, @aktif)"
                : @"UPDATE Antrenorler SET Ad = @ad, Soyad = @soyad, Telefon = @tel, Email = @email,
                    Uzmanlik = @uzmanlik, Aciklama = @aciklama, Aktif = @aktif WHERE AntrenorID = @id";

            Veritabani.Calistir(sql,
                Veritabani.P("@id", id),
                Veritabani.P("@ad", ad),
                Veritabani.P("@soyad", soyad),
                Veritabani.P("@tel", telefon),
                Veritabani.P("@email", email),
                Veritabani.P("@uzmanlik", uzmanlik),
                Veritabani.P("@aciklama", aciklama),
                Veritabani.P("@aktif", aktif));
        }

        public static void Sil(int id)
        {
            Veritabani.Calistir("DELETE FROM Antrenorler WHERE AntrenorID = @id", Veritabani.P("@id", id));
        }
    }
}
