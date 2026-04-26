using System;
using System.Data;
using System.Data.SqlClient;
using KutuphaneOtomasyonu.VeriErisimKatmani;

namespace KutuphaneOtomasyonu.IsMantikKatmani
{
    public class EmanetYoneticisi
    {
        public void EmanetVer(int uyeId, string barkod, DateTime teslimTarihi)
        {
            try
            {
                if (VeritabaniBaglantisi.baglanti.State == ConnectionState.Closed)
                    VeritabaniBaglantisi.baglanti.Open();

                // 1. Emanet Tablosuna Kayıt Ekle
                string emanetSorgu = "INSERT INTO Emanetler (UyeID, KitapBarkod, VerilisTarihi, TeslimTarihi, Durum) " +
                                     "VALUES (@uye, @barkod, GETDATE(), @teslim, 0)";
                SqlCommand cmdEmanet = new SqlCommand(emanetSorgu, VeritabaniBaglantisi.baglanti);
                cmdEmanet.Parameters.AddWithValue("@uye", uyeId);
                cmdEmanet.Parameters.AddWithValue("@barkod", barkod);
                cmdEmanet.Parameters.AddWithValue("@teslim", teslimTarihi);
                cmdEmanet.ExecuteNonQuery();

                // 2. Kitap Stok Sayısını 1 Azalt
                string stokSorgu = "UPDATE Kitaplar SET StokSayisi = StokSayisi - 1 WHERE Barkod = @barkod";
                SqlCommand cmdStok = new SqlCommand(stokSorgu, VeritabaniBaglantisi.baglanti);
                cmdStok.Parameters.AddWithValue("@barkod", barkod);
                cmdStok.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Emanet verme hatası: " + ex.Message);
            }
            finally
            {
                VeritabaniBaglantisi.baglanti.Close();
            }
        }

        // --- YENİ EKLENEN İADE ALMA METODU ---
        public void IadeAl(int emanetId, string barkod)
        {
            try
            {
                if (VeritabaniBaglantisi.baglanti.State == ConnectionState.Closed)
                    VeritabaniBaglantisi.baglanti.Open();

                // 1. Emanet tablosundaki durumu 'İade Edildi' (1) yap
                string sorguIade = "UPDATE Emanetler SET Durum = 1 WHERE EmanetID = @id";
                SqlCommand cmdIade = new SqlCommand(sorguIade, VeritabaniBaglantisi.baglanti);
                cmdIade.Parameters.AddWithValue("@id", emanetId);
                cmdIade.ExecuteNonQuery();

                // 2. Kitaplar tablosunda ilgili barkodun stoğunu +1 artır
                string sorguStok = "UPDATE Kitaplar SET StokSayisi = StokSayisi + 1 WHERE Barkod = @barkod";
                SqlCommand cmdStok = new SqlCommand(sorguStok, VeritabaniBaglantisi.baglanti);
                cmdStok.Parameters.AddWithValue("@barkod", barkod);
                cmdStok.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("İade işlemi sırasında hata: " + ex.Message);
            }
            finally
            {
                VeritabaniBaglantisi.baglanti.Close();
            }
        }

        public DataTable EmanetleriListele()
        {
            DataTable tablo = new DataTable();
            // Not: KitapBarkod sütununu da çekiyoruz ki iade alırken kullanalım
            string query = @"SELECT E.EmanetID, E.KitapBarkod, U.Ad + ' ' + U.Soyad AS [Üye], K.KitapAd AS [Kitap], 
                             E.VerilisTarihi, E.TeslimTarihi 
                             FROM Emanetler E 
                             INNER JOIN Uyeler U ON E.UyeID = U.UyeID 
                             INNER JOIN Kitaplar K ON E.KitapBarkod = K.Barkod 
                             WHERE E.Durum = 0";

            SqlDataAdapter adp = new SqlDataAdapter(query, VeritabaniBaglantisi.baglanti);
            adp.Fill(tablo);
            return tablo;
        }
    }
}