using System;
using System.Data;
using System.Data.SqlClient;
using KutuphaneOtomasyonu.VeriErisimKatmani;

namespace KutuphaneOtomasyonu.IsMantikKatmani
{
    public class IstatistikYoneticisi
    {
        // 1. Kategorilere göre kitap sayılarını getirir
        public DataTable KategoriDagilimi()
        {
            DataTable tablo = new DataTable();
            // Sorguda Kategori isminin SQL ile aynı olduğundan emin olun
            string sorgu = "SELECT Kategori, COUNT(*) AS Sayi FROM Kitaplar GROUP BY Kategori";
            SqlDataAdapter adp = new SqlDataAdapter(sorgu, VeritabaniBaglantisi.baglanti);
            adp.Fill(tablo);
            return tablo;
        }

        // 2. En çok kitap okuyan ilk 5 üyeyi getirir
        public DataTable EnCokOkuyanlar()
        {
            DataTable tablo = new DataTable();
            // Karmaşık JOIN yerine daha güvenli bir sorgu
            string sorgu = @"SELECT TOP 5 U.Ad + ' ' + U.Soyad AS Uye, COUNT(E.EmanetID) AS Sayi 
                             FROM Emanetler E 
                             INNER JOIN Uyeler U ON E.UyeID = U.UyeID 
                             GROUP BY U.Ad, U.Soyad 
                             ORDER BY Sayi DESC";
            SqlDataAdapter adp = new SqlDataAdapter(sorgu, VeritabaniBaglantisi.baglanti);
            adp.Fill(tablo);
            return tablo;
        }
    }
}