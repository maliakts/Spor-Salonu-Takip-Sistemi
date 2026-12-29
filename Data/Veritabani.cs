using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text.RegularExpressions;

namespace SporSalonuTakip
{
    /// <summary>
    /// Veritabanı ile konuşan tek sınıf.
    /// İlk kullanımda çalışan bir SQL Server bulur ve SporSalonuDB.sql dosyasını çalıştırarak
    /// veritabanını hazırlar (yoksa oluşturur, varsa eksiklerini tamamlar).
    /// </summary>
    public static class Veritabani
    {
        static string baglantiCumlesi; // bulunan çalışan bağlantı

        static string BaglantiCumlesi
        {
            get
            {
                if (baglantiCumlesi == null) Hazirla();
                return baglantiCumlesi;
            }
        }

        /// <summary>
        /// Sırayla şu sunucuları dener: App.config'teki sunucu, LocalDB, localhost, SQLEXPRESS.
        /// İlk bağlanılan sunucuda veritabanı kurulum dosyasını çalıştırır.
        /// </summary>
        static void Hazirla()
        {
            var ayar = new SqlConnectionStringBuilder(
                ConfigurationManager.ConnectionStrings["SporSalonuDB"].ConnectionString);

            string[] sunucular = { ayar.DataSource, @"(localdb)\MSSQLLocalDB", "localhost", @".\SQLEXPRESS" };
            string hatalar = "";

            foreach (string sunucu in sunucular)
            {
                var deneme = new SqlConnectionStringBuilder(ayar.ConnectionString);
                deneme.DataSource = sunucu;
                deneme.InitialCatalog = "master";
                deneme.ConnectTimeout = sunucu.StartsWith("(localdb)") ? 30 : 5; // LocalDB ilk açılışta yavaş başlar

                try
                {
                    using (var baglanti = new SqlConnection(deneme.ConnectionString))
                    {
                        baglanti.Open();
                        KurulumDosyasiniCalistir(baglanti);
                        OrnekVerileriEkle(baglanti);
                    }

                    deneme.InitialCatalog = ayar.InitialCatalog; // SporSalonuDB
                    baglantiCumlesi = deneme.ConnectionString;
                    return; // bağlantı bulundu
                }
                catch (Exception ex)
                {
                    hatalar += "• " + sunucu + ": " + ex.Message + "\n";
                }
            }

            throw new Exception("Hiçbir SQL Server'a bağlanılamadı.\n\n" + hatalar);
        }

        /// <summary>
        /// Database\SporSalonuDB.sql dosyasını çalıştırır.
        /// Dosya tekrar çalıştırılabilir; var olan tablo ve kayıtlara dokunmaz.
        /// </summary>
        static void KurulumDosyasiniCalistir(SqlConnection baglanti)
        {
            string yol = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database", "SporSalonuDB.sql");
            if (!File.Exists(yol)) return; // dosya yoksa veritabanının elle kurulduğu varsayılır

            string script = File.ReadAllText(yol);

            // SQL dosyası "GO" satırlarıyla parçalara ayrılır; her parça ayrı çalıştırılır.
            string[] parcalar = Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);
            foreach (string parca in parcalar)
            {
                if (parca.Trim() == "") continue;
                using (var komut = new SqlCommand(parca, baglanti))
                {
                    komut.CommandTimeout = 120;
                    komut.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Database\OrnekVeri.sql ile sunum için örnek kayıtları (yalnızca bir kez) ekler.
        /// Eklenemezse program yine açılır, sadece uyarı gösterilir.
        /// </summary>
        static void OrnekVerileriEkle(SqlConnection baglanti)
        {
            string yol = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database", "OrnekVeri.sql");
            if (!File.Exists(yol)) return;
            try
            {
                using (var komut = new SqlCommand(File.ReadAllText(yol), baglanti))
                    komut.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                Mesaj.Uyari("Örnek veriler eklenemedi: " + ex.Message);
            }
        }

        /// <summary>SELECT sorgusu çalıştırır, sonucu tablo olarak döndürür.</summary>
        public static DataTable Getir(string sql, params SqlParameter[] parametreler)
        {
            using (var baglanti = new SqlConnection(BaglantiCumlesi))
            using (var komut = new SqlCommand(sql, baglanti))
            using (var adaptor = new SqlDataAdapter(komut))
            {
                komut.Parameters.AddRange(parametreler);
                var tablo = new DataTable();
                adaptor.Fill(tablo);
                return tablo;
            }
        }

        /// <summary>INSERT / UPDATE / DELETE çalıştırır, etkilenen satır sayısını döndürür.</summary>
        public static int Calistir(string sql, params SqlParameter[] parametreler)
        {
            using (var baglanti = new SqlConnection(BaglantiCumlesi))
            using (var komut = new SqlCommand(sql, baglanti))
            {
                komut.Parameters.AddRange(parametreler);
                baglanti.Open();
                return komut.ExecuteNonQuery();
            }
        }

        /// <summary>Tek bir değer döndüren sorgular için (COUNT, SUM gibi).</summary>
        public static object TekDeger(string sql, params SqlParameter[] parametreler)
        {
            using (var baglanti = new SqlConnection(BaglantiCumlesi))
            using (var komut = new SqlCommand(sql, baglanti))
            {
                komut.Parameters.AddRange(parametreler);
                baglanti.Open();
                return komut.ExecuteScalar();
            }
        }

        /// <summary>Kısa parametre oluşturma. null gelirse veritabanına NULL yazılır.</summary>
        public static SqlParameter P(string ad, object deger)
        {
            return new SqlParameter(ad, deger ?? DBNull.Value);
        }
    }
}
