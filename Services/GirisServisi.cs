using System.Data;

namespace SporSalonuTakip
{
    /// <summary>Salona giriş ve çıkış kayıtları. Üyeyi Uyeler.UyeNo numarasıyla bulur.</summary>
    public static class GirisServisi
    {
        const string Icerideki = "UyeID = @id AND CikisTarihi IS NULL AND Tarih >= DATEADD(hour, -12, GETDATE())";

        /// <summary>Numarası verilen üyenin adı, durumu ve bitiş tarihi. Yoksa null.</summary>
        public static DataRow Uye(int uyeNo)
        {
            DataTable t = Veritabani.Getir(@"SELECT v.UyeID, v.AdSoyad, v.Durum, v.BitisTarihi
                  FROM vUyeler v JOIN Uyeler u ON u.UyeID = v.UyeID WHERE u.UyeNo = @no",
                Veritabani.P("@no", uyeNo));
            return t.Rows.Count > 0 ? t.Rows[0] : null;
        }

        public static bool Iceride(int uyeId)
        {
            return System.Convert.ToInt32(Veritabani.TekDeger("SELECT COUNT(*) FROM Girisler WHERE " + Icerideki,
                Veritabani.P("@id", uyeId))) > 0;
        }

        public static void GirisYap(int uyeId)
        {
            Veritabani.Calistir("INSERT INTO Girisler (UyeID) VALUES (@id)", Veritabani.P("@id", uyeId));
        }

        public static void CikisYap(int uyeId)
        {
            Veritabani.Calistir("UPDATE Girisler SET CikisTarihi = GETDATE() WHERE " + Icerideki,
                Veritabani.P("@id", uyeId));
        }

        /// <summary>Bugünün giriş - çıkış listesi.</summary>
        public static DataTable Bugun()
        {
            return Veritabani.Getir(@"
                SELECT g.GirisID AS ID, m.UyeNo AS [Üye No], u.AdSoyad AS [Üye],
                       CONVERT(nvarchar(5), g.Tarih, 108) AS [Giriş],
                       ISNULL(CONVERT(nvarchar(5), g.CikisTarihi, 108), N'-') AS [Çıkış],
                       CASE WHEN g.CikisTarihi IS NULL THEN N'İÇERİDE' ELSE N'ÇIKTI' END AS Durum
                FROM Girisler g
                JOIN vUyeler u ON u.UyeID = g.UyeID
                JOIN Uyeler m ON m.UyeID = g.UyeID
                WHERE g.Tarih >= CAST(GETDATE() AS date)
                ORDER BY g.Tarih DESC");
        }
    }
}
