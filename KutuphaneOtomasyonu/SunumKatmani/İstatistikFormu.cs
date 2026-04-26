using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using KutuphaneOtomasyonu.IsMantikKatmani;

namespace KutuphaneOtomasyonu.SunumKatmani
{
    public partial class IstatistikFormu : Form
    {
        // Grafik nesnelerini global tanımlıyoruz
        private Chart chartKategoriler;
        private Chart chartOkuma;

        public IstatistikFormu()
        {
            InitializeComponent();
            GrafikleriIlklendir();
        }

        private void GrafikleriIlklendir()
        {
            // --- Kategori Grafiği Hazırlığı ---
            chartKategoriler = new Chart();
            chartKategoriler.Parent = pnlKategori; // Designer'daki panel
            chartKategoriler.Dock = DockStyle.Fill;
            chartKategoriler.ChartAreas.Add(new ChartArea("MainArea"));
            Series s1 = new Series("Kategoriler") { ChartType = SeriesChartType.Pie };
            chartKategoriler.Series.Add(s1);
            chartKategoriler.Titles.Add("Kitap Kategorileri Dağılımı");

            // --- Okuma Grafiği Hazırlığı ---
            chartOkuma = new Chart();
            chartOkuma.Parent = pnlOkuma; // Designer'daki panel
            chartOkuma.Dock = DockStyle.Fill;
            chartOkuma.ChartAreas.Add(new ChartArea("MainArea2"));
            Series s2 = new Series("Okuma") { ChartType = SeriesChartType.Column };
            chartOkuma.Series.Add(s2);
            chartOkuma.Titles.Add("En Çok Kitap Okuyan İlk 5 Üye");
        }

        private void IstatistikFormu_Load(object sender, EventArgs e)
        {
            VerileriYukle();
        }

        private void VerileriYukle()
        {
            try
            {
                IstatistikYoneticisi istYon = new IstatistikYoneticisi();

                // 1. Kategori Verilerini Bas
                DataTable dtKategori = istYon.KategoriDagilimi();
                chartKategoriler.Series["Kategoriler"].Points.Clear();
                if (dtKategori.Rows.Count > 0)
                {
                    foreach (DataRow row in dtKategori.Rows)
                    {
                        chartKategoriler.Series["Kategoriler"].Points.AddXY(row["Kategori"].ToString(), row["Sayi"]);
                    }
                }

                // 2. Okuma Verilerini Bas
                DataTable dtOkuma = istYon.EnCokOkuyanlar();
                chartOkuma.Series["Okuma"].Points.Clear();
                if (dtOkuma.Rows.Count > 0)
                {
                    foreach (DataRow row in dtOkuma.Rows)
                    {
                        chartOkuma.Series["Okuma"].Points.AddXY(row["Uye"].ToString(), row["Sayi"]);
                    }
                }
                else
                {
                    // Veri yoksa görsel bir uyarı ekleyelim (Test amaçlı)
                    chartOkuma.Series["Okuma"].Points.AddXY("Emanet Verisi Yok", 0);
                }

                // Grafikleri Yenile
                chartKategoriler.Invalidate();
                chartOkuma.Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veri yüklenirken hata: " + ex.Message);
            }
        }
    }
}