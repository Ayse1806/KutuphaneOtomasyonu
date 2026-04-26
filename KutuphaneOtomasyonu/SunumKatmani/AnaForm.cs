using System;
using System.Windows.Forms;

namespace KutuphaneOtomasyonu.SunumKatmani
{
    public partial class AnaForm : Form
    {
        public AnaForm()
        {
            InitializeComponent();
        }

        private void btnUyeIslemleri_Click(object sender, EventArgs e)
        {
            UyeFormu frm = new UyeFormu();
            frm.Show();
        }

        private void btnKitapIslemleri_Click(object sender, EventArgs e)
        {
            KitapFormu frm = new KitapFormu();
            frm.Show();
        }

        private void btnEmanetIslemleri_Click(object sender, EventArgs e)
        {
            EmanetFormu frm = new EmanetFormu();
            frm.Show();
        }

        private void btnIstatistikler_Click(object sender, EventArgs e)
        {
            IstatistikFormu frm = new IstatistikFormu();
            frm.Show();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}