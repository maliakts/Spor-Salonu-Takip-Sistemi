# Spor Salonu Takip (Sade Sürüm)

C# Windows Forms (.NET Framework 4.8) + SQL Server ile basit spor salonu üyelik takibi.
Basit yüz tanıma ile giriş vardır (Emgu CV kütüphanesi, NuGet'ten otomatik iner).

## Kurulum
1. **Veritabanı otomatik kurulur.** Program açılınca sırayla `App.config`'teki sunucuyu, `(localdb)\MSSQLLocalDB`,
   `localhost` ve `.\SQLEXPRESS`'i dener; bağlandığı sunucuda `Database/SporSalonuDB.sql` dosyasını çalıştırır.
   İsterseniz bu dosyayı SSMS'te kendiniz de çalıştırabilirsiniz (tekrar çalıştırmak güvenlidir).
2. Hiç SQL Server yoksa: **Visual Studio Installer → Değiştir → Tek tek bileşenler → "SQL Server Express LocalDB"** kurun.
3. `SporSalonuTakip.sln` dosyasını Visual Studio'da açıp **F5** ile çalıştırın.
4. Giriş: kullanıcı adı **admin**, şifre **1234**.

## Özellikler
- Genel özet: toplam / aktif / yakında bitecek / süresi dolmuş üye sayısı, bu ayın geliri
- Üyeler: arama, durum filtresi, ekleme, düzenleme, silme
- Paketler ve antrenörler: ekleme, düzenleme, silme
- Ödemeler: listeleme, arama, yeni ödeme, silme
- Raporlar: tarih aralığına göre günlük gelir, paket bazında üye sayıları
- Yüz tanıma: Üyeler sayfasında üyeyi seçip **📷 Yüz Kaydet** (kameradan 10 fotoğraf alınır).
  Sol menüde **📷 Yüz ile Giriş**: kameraya bakan üye tanınır, durumu gösterilir, girişi `Girisler` tablosuna yazılır.
  Yöntem: Haar Cascade ile yüz bulunur, LBPH ile kime ait olduğu bulunur (`Forms/FrmYuzTanima.cs`).

## Kurallar
- Bitiş tarihi = başlangıç tarihi + paketin ay sayısı.
- Üye durumu veritabanındaki `vUyeler` görünümünde hesaplanır:
  pasif işaretliyse **PASİF**, bitiş geçmişse **SÜRESİ DOLMUŞ**, 7 gün veya daha az kaldıysa **YAKINDA BİTECEK**, değilse **AKTİF**.
- Yeni üye kaydında ilk ödeme zorunludur; düzenlemede tutar 0 bırakılırsa ödeme eklenmez.
- Üye silinince ödemeleri de silinir. Üyesi olan paket veya antrenör silinemez.

## Klasörler
| Klasör | İçerik |
|---|---|
| `Forms/` | Ekranlar (Designer ile açılır) |
| `Services/` | Veritabanı sorguları (her konu için bir sınıf) |
| `Data/Veritabani.cs` | Bağlantı ve sorgu çalıştırma |
| `Models/Uye.cs` | Üye bilgilerini taşıyan sınıf |
| `Yardimcilar/` | Mesaj kutuları, form kontrolleri, tablo görünümü |
| `Database/` | SQL kurulum dosyası |
| `haarcascade_frontalface_default.xml` | OpenCV'nin hazır yüz bulma modeli |

## Program akışı
`Program.cs` → `FrmGiris` (giriş) → `FrmAnaMenu` (sol menü) → seçilen sayfa (`FrmUyeler`, `FrmPaketler`...) →
sayfa ilgili `...Servisi` sınıfını çağırır → servis `Veritabani` sınıfı ile SQL'i çalıştırır.
