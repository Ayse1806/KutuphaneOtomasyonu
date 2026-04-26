namespace KutuphaneOtomasyonu.SunumKatmani
{
    partial class IstatistikFormu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlKategori = new System.Windows.Forms.Panel();
            this.pnlOkuma = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // pnlKategori
            // 
            this.pnlKategori.Location = new System.Drawing.Point(12, 12);
            this.pnlKategori.Name = "pnlKategori";
            this.pnlKategori.Size = new System.Drawing.Size(480, 400);
            this.pnlKategori.TabIndex = 0;
            // 
            // pnlOkuma
            // 
            this.pnlOkuma.Location = new System.Drawing.Point(510, 12);
            this.pnlOkuma.Name = "pnlOkuma";
            this.pnlOkuma.Size = new System.Drawing.Size(480, 400);
            this.pnlOkuma.TabIndex = 1;
            // 
            // IstatistikFormu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1020, 450);
            this.Controls.Add(this.pnlOkuma);
            this.Controls.Add(this.pnlKategori);
            this.Name = "IstatistikFormu";
            this.Text = "Kütüphane Analiz Paneli";
            this.Load += new System.EventHandler(this.IstatistikFormu_Load);
            this.ResumeLayout(false);
        }

        public System.Windows.Forms.Panel pnlKategori;
        public System.Windows.Forms.Panel pnlOkuma;
    }
}