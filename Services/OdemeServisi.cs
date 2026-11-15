using System;
using System.Data;

namespace SporSalonuTakip
{
    /// <summary>Ödemeler ile ilgili veritabanı işlemleri.</summary>
    public static class OdemeServisi
    {
        /// <summary>Ödeme listesi. Üye adına göre aranabilir.</summary>
        public static DataTable Liste(string arama)
        {
            return Veritabani.Getir(@"
                SELECT o.OdemeID AS ID, u.Ad + N' ' + u.Soyad AS [Üye], o.Tarih,
                       o.Tutar, o.Yontem AS [Yöntem], o.Aciklama AS [Açıklama]
                FROM Odemeler o
                JOIN Uyeler u ON u.UyeID = o.UyeID
                WHERE u.Ad + N' ' + u.Soyad LIKE @ara
                ORDER BY o.Tarih DESC, o.OdemeID DESC",
                Veritabani.P("@ara", "%" + arama + "%"));
        }

        public static void Ekle(int uyeId, DateTime tarih, decimal tutar, string yontem, string aciklama)
        {
            Veritabani.Calistir(
                "INSERT INTO Odemeler (UyeID, Tarih, Tutar, Yontem, Aciklama) VALUES (@uye, @tarih, @tutar, @yontem, @aciklama)",
                Veritabani.P("@uye", uyeId),
                Veritabani.P("@tarih", tarih),
                Veritabani.P("@tutar", tutar),
                Veritabani.P("@yontem", yontem),
                Veritabani.P("@aciklama", aciklama));
        }

        public static void Sil(int id)
        {
            Veritabani.Calistir("DELETE FROM Odemeler WHERE OdemeID = @id", Veritabani.P("@id", id));
        }
    }
}
