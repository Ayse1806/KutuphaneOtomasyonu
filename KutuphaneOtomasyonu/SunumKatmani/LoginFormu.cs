using System;
using System.Windows.Forms;
using KutuphaneOtomasyonu.IsMantikKatmani;

namespace KutuphaneOtomasyonu.SunumKatmani
{
    public partial class LoginFormu : Form
    {
        public LoginFormu()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen; // Form ortada açılsın
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            // 1. Boşluk kontrolü
            if (string.IsNullOrWhiteSpace(txtKullaniciAd.Text) || string.IsNullOrWhiteSpace(txtSifre.Text))
            {
                MessageBox.Show("Lütfen kullanıcı adı ve şifre alanlarını doldurun!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                LoginYoneticisi yonetici = new LoginYoneticisi();

                // 2. Kontrolü yap
                if (yonetici.GirisKontrol(txtKullaniciAd.Text, txtSifre.Text))
                {
                    // Başarılıysa mesaj ver ve AnaForm'a geç
                    MessageBox.Show("Giriş Başarılı! Hoş geldiniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    AnaForm ana = new AnaForm();
                    ana.Show();
                    this.Hide(); // Login formunu gizle
                }
                else
                {
                    // Hatalı giriş
                    MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                }
            }
            catch (Exception ex)
            {
                // Veritabanı bağlantı hatası vb. durumlar için
                MessageBox.Show(ex.Message, "Sistem Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}