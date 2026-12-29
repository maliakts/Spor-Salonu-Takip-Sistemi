# Spor Salonu Takip

Spor salonunun üyelerini, ödemelerini ve giriş - çıkışlarını takip eden masaüstü program.
C# Windows Forms ve SQL Server LocalDB ile yapıldı.

## Neler yapar?
- Üye ekleme, düzenleme, silme ve arama
- Paket ve antrenör işlemleri
- Ödeme kaydı ve raporlar
- Üye numarasıyla giriş - çıkış

## Nasıl çalıştırılır?
1. Bilgisayarda Visual Studio ve SQL Server LocalDB kurulu olmalıdır.
2. `SporSalonuTakip.sln` dosyasını açıp F5'e basın.
3. Kullanıcı adı: `admin`, şifre: `1234`

## Veritabanı
Üye, paket, antrenör, ödeme ve giriş - çıkış bilgileri SQL Server'da tutulur.
Tabloları oluşturan komutlar `Database/SporSalonuDB.sql` dosyasındadır.
Program açılırken bu dosyayı çalıştırır; var olan kayıtlar korunur.

## Klasörler
- `Forms`: ekranlar
- `Services`: veritabanı işlemleri
- `Data`: veritabanı bağlantısı
- `Models`: üye sınıfı
- `Yardimcilar`: mesaj kutuları, kontroller ve görünüm
- `Database`: SQL dosyaları
