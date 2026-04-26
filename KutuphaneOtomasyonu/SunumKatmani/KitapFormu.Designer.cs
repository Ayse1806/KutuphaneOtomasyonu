using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace KutuphaneOtomasyonu.SunumKatmani
{
    partial class KitapFormu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtBarkod = new TextBox();
            txtKitapAd = new TextBox();
            txtYazar = new TextBox();
            txtKategori = new TextBox();
            txtStok = new TextBox();
            btnKitapEkle = new Button();
            dgvKitaplar = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvKitaplar).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(65, 38);
            label1.Name = "label1";
            label1.Size = new Size(67, 20);
            label1.Text = "Barkod : ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(65, 92);
            label2.Name = "label2";
            label2.Size = new Size(82, 20);
            label2.Text = "Kitap Adı : ";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(65, 154);
            label3.Name = "label3";
            label3.Size = new Size(55, 20);
            label3.Text = "Yazar : ";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(65, 219);
            label4.Name = "label4";
            label4.Size = new Size(77, 20);
            label4.Text = "Kategori : ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(65, 281);
            label5.Name = "label5";
            label5.Size = new Size(90, 20);
            label5.Text = "Stok Sayısı : ";
            // 
            // txtBarkod
            // 
            txtBarkod.Location = new Point(234, 38);
            txtBarkod.Name = "txtBarkod";
            txtBarkod.Size = new Size(125, 27);
            // 
            // txtKitapAd
            // 
            txtKitapAd.Location = new Point(234, 89);
            txtKitapAd.Name = "txtKitapAd";
            txtKitapAd.Size = new Size(125, 27);
            // 
            // txtYazar
            // 
            txtYazar.Location = new Point(234, 147);
            txtYazar.Name = "txtYazar";
            txtYazar.Size = new Size(125, 27);
            // 
            // txtKategori
            // 
            txtKategori.Location = new Point(234, 212);
            txtKategori.Name = "txtKategori";
            txtKategori.Size = new Size(125, 27);
            // 
            // txtStok
            // 
            txtStok.Location = new Point(234, 274);
            txtStok.Name = "txtStok";
            txtStok.Size = new Size(125, 27);
            // 
            // btnKitapEkle
            // 
            btnKitapEkle.Location = new Point(491, 37);
            btnKitapEkle.Name = "btnKitapEkle";
            btnKitapEkle.Size = new Size(120, 40);
            btnKitapEkle.Text = "Kitap Ekle";
            btnKitapEkle.UseVisualStyleBackColor = true;
            btnKitapEkle.Click += btnKitapEkle_Click;
            // 
            // dgvKitaplar
            // 
            dgvKitaplar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKitaplar.Location = new Point(491, 101);
            dgvKitaplar.Name = "dgvKitaplar";
            dgvKitaplar.Size = new Size(700, 300);
            // 
            // KitapFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1250, 450);
            Controls.Add(dgvKitaplar);
            Controls.Add(btnKitapEkle);
            Controls.Add(txtStok);
            Controls.Add(txtKategori);
            Controls.Add(txtYazar);
            Controls.Add(txtKitapAd);
            Controls.Add(txtBarkod);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "KitapFormu";
            Text = "Kitap Yönetimi";
            ((System.ComponentModel.ISupportInitialize)dgvKitaplar).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtBarkod;
        private TextBox txtKitapAd;
        private TextBox txtYazar;
        private TextBox txtKategori;
        private TextBox txtStok;
        private Button btnKitapEkle;
        private DataGridView dgvKitaplar;
    }
}