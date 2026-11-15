using System;
using System.Data;

namespace SporSalonuTakip
{
    /// <summary>Özet ekranı ve raporlar için sorgular.</summary>
    public static class RaporServisi
    {
        /// <summary>Özet ekranındaki kutucukların sayıları (tek satır döner).</summary>
        public static DataRow Ozet()
        {
            return Veritabani.Getir(@"
                DECLARE @ayBasi date = DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1);
                SELECT
                    (SELECT COUNT(*) FROM vUyeler)                                 AS ToplamUye,
                    (SELECT COUNT(*) FROM vUyeler WHERE Durum = N'AKTİF')          AS AktifUye,
                    (SELECT COUNT(*) FROM vUyeler WHERE Durum = N'YAKINDA BİTECEK') AS YakindaBitecek,
                    (SELECT COUNT(*) FROM vUyeler WHERE Durum = N'SÜRESİ DOLMUŞ')   AS SuresiDolmus,
                    (SELECT ISNULL(SUM(Tutar), 0) FROM Odemeler WHERE Tarih >= @ayBasi) AS BuAyGelir,
                    (SELECT COUNT(*) FROM Antrenorler WHERE Aktif = 1)             AS Antrenor").Rows[0];
        }

        /// <summary>7 gün içinde bitecek veya süresi dolmuş üyeler (özet ekranındaki liste).</summary>
        public static DataTable TakipEdilecekUyeler()
        {
            return Veritabani.Getir(@"
                SELECT AdSoyad AS [Üye], Telefon, PaketAdi AS Paket, BitisTarihi AS [Bitiş], KalanGun AS [Kalan Gün], Durum
                FROM vUyeler
                WHERE Durum IN (N'YAKINDA BİTECEK', N'SÜRESİ DOLMUŞ')
                ORDER BY BitisTarihi");
        }

        /// <summary>İki tarih arasındaki günlük gelir.</summary>
        public static DataTable GunlukGelir(DateTime baslangic, DateTime bitis)
        {
            return Veritabani.Getir(@"
                SELECT CAST(Tarih AS date) AS Tarih, COUNT(*) AS [Ödeme Sayısı], SUM(Tutar) AS [Toplam]
                FROM Odemeler
                WHERE Tarih >= @bas AND Tarih < DATEADD(day, 1, @bit)
                GROUP BY CAST(Tarih AS date)
                ORDER BY Tarih",
                Veritabani.P("@bas", baslangic.Date),
                Veritabani.P("@bit", bitis.Date));
        }

        /// <summary>Her paketin kaç üyesi olduğu ve durum dağılımı.</summary>
        public static DataTable PaketRaporu()
        {
            return Veritabani.Getir(@"
                SELECT p.PaketAdi AS Paket, p.SureAy AS [Süre (Ay)], p.Ucret AS [Ücret],
                       COUNT(u.UyeID) AS [Toplam Üye],
                       SUM(CASE WHEN u.Durum IN (N'AKTİF', N'YAKINDA BİTECEK') THEN 1 ELSE 0 END) AS [Aktif Üye],
                       SUM(CASE WHEN u.Durum = N'SÜRESİ DOLMUŞ' THEN 1 ELSE 0 END) AS [Süresi Dolan]
                FROM Paketler p
                LEFT JOIN vUyeler u ON u.PaketID = p.PaketID
                GROUP BY p.PaketAdi, p.SureAy, p.Ucret
                ORDER BY [Toplam Üye] DESC");
        }
    }
}
