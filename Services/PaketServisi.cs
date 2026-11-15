using System.Data;

namespace SporSalonuTakip
{
    /// <summary>Üyelik paketleri ile ilgili veritabanı işlemleri.</summary>
    public static class PaketServisi
    {
        /// <summary>Paketler sayfasındaki liste (kaç üyesi olduğu ile birlikte).</summary>
        public static DataTable Liste()
        {
            return Veritabani.Getir(@"
                SELECT p.PaketID AS ID, p.PaketAdi AS [Paket Adı], p.SureAy AS [Süre (Ay)],
                       p.Ucret AS [Ücret], p.Aciklama AS [Açıklama],
                       CASE WHEN p.Aktif = 1 THEN N'Evet' ELSE N'Hayır' END AS [Aktif],
                       (SELECT COUNT(*) FROM Uyeler u WHERE u.PaketID = p.PaketID) AS [Üye Sayısı]
                FROM Paketler p
                ORDER BY p.SureAy");
        }

        /// <summary>Üye formundaki paket listesi. Aktif paketler + (varsa) üyenin mevcut paketi.</summary>
        public static DataTable Secenekler(int mevcutPaketId)
        {
            return Veritabani.Getir(
                "SELECT PaketID, PaketAdi, SureAy, Ucret FROM Paketler WHERE Aktif = 1 OR PaketID = @id ORDER BY SureAy",
                Veritabani.P("@id", mevcutPaketId));
        }

        public static DataRow Getir(int id)
        {
            DataTable t = Veritabani.Getir("SELECT * FROM Paketler WHERE PaketID = @id", Veritabani.P("@id", id));
            return t.Rows.Count > 0 ? t.Rows[0] : null;
        }

        /// <summary>id = 0 ise yeni paket ekler, değilse günceller.</summary>
        public static void Kaydet(int id, string ad, int sureAy, decimal ucret, string aciklama, bool aktif)
        {
            string sql = id == 0
                ? "INSERT INTO Paketler (PaketAdi, SureAy, Ucret, Aciklama, Aktif) VALUES (@ad, @sure, @ucret, @aciklama, @aktif)"
                : "UPDATE Paketler SET PaketAdi = @ad, SureAy = @sure, Ucret = @ucret, Aciklama = @aciklama, Aktif = @aktif WHERE PaketID = @id";

            Veritabani.Calistir(sql,
                Veritabani.P("@id", id),
                Veritabani.P("@ad", ad),
                Veritabani.P("@sure", sureAy),
                Veritabani.P("@ucret", ucret),
                Veritabani.P("@aciklama", aciklama),
                Veritabani.P("@aktif", aktif));
        }

        public static void Sil(int id)
        {
            Veritabani.Calistir("DELETE FROM Paketler WHERE PaketID = @id", Veritabani.P("@id", id));
        }
    }
}
