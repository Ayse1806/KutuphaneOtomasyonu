using static System.Net.Mime.MediaTypeNames;

namespace KutuphaneOtomasyonu.SunumKatmani
{
    partial class AnaForm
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
            btnUyeIslemleri = new Button();
            btnKitapIslemleri = new Button();
            btnEmanetIslemleri = new Button();
            btnIstatistikler = new Button();
            btnCikis = new Button();
            SuspendLayout();
            // 
            // btnUyeIslemleri
            // 
            btnUyeIslemleri.Location = new Point(78, 34);
            btnUyeIslemleri.Name = "btnUyeIslemleri";
            btnUyeIslemleri.Size = new Size(136, 29);
            btnUyeIslemleri.TabIndex = 0;
            btnUyeIslemleri.Text = "Üye Yönetimi";
            btnUyeIslemleri.UseVisualStyleBackColor = true;
            btnUyeIslemleri.Click += btnUyeIslemleri_Click;
            // 
            // btnKitapIslemleri
            // 
            btnKitapIslemleri.Location = new Point(78, 86);
            btnKitapIslemleri.Name = "btnKitapIslemleri";
            btnKitapIslemleri.Size = new Size(136, 29);
            btnKitapIslemleri.TabIndex = 1;
            btnKitapIslemleri.Text = "Kitap Yönetimi";
            btnKitapIslemleri.UseVisualStyleBackColor = true;
            btnKitapIslemleri.Click += btnKitapIslemleri_Click;
            // 
            // btnEmanetIslemleri
            // 
            btnEmanetIslemleri.Location = new Point(78, 135);
            btnEmanetIslemleri.Name = "btnEmanetIslemleri";
            btnEmanetIslemleri.Size = new Size(205, 29);
            btnEmanetIslemleri.TabIndex = 2;
            btnEmanetIslemleri.Text = "Emanet - İade İşlemleri";
            btnEmanetIslemleri.UseVisualStyleBackColor = true;
            btnEmanetIslemleri.Click += btnEmanetIslemleri_Click;
            // 
            // btnIstatistikler
            // 
            btnIstatistikler.Location = new Point(78, 188);
            btnIstatistikler.Name = "btnIstatistikler";
            btnIstatistikler.Size = new Size(156, 29);
            btnIstatistikler.TabIndex = 3;
            btnIstatistikler.Text = "Kütüphane Analizi";
            btnIstatistikler.UseVisualStyleBackColor = true;
            btnIstatistikler.Click += btnIstatistikler_Click;
            // 
            // btnCikis
            // 
            btnCikis.Location = new Point(78, 239);
            btnCikis.Name = "btnCikis";
            btnCikis.Size = new Size(156, 29);
            btnCikis.TabIndex = 4;
            btnCikis.Text = "Güvenli Çıkış";
            btnCikis.UseVisualStyleBackColor = true;
            btnCikis.Click += btnCikis_Click;
            // 
            // AnaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1127, 450);
            Controls.Add(btnCikis);
            Controls.Add(btnIstatistikler);
            Controls.Add(btnEmanetIslemleri);
            Controls.Add(btnKitapIslemleri);
            Controls.Add(btnUyeIslemleri);
            Name = "AnaForm";
            Text = "Kütüphane Otomasyonu - Ana Menü";
            ResumeLayout(false);
        }

        #endregion

        private Button btnUyeIslemleri;
        private Button btnKitapIslemleri;
        private Button btnEmanetIslemleri;
        private Button btnIstatistikler;
        private Button btnCikis;
    }
}