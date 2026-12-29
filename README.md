# Spor Salonu Takip

C# Windows Forms (.NET Framework 4.8) + SQL Server ile basit spor salonu üyelik takibi.
Salona giriş - çıkış üye numarasıyla kaydedilir.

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
- Giriş - Çıkış: görevli üye numarasını yazıp Giriş ya da Çıkış butonuna basar (`Forms/FrmGirisCikis.cs`).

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

## Program akışı
`Program.cs` → `FrmGiris` (giriş) → `FrmAnaMenu` (sol menü) → seçilen sayfa (`FrmUyeler`, `FrmPaketler`...) →
sayfa ilgili `...Servisi` sınıfını çağırır → servis `Veritabani` sınıfı ile SQL'i çalıştırır.

## Tasarım
Arayüz "Halı Saha Yönetim Sistemi" ekranlarından örnek alınarak yenilendi:
- Koyu lacivert sol menü ("ANA MENÜ" başlığı, seçili menüde yeşil çizgi), açık gri sayfa zemini, yeşil vurgu rengi.
- Üst şeritte sayfa başlığı + yol (breadcrumb), tarih/saat, bildirim zili (yakında bitecek + süresi dolmuş üye sayısı) ve kullanıcı bilgisi.
- Genel Özet: "Hoş Geldiniz" başlığı, ikonlu yuvarlak köşeli özet kartları ve kart içinde takip tablosu.
- Tablolar: büyük harfli gri başlıklar, ince çizgili satırlar, renkli durum etiketleri. Araç çubuğu ve tablo tek kart gibi görünür.
- Ortak renkler ve görünüm kodu `Yardimcilar/Gorunum.cs` içindedir; renk değiştirmek için oradaki sabitlere bakın.
