using System;
using System.Windows.Forms;
using KutuphaneOtomasyonu.IsMantikKatmani; // İş mantığına erişim

namespace KutuphaneOtomasyonu.SunumKatmani
{
    public partial class KitapFormu : Form
    {
        public KitapFormu()
        {
            InitializeComponent();
            KitaplariGetir(); // Form açıldığında tablo dolsun
        }

        private void KitaplariGetir()
        {
            try
            {
                KitapYoneticisi yonetici = new KitapYoneticisi();
                dgvKitaplar.DataSource = yonetici.KitaplariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme hatası: " + ex.Message);
            }
        }

        private void btnKitapEkle_Click(object sender, EventArgs e)
        {
            try
            {
                // Boşluk kontrolü
                if (string.IsNullOrEmpty(txtBarkod.Text) || string.IsNullOrEmpty(txtKitapAd.Text))
                {
                    MessageBox.Show("Lütfen zorunlu alanları doldurun!");
                    return;
                }

                KitapYoneticisi yonetici = new KitapYoneticisi();
                yonetici.KitapEkle(
                    txtBarkod.Text,
                    txtKitapAd.Text,
                    txtYazar.Text,
                    Convert.ToInt32(txtStok.Text),
                    txtKategori.Text
                );

                MessageBox.Show("Kitap başarıyla kaydedildi!");
                KitaplariGetir(); // Tabloyu yenile
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
            }
        }
    }
}