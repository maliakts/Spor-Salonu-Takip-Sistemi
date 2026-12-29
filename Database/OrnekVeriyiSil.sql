-- Örnek üyeleri siler. Ödemeleri ve giriş kayıtları da birlikte silinir (ON DELETE CASCADE).
USE SporSalonuTakipDB;
DELETE FROM dbo.Uyeler WHERE Email LIKE N'%@ornek.test';
