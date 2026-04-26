using System;
using System.Data;
using System.Data.SqlClient;
using KutuphaneOtomasyonu.VeriErisimKatmani;

namespace KutuphaneOtomasyonu.IsMantikKatmani
{
    public class UyeYoneticisi
    {
        // 1. ÜYE EKLEME METODU (Zaten çalışan kısmın)
        public void UyeEkle(string tc, string ad, string soyad, string tel, string adres)
        {
            try
            {
                if (VeritabaniBaglantisi.baglanti.State == ConnectionState.Closed)
                    VeritabaniBaglantisi.baglanti.Open();

                SqlCommand komut = new SqlCommand("sp_UyeEkle", VeritabaniBaglantisi.baglanti);
                komut.CommandType = CommandType.StoredProcedure;

                komut.Parameters.AddWithValue("@TC", tc);
                komut.Parameters.AddWithValue("@Ad", ad);
                komut.Parameters.AddWithValue("@Soyad", soyad);
                komut.Parameters.AddWithValue("@Telefon", tel);
                komut.Parameters.AddWithValue("@Adres", adres);

                komut.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                throw new Exception("Üye kaydedilirken teknik bir hata oluştu: " + ex.Message);
            }
            finally
            {
                VeritabaniBaglantisi.baglanti.Close();
            }
        }

        // 2. ÜYE LİSTELEME METODU (Yeni Eklenen Kısım)
        public DataTable UyeleriListele()
        {
            DataTable tablo = new DataTable();
            try
            {
                if (VeritabaniBaglantisi.baglanti.State == ConnectionState.Closed)
                    VeritabaniBaglantisi.baglanti.Open();

                // SqlDataAdapter kullanarak veritabanındaki tüm üyeleri çekiyoruz
                SqlDataAdapter adp = new SqlDataAdapter("SELECT * FROM Uyeler", VeritabaniBaglantisi.baglanti);
                adp.Fill(tablo);
            }
            catch (Exception ex)
            {
                throw new Exception("Üyeler listelenirken bir hata oluştu: " + ex.Message);
            }
            finally
            {
                VeritabaniBaglantisi.baglanti.Close();
            }
            return tablo;
        }
    }
}