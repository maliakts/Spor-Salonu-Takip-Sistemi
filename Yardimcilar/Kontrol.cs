using System.Text.RegularExpressions;

namespace SporSalonuTakip
{
    /// <summary>Form alanlarının doğruluğunu kontrol eden basit metotlar.</summary>
    public static class Kontrol
    {
        /// <summary>10 veya 11 haneli telefon (05xx...). Boşluk, parantez ve tire yok sayılır.</summary>
        public static bool TelefonGecerli(string telefon)
        {
            string sade = Regex.Replace(telefon ?? "", "[ ()-]", "");
            return Regex.IsMatch(sade, @"^0?[0-9]{10}$");
        }

        /// <summary>E-posta boş olabilir; doluysa ad@site.com biçiminde olmalı.</summary>
        public static bool EpostaGecerli(string eposta)
        {
            if (string.IsNullOrWhiteSpace(eposta)) return true;
            return Regex.IsMatch(eposta, @"^[^\s@]+@[^\s@]+\.[^\s@]+$");
        }

        /// <summary>Boş metni veritabanına NULL olarak yazmak için.</summary>
        public static string BosIseNull(string metin)
        {
            return string.IsNullOrWhiteSpace(metin) ? null : metin.Trim();
        }
    }
}
