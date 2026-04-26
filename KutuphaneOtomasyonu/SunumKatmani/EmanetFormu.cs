using System;
using System.Data;
using System.Windows.Forms;
// İş mantığı katmanlarını ekliyoruz
using KutuphaneOtomasyonu.IsMantikKatmani;

namespace KutuphaneOtomasyonu.SunumKatmani
{
    public partial class EmanetFormu : Form
    {
        // Yönetici sınıflarımızdan nesnelerimizi oluşturuyoruz
        UyeYoneticisi uyeYon = new UyeYoneticisi();
        KitapYoneticisi kitapYon = new KitapYoneticisi();
        EmanetYoneticisi emanetYon = new EmanetYoneticisi();

        public EmanetFormu()
        {
            InitializeComponent();
            // 💡 BAĞLANTI GARANTİSİ: Eğer tasarımda Load olayı bağlanmadıysa bile 
            // form açıldığında bu metodun çalışmasını sağlar.
            this.Load += new EventHandler(EmanetFormu_Load);
        }

        // Form yüklendiğinde listeleri dolduruyoruz
        /*private void EmanetFormu_Load(object sender, EventArgs e)
        {
            ListeleriYenile();
        }*/

        private void EmanetFormu_Load(object sender, EventArgs e)
{
    ListeleriYenile();
    // Varsayılan teslim tarihini bugünden 15 gün sonrasına ayarlar
    dtpTeslim.Value = DateTime.Now.AddDays(15); 
}

        public void ListeleriYenile()
        {
            try
            {
                // 1. Üyeleri ComboBox'a çekiyoruz
                DataTable uyeTablo = uyeYon.UyeleriListele();
                if (uyeTablo != null && uyeTablo.Rows.Count > 0)
                {
                    cmbUyeler.DataSource = uyeTablo;
                    cmbUyeler.DisplayMember = "Ad";   // Veritabanındaki kolon adı 'Ad' olmalı
                    cmbUyeler.ValueMember = "UyeID"; // Veritabanındaki kolon adı 'UyeID' olmalı
                }

                // 2. Kitapları ComboBox'a çekiyoruz
                DataTable kitapTablo = kitapYon.KitaplariListele();
                if (kitapTablo != null && kitapTablo.Rows.Count > 0)
                {
                    cmbKitaplar.DataSource = kitapTablo;
                    cmbKitaplar.DisplayMember = "KitapAd"; // Veritabanındaki kolon adı 'KitapAd' olmalı
                    cmbKitaplar.ValueMember = "Barkod";    // Veritabanındaki kolon adı 'Barkod' olmalı
                }

                // 3. Mevcut emanetleri DataGridView'e çekiyoruz
                dgvEmanetler.DataSource = emanetYon.EmanetleriListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeler doldurulurken hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEmanetVer_Click(object sender, EventArgs e)
        {
            try
            {
                // Seçim kontrolü
                if (cmbUyeler.SelectedValue == null || cmbKitaplar.SelectedValue == null)
                {
                    MessageBox.Show("Lütfen listeden üye ve kitap seçiniz!", "Uyarı");
                    return;
                }

                // Seçilen verileri alalım
                int secilenUyeId = Convert.ToInt32(cmbUyeler.SelectedValue);
                string secilenBarkod = cmbKitaplar.SelectedValue.ToString();
                DateTime iadeTarihi = dtpTeslim.Value;

                // İş Mantığı Katmanına gönderip işlemi yapalım
                emanetYon.EmanetVer(secilenUyeId, secilenBarkod, iadeTarihi);

                MessageBox.Show("Emanet işlemi başarıyla tamamlandı!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Tabloyu ve listeleri güncelleyelim
                ListeleriYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Emanet işlemi sırasında bir hata oluştu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}