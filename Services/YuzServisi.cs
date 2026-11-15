using System.Collections.Generic;
using System.Data;

namespace SporSalonuTakip
{
    /// <summary>Yüz tanıma için veritabanı işlemleri: yüz fotoğrafları ve giriş kayıtları.</summary>
    public static class YuzServisi
    {
        /// <summary>Üyenin eski yüz fotoğraflarını silip yenilerini kaydeder.</summary>
        public static void Kaydet(int uyeId, List<byte[]> resimler)
        {
            Veritabani.Calistir("DELETE FROM UyeYuzleri WHERE UyeID = @id", Veritabani.P("@id", uyeId));
            foreach (byte[] resim in resimler)
                Veritabani.Calistir("INSERT INTO UyeYuzleri (UyeID, Resim) VALUES (@id, @resim)",
                    Veritabani.P("@id", uyeId), Veritabani.P("@resim", resim));
        }

        /// <summary>Kayıtlı bütün yüz fotoğrafları (tanıma modelini eğitmek için).</summary>
        public static DataTable Hepsi()
        {
            return Veritabani.Getir("SELECT UyeID, Resim FROM UyeYuzleri");
        }

        /// <summary>Tanınan üyenin adı, durumu ve bitiş tarihi.</summary>
        public static DataRow Uye(int uyeId)
        {
            DataTable t = Veritabani.Getir("SELECT AdSoyad, Durum, BitisTarihi FROM vUyeler WHERE UyeID = @id",
                Veritabani.P("@id", uyeId));
            return t.Rows.Count > 0 ? t.Rows[0] : null;
        }

        public static void GirisKaydet(int uyeId)
        {
            Veritabani.Calistir("INSERT INTO Girisler (UyeID) VALUES (@id)", Veritabani.P("@id", uyeId));
        }
    }
}
