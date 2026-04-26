using System;
using System.Data;
using System.Data.SqlClient;
using KutuphaneOtomasyonu.VeriErisimKatmani;

namespace KutuphaneOtomasyonu.IsMantikKatmani
{
    public class KitapYoneticisi
    {
        // KİTAP EKLEME
        public void KitapEkle(string barkod, string ad, string yazar, int stok, string kategori)
        {
            try
            {
                if (VeritabaniBaglantisi.baglanti.State == ConnectionState.Closed)
                    VeritabaniBaglantisi.baglanti.Open();

                string query = "INSERT INTO Kitaplar (Barkod, KitapAd, Yazar, StokSayisi, Kategori) VALUES (@p1, @p2, @p3, @p4, @p5)";
                SqlCommand komut = new SqlCommand(query, VeritabaniBaglantisi.baglanti);

                komut.Parameters.AddWithValue("@p1", barkod);
                komut.Parameters.AddWithValue("@p2", ad);
                komut.Parameters.AddWithValue("@p3", yazar);
                komut.Parameters.AddWithValue("@p4", stok);
                komut.Parameters.AddWithValue("@p5", kategori);

                komut.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Kitap eklenirken hata: " + ex.Message);
            }
            finally
            {
                VeritabaniBaglantisi.baglanti.Close();
            }
        }

        // KİTAP LİSTELEME
        public DataTable KitaplariListele()
        {
            DataTable tablo = new DataTable();
            SqlDataAdapter adp = new SqlDataAdapter("SELECT * FROM Kitaplar", VeritabaniBaglantisi.baglanti);
            adp.Fill(tablo);
            return tablo;
        }
    }
}