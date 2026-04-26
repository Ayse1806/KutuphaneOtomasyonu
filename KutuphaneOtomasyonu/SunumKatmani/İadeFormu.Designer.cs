using System;
using System.Drawing;
using System.Windows.Forms;

namespace KutuphaneOtomasyonu.SunumKatmani
{
    partial class İadeFormu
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
            lblSecilenBilgi = new Label();
            btnIadeAl = new Button();
            dgvEmanetler = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvEmanetler).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(60, 43);
            label1.Name = "label1";
            label1.Size = new Size(188, 20);
            label1.Text = "İade Edilecek Kaydı Seçin : ";
            // 
            // lblSecilenBilgi
            // 
            lblSecilenBilgi.AutoSize = true;
            // 💡 HATA VEREN SATIR BU ŞEKİLDE DÜZELTİLDİ:
            lblSecilenBilgi.Font = new Font(lblSecilenBilgi.Font, FontStyle.Bold);
            lblSecilenBilgi.Location = new Point(254, 43);
            lblSecilenBilgi.Name = "lblSecilenBilgi";
            lblSecilenBilgi.Size = new Size(15, 20);
            lblSecilenBilgi.Text = "-";
            // 
            // btnIadeAl
            // 
            btnIadeAl.Location = new Point(617, 34);
            btnIadeAl.Name = "btnIadeAl";
            btnIadeAl.Size = new Size(150, 40);
            btnIadeAl.TabIndex = 1;
            btnIadeAl.Text = "Kitabı İade Al";
            btnIadeAl.UseVisualStyleBackColor = true;
            btnIadeAl.Click += btnIadeAl_Click;
            // 
            // dgvEmanetler
            // 
            dgvEmanetler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEmanetler.Location = new Point(60, 100);
            dgvEmanetler.Name = "dgvEmanetler";
            dgvEmanetler.RowHeadersWidth = 51;
            dgvEmanetler.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEmanetler.Size = new Size(707, 268);
            dgvEmanetler.CellClick += dgvEmanetler_CellClick;
            // 
            // İadeFormu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(850, 450);
            Controls.Add(lblSecilenBilgi);
            Controls.Add(dgvEmanetler);
            Controls.Add(btnIadeAl);
            Controls.Add(label1);
            Name = "İadeFormu";
            Text = "Kitap İade İşlemleri";
            Load += İadeFormu_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEmanetler).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblSecilenBilgi;
        private Button btnIadeAl;
        private DataGridView dgvEmanetler;
    }
}