namespace KutuphaneOtomasyonu.SunumKatmani
{
    partial class EmanetFormu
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
            cmbUyeler = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            cmbKitaplar = new ComboBox();
            label3 = new Label();
            dtpTeslim = new DateTimePicker();
            btnEmanetVer = new Button();
            dgvEmanetler = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvEmanetler).BeginInit();
            SuspendLayout();
            // 
            // cmbUyeler
            // 
            cmbUyeler.FormattingEnabled = true;
            cmbUyeler.Location = new Point(233, 35);
            cmbUyeler.Name = "cmbUyeler";
            cmbUyeler.Size = new Size(151, 28);
            cmbUyeler.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 38);
            label1.Name = "label1";
            label1.Size = new Size(95, 20);
            label1.TabIndex = 1;
            label1.Text = "Üye Seçiniz : ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(34, 90);
            label2.Name = "label2";
            label2.Size = new Size(105, 20);
            label2.TabIndex = 2;
            label2.Text = "Kitap Seçiniz : ";
            // 
            // cmbKitaplar
            // 
            cmbKitaplar.FormattingEnabled = true;
            cmbKitaplar.Location = new Point(233, 87);
            cmbKitaplar.Name = "cmbKitaplar";
            cmbKitaplar.Size = new Size(151, 28);
            cmbKitaplar.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(34, 147);
            label3.Name = "label3";
            label3.Size = new Size(88, 20);
            label3.TabIndex = 4;
            label3.Text = "İade Tarihi : ";
            // 
            // dtpTeslim
            // 
            dtpTeslim.Location = new Point(233, 142);
            dtpTeslim.Name = "dtpTeslim";
            dtpTeslim.Size = new Size(250, 27);
            dtpTeslim.TabIndex = 5;
            // 
            // btnEmanetVer
            // 
            btnEmanetVer.Location = new Point(592, 39);
            btnEmanetVer.Name = "btnEmanetVer";
            btnEmanetVer.Size = new Size(120, 40);
            btnEmanetVer.TabIndex = 6;
            btnEmanetVer.Text = "Emanet Ver";
            btnEmanetVer.UseVisualStyleBackColor = true;
            // 🚀 BU SATIR EKLENDİ: Butonu koda bağlar
            btnEmanetVer.Click += new EventHandler(btnEmanetVer_Click);
            // 
            // dgvEmanetler
            // 
            dgvEmanetler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmanetler.Location = new Point(762, 35);
            dgvEmanetler.Name = "dgvEmanetler";
            dgvEmanetler.RowHeadersWidth = 51;
            dgvEmanetler.Size = new Size(432, 152);
            dgvEmanetler.TabIndex = 7;
            // 
            // EmanetFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1217, 450);
            Controls.Add(dgvEmanetler);
            Controls.Add(btnEmanetVer);
            Controls.Add(dtpTeslim);
            Controls.Add(label3);
            Controls.Add(cmbKitaplar);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cmbUyeler);
            Name = "EmanetFormu";
            Text = "Emanet İşlemleri";
            // 🚀 BU SATIR EKLENDİ: Form açıldığında listeleri doldurur
            Load += new EventHandler(EmanetFormu_Load);
            ((System.ComponentModel.ISupportInitialize)dgvEmanetler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbUyeler;
        private Label label1;
        private Label label2;
        private ComboBox cmbKitaplar;
        private Label label3;
        private DateTimePicker dtpTeslim;
        private Button btnEmanetVer;
        private DataGridView dgvEmanetler;
    }
}