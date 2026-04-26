using System;
using System.Windows.Forms;
using KutuphaneOtomasyonu.IsMantikKatmani;

namespace KutuphaneOtomasyonu.SunumKatmani
{
    public partial class İadeFormu : Form
    {
        EmanetYoneticisi emanetYon = new EmanetYoneticisi();

        public İadeFormu()
        {
            InitializeComponent();
        }

        private void İadeFormu_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void Listele()
        {
            dgvEmanetler.DataSource = emanetYon.EmanetleriListele();
        }

        private void dgvEmanetler_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvEmanetler.CurrentRow != null)
            {
                lblSecilenBilgi.Text = dgvEmanetler.CurrentRow.Cells["Üye"].Value.ToString() + " - " +
                                     dgvEmanetler.CurrentRow.Cells["Kitap"].Value.ToString();
            }
        }

        private void btnIadeAl_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvEmanetler.CurrentRow == null) return;

                int emanetId = Convert.ToInt32(dgvEmanetler.CurrentRow.Cells["EmanetID"].Value);
                string barkod = dgvEmanetler.CurrentRow.Cells["KitapBarkod"].Value.ToString();

                emanetYon.IadeAl(emanetId, barkod);
                MessageBox.Show("İade alındı!");
                Listele();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}