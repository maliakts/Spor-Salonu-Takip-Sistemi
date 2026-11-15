using System;

namespace SporSalonuTakip
{
    /// <summary>Bir üyenin bilgileri. Üye kaydet/güncelle işleminde kullanılır.</summary>
    public class Uye
    {
        public int UyeID { get; set; }          // 0 ise yeni üye
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public DateTime DogumTarihi { get; set; }
        public string Cinsiyet { get; set; }
        public string Adres { get; set; }
        public int PaketID { get; set; }
        public int? AntrenorID { get; set; }    // antrenör seçilmeyebilir
        public DateTime BaslangicTarihi { get; set; }
        public DateTime BitisTarihi { get; set; }
        public bool Aktif { get; set; }
    }
}
