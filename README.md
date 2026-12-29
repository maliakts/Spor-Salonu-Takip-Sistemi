# Spor Salonu Takip

Spor salonunun üyelerini takip eden masaüstü program.
C# Windows Forms ve SQL Server ile yapıldı.

## Kurulum
1. Visual Studio ve SQL Server LocalDB kurulu olmalı.
2. `SporSalonuTakip.sln` dosyasını açıp F5'e basın.
3. Kullanıcı adı `admin`, şifre `1234`.

## Özellikler
- Üye, paket ve antrenör işlemleri
- Ödeme kaydı
- Üye numarasıyla giriş - çıkış
- Raporlar

## Kurallar
- Üyeliğin bitiş tarihi, paketin süresine göre hesaplanır.
- Süresi dolan üye giriş yapamaz.
- Üyesi olan paket veya antrenör silinemez.
- Üye silinince ödemeleri ve giriş kayıtları da silinir.

## Klasörler
- `Forms`: ekranlar
- `Services`: veritabanı işlemleri
- `Data`: veritabanı bağlantısı
- `Models`: üye sınıfı
- `Yardimcilar`: ortak kodlar
- `Database`: SQL dosyaları

## Program akışı
Giriş ekranı → Ana menü → Seçilen sayfa

## Tasarım
Solda menü, sağda seçilen sayfa vardır. Koyu menü ve yeşil butonlar kullanıldı.
