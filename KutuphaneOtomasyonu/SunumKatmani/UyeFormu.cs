using System;
using System.Windows.Forms;
// İş mantığı katmanına erişmek için bu satır şart!
using KutuphaneOtomasyonu.IsMantikKatmani;

namespace KutuphaneOtomasyonu.SunumKatmani
{
    public partial class UyeFormu : Form
    {
        public UyeFormu()
        {
            InitializeComponent();
            // Form ilk açıldığında verileri listelemek için çağırıyoruz
            VerileriListele();
        }

        // Taslağındaki "Veri Listeleme" özelliği için yardımcı metot
        private void VerileriListele()
        {
            try
            {
                UyeYoneticisi yonetici = new UyeYoneticisi();
                // DataGridView'in isminin dgvUyeler olduğundan emin ol
                dgvUyeler.DataSource = yonetici.UyeleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Liste güncellenirken hata oluştu: " + ex.Message);
            }
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            // Taslağındaki "Hata Yönetimi" için try-catch bloğu
            try
            {
                // İş Mantığı sınıfından bir nesne türetiyoruz
                UyeYoneticisi yonetici = new UyeYoneticisi();

                // Formdaki TextBox'lardan gelen verileri metodumuza gönderiyoruz
                yonetici.UyeEkle(
                    txtTC.Text,
                    txtAd.Text,
                    txtSoyad.Text,
                    txtTelefon.Text,
                    txtAdres.Text
                );

                // İşlem başarılıysa kullanıcıya bilgi veriyoruz
                MessageBox.Show("Üye başarıyla veritabanına kaydedildi!", "Sistem Mesajı", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Kayıttan sonra hem kutuları temizle hem de listeyi güncelle
                TemizleKutucuklari();
                VerileriListele(); // Yeni eklenen üyeyi anında tabloda gör!
            }
            catch (Exception ex)
            {
                // Bir hata oluşursa burada yakalıyoruz
                MessageBox.Show("Bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Temizlik ve Odaklanma Metodu
        private void TemizleKutucuklari()
        {
            txtTC.Clear();
            txtAd.Clear();
            txtSoyad.Clear();
            txtTelefon.Clear();
            txtAdres.Clear();
            // İmleci tekrar ilk kutucuğa odaklayalım
            txtTC.Focus();
        }
    }
}