using System.Data;
using System.Security.Cryptography;

namespace SporSalonuTakip
{
    /// <summary>
    /// Giriş kontrolü. Şifreler veritabanında açık yazılmaz;
    /// PBKDF2 yöntemiyle (salt + 100.000 tur) şifrelenmiş hali saklanır.
    /// </summary>
    public static class KullaniciServisi
    {
        public static bool GirisYap(string kullaniciAdi, string sifre)
        {
            DataTable tablo = Veritabani.Getir(
                "SELECT PasswordHash, PasswordSalt FROM Kullanicilar WHERE KullaniciAdi = @ad AND Aktif = 1",
                Veritabani.P("@ad", kullaniciAdi));

            if (tablo.Rows.Count == 0) return false; // böyle bir kullanıcı yok

            byte[] kayitliHash = (byte[])tablo.Rows[0]["PasswordHash"];
            byte[] salt = (byte[])tablo.Rows[0]["PasswordSalt"];

            // Girilen şifreyi aynı salt ile şifreleyip kayıtlı olanla karşılaştırıyoruz.
            byte[] girilenHash = Sifrele(sifre, salt);
            return Esit(girilenHash, kayitliHash);
        }

        static byte[] Sifrele(string sifre, byte[] salt)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(sifre, salt, 100000))
                return pbkdf2.GetBytes(32);
        }

        static bool Esit(byte[] a, byte[] b)
        {
            if (a.Length != b.Length) return false;
            int fark = 0;
            for (int i = 0; i < a.Length; i++)
                fark |= a[i] ^ b[i];
            return fark == 0;
        }
    }
}
