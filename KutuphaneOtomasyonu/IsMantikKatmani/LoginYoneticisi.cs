using System;
using System.Data;
using System.Data.SqlClient;
using KutuphaneOtomasyonu.VeriErisimKatmani;

namespace KutuphaneOtomasyonu.IsMantikKatmani
{
    public class LoginYoneticisi
    {
        public bool GirisKontrol(string kullaniciAd, string sifre)
        {
            try
            {
                // Bağlantı kapalıysa aç
                if (VeritabaniBaglantisi.baglanti.State == ConnectionState.Closed)
                    VeritabaniBaglantisi.baglanti.Open();

                // SQL sorgusu - Adminler tablosundaki kolon isimlerine dikkat!
                string sorgu = "SELECT COUNT(*) FROM Adminler WHERE KullaniciAd = @p1 AND Sifre = @p2";

                SqlCommand komut = new SqlCommand(sorgu, VeritabaniBaglantisi.baglanti);
                komut.Parameters.AddWithValue("@p1", kullaniciAd.Trim());
                komut.Parameters.AddWithValue("@p2", sifre.Trim());

                // Dönen sonucu sayıya çevir (1 ise kullanıcı var, 0 ise yok)
                int sonuc = Convert.ToInt32(komut.ExecuteScalar());

                return sonuc > 0;
            }
            catch (Exception ex)
            {
                // Hata varsa fırlat ki Form tarafında görelim
                throw new Exception("Veritabanı Hatası: " + ex.Message);
            }
            finally
            {
                // Bağlantıyı her zaman kapat
                if (VeritabaniBaglantisi.baglanti.State == ConnectionState.Open)
                    VeritabaniBaglantisi.baglanti.Close();
            }
        }
    }
}