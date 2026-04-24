namespace RestaurantOtomasyon
{
    partial class frmRezervarsyon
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

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            
            // Labels
            this.lblTarih = new System.Windows.Forms.Label();
            this.lblMasaSec = new System.Windows.Forms.Label();
            this.lblKisiSayisi = new System.Windows.Forms.Label();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.lblMusteri = new System.Windows.Forms.Label();
            this.lblTelefon = new System.Windows.Forms.Label();
            this.lblAdres = new System.Windows.Forms.Label();

            // Inputs
            this.dtpTarih = new System.Windows.Forms.DateTimePicker();
            this.cmbMasaSec = new System.Windows.Forms.ComboBox();
            this.cmbKisiSayisi = new System.Windows.Forms.ComboBox();
            this.txtAciklama = new System.Windows.Forms.TextBox();
            this.txtMusteri = new System.Windows.Forms.TextBox();
            this.txtTelefon = new System.Windows.Forms.TextBox();
            this.txtAdres = new System.Windows.Forms.TextBox();

            // DataGridView
            this.dgvMusteriler = new System.Windows.Forms.DataGridView();
            this.colAd = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSoyad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTelefon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAdres = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();

            // Buttons - Main
            this.btnYeniMusteri = new System.Windows.Forms.Button();
            this.btnRezervasyonAc = new System.Windows.Forms.Button();
            this.btnRezervasyonlar = new System.Windows.Forms.Button();
            this.btnMusteriGuncelle = new System.Windows.Forms.Button();
            this.btnGeriDonBuyuk = new System.Windows.Forms.Button();

            // Buttons - Small
            this.btnGeriKucuk = new System.Windows.Forms.Button();
            this.btnCikisKucuk = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvMusteriler)).BeginInit();
            this.SuspendLayout();

            // lblTarih
            this.lblTarih.AutoSize = true;
            this.lblTarih.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular);
            this.lblTarih.ForeColor = System.Drawing.Color.White;
            this.lblTarih.Location = new System.Drawing.Point(40, 50);
            this.lblTarih.Name = "lblTarih";
            this.lblTarih.Size = new System.Drawing.Size(64, 28);
            this.lblTarih.Text = "Tarih :";
            // 
            // dtpTarih
            // 
            this.dtpTarih.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.dtpTarih.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTarih.Location = new System.Drawing.Point(130, 48);
            this.dtpTarih.Name = "dtpTarih";
            this.dtpTarih.Size = new System.Drawing.Size(200, 34);
            // 
            // lblMasaSec
            // 
            this.lblMasaSec.AutoSize = true;
            this.lblMasaSec.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular);
            this.lblMasaSec.ForeColor = System.Drawing.Color.White;
            this.lblMasaSec.Location = new System.Drawing.Point(10, 95);
            this.lblMasaSec.Name = "lblMasaSec";
            this.lblMasaSec.Size = new System.Drawing.Size(102, 28);
            this.lblMasaSec.Text = "Masa Seç :";
            // 
            // cmbMasaSec
            // 
            this.cmbMasaSec.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cmbMasaSec.FormattingEnabled = true;
            this.cmbMasaSec.Location = new System.Drawing.Point(130, 92);
            this.cmbMasaSec.Name = "cmbMasaSec";
            this.cmbMasaSec.Size = new System.Drawing.Size(200, 36);
            // 
            // lblKisiSayisi
            // 
            this.lblKisiSayisi.AutoSize = true;
            this.lblKisiSayisi.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular);
            this.lblKisiSayisi.ForeColor = System.Drawing.Color.White;
            this.lblKisiSayisi.Location = new System.Drawing.Point(10, 140);
            this.lblKisiSayisi.Name = "lblKisiSayisi";
            this.lblKisiSayisi.Size = new System.Drawing.Size(104, 28);
            this.lblKisiSayisi.Text = "Kişi Sayısı :";
            // 
            // cmbKisiSayisi
            // 
            this.cmbKisiSayisi.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cmbKisiSayisi.FormattingEnabled = true;
            this.cmbKisiSayisi.Location = new System.Drawing.Point(130, 137);
            this.cmbKisiSayisi.Name = "cmbKisiSayisi";
            this.cmbKisiSayisi.Size = new System.Drawing.Size(200, 36);
            // 
            // lblAciklama
            // 
            this.lblAciklama.AutoSize = true;
            this.lblAciklama.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular);
            this.lblAciklama.ForeColor = System.Drawing.Color.White;
            this.lblAciklama.Location = new System.Drawing.Point(10, 185);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new System.Drawing.Size(102, 28);
            this.lblAciklama.Text = "Açıklama :";
            // 
            // txtAciklama
            // 
            this.txtAciklama.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtAciklama.Location = new System.Drawing.Point(130, 182);
            this.txtAciklama.Multiline = true;
            this.txtAciklama.Name = "txtAciklama";
            this.txtAciklama.Size = new System.Drawing.Size(200, 200);

            // lblMusteri
            this.lblMusteri.AutoSize = true;
            this.lblMusteri.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular);
            this.lblMusteri.ForeColor = System.Drawing.Color.White;
            this.lblMusteri.Location = new System.Drawing.Point(400, 10);
            this.lblMusteri.Name = "lblMusteri";
            this.lblMusteri.Size = new System.Drawing.Size(117, 32);
            this.lblMusteri.Text = "MÜŞTERİ";
            // 
            // txtMusteri
            // 
            this.txtMusteri.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.txtMusteri.Location = new System.Drawing.Point(400, 48);
            this.txtMusteri.Name = "txtMusteri";
            this.txtMusteri.Size = new System.Drawing.Size(200, 39);
            // 
            // lblTelefon
            // 
            this.lblTelefon.AutoSize = true;
            this.lblTelefon.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular);
            this.lblTelefon.ForeColor = System.Drawing.Color.White;
            this.lblTelefon.Location = new System.Drawing.Point(620, 10);
            this.lblTelefon.Name = "lblTelefon";
            this.lblTelefon.Size = new System.Drawing.Size(115, 32);
            this.lblTelefon.Text = "TELEFON";
            // 
            // txtTelefon
            // 
            this.txtTelefon.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.txtTelefon.Location = new System.Drawing.Point(620, 48);
            this.txtTelefon.Name = "txtTelefon";
            this.txtTelefon.Size = new System.Drawing.Size(200, 39);
            // 
            // lblAdres
            // 
            this.lblAdres.AutoSize = true;
            this.lblAdres.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular);
            this.lblAdres.ForeColor = System.Drawing.Color.White;
            this.lblAdres.Location = new System.Drawing.Point(840, 10);
            this.lblAdres.Name = "lblAdres";
            this.lblAdres.Size = new System.Drawing.Size(89, 32);
            this.lblAdres.Text = "ADRES";
            // 
            // txtAdres
            // 
            this.txtAdres.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.txtAdres.Location = new System.Drawing.Point(840, 48);
            this.txtAdres.Name = "txtAdres";
            this.txtAdres.Size = new System.Drawing.Size(260, 39);
            // 
            // dgvMusteriler
            // 
            this.dgvMusteriler.AllowUserToAddRows = false;
            this.dgvMusteriler.AllowUserToDeleteRows = false;
            this.dgvMusteriler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMusteriler.BackgroundColor = System.Drawing.Color.White;
            
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvMusteriler.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvMusteriler.ColumnHeadersHeight = 40;
            
            this.dgvMusteriler.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colAd,
            this.colSoyad,
            this.colTelefon,
            this.colAdres,
            this.colEmail});
            
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 11F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvMusteriler.DefaultCellStyle = dataGridViewCellStyle2;
            
            this.dgvMusteriler.Location = new System.Drawing.Point(400, 100);
            this.dgvMusteriler.Name = "dgvMusteriler";
            this.dgvMusteriler.ReadOnly = true;
            this.dgvMusteriler.RowHeadersVisible = false;
            this.dgvMusteriler.RowTemplate.Height = 35;
            this.dgvMusteriler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMusteriler.Size = new System.Drawing.Size(700, 320);
            this.dgvMusteriler.SelectionChanged += new System.EventHandler(this.dgvMusteriler_SelectionChanged);

            // Columns
            this.colAd.HeaderText = "Ad";
            this.colAd.Name = "colAd";
            this.colAd.ReadOnly = true;
            
            this.colSoyad.HeaderText = "Soyad";
            this.colSoyad.Name = "colSoyad";
            this.colSoyad.ReadOnly = true;
            
            this.colTelefon.HeaderText = "Telefon";
            this.colTelefon.Name = "colTelefon";
            this.colTelefon.ReadOnly = true;
            
            this.colAdres.HeaderText = "Adres";
            this.colAdres.Name = "colAdres";
            this.colAdres.ReadOnly = true;
            
            this.colEmail.HeaderText = "Email";
            this.colEmail.Name = "colEmail";
            this.colEmail.ReadOnly = true;

            // btnYeniMusteri
            this.btnYeniMusteri.BackColor = System.Drawing.Color.FromArgb(0, 150, 255);
            this.btnYeniMusteri.FlatAppearance.BorderSize = 0;
            this.btnYeniMusteri.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYeniMusteri.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnYeniMusteri.ForeColor = System.Drawing.Color.White;
            this.btnYeniMusteri.Location = new System.Drawing.Point(20, 440);
            this.btnYeniMusteri.Name = "btnYeniMusteri";
            this.btnYeniMusteri.Size = new System.Drawing.Size(260, 110);
            this.btnYeniMusteri.Text = "👤   YENİ\r\n     MÜŞTERİ";
            this.btnYeniMusteri.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnYeniMusteri.UseVisualStyleBackColor = false;
            this.btnYeniMusteri.Click += new System.EventHandler(this.btnYeniMusteri_Click);

            // btnRezervasyonAc
            this.btnRezervasyonAc.BackColor = System.Drawing.Color.FromArgb(255, 80, 0);
            this.btnRezervasyonAc.FlatAppearance.BorderSize = 0;
            this.btnRezervasyonAc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRezervasyonAc.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnRezervasyonAc.ForeColor = System.Drawing.Color.White;
            this.btnRezervasyonAc.Location = new System.Drawing.Point(290, 440);
            this.btnRezervasyonAc.Name = "btnRezervasyonAc";
            this.btnRezervasyonAc.Size = new System.Drawing.Size(260, 110);
            this.btnRezervasyonAc.Text = "📅   REZERVASYONU\r\n           AÇ";
            this.btnRezervasyonAc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnRezervasyonAc.UseVisualStyleBackColor = false;
            this.btnRezervasyonAc.Click += new System.EventHandler(this.btnRezervasyonAc_Click);

            // btnRezervasyonlar
            this.btnRezervasyonlar.BackColor = System.Drawing.Color.FromArgb(255, 165, 0);
            this.btnRezervasyonlar.FlatAppearance.BorderSize = 0;
            this.btnRezervasyonlar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRezervasyonlar.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnRezervasyonlar.ForeColor = System.Drawing.Color.White;
            this.btnRezervasyonlar.Location = new System.Drawing.Point(560, 440);
            this.btnRezervasyonlar.Name = "btnRezervasyonlar";
            this.btnRezervasyonlar.Size = new System.Drawing.Size(260, 110);
            this.btnRezervasyonlar.Text = "✅   REZERVASYONLAR";
            this.btnRezervasyonlar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnRezervasyonlar.UseVisualStyleBackColor = false;
            // this.btnRezervasyonlar.Click += new System.EventHandler(this.btnRezervasyonlar_Click); // Opsiyonel

            // btnMusteriGuncelle
            this.btnMusteriGuncelle.BackColor = System.Drawing.Color.FromArgb(50, 50, 255);
            this.btnMusteriGuncelle.FlatAppearance.BorderSize = 0;
            this.btnMusteriGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMusteriGuncelle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnMusteriGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnMusteriGuncelle.Location = new System.Drawing.Point(830, 440);
            this.btnMusteriGuncelle.Name = "btnMusteriGuncelle";
            this.btnMusteriGuncelle.Size = new System.Drawing.Size(260, 110);
            this.btnMusteriGuncelle.Text = "🔄   MÜŞTERİ\r\n         GÜNCELLE";
            this.btnMusteriGuncelle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnMusteriGuncelle.UseVisualStyleBackColor = false;
            this.btnMusteriGuncelle.Click += new System.EventHandler(this.btnMusteriGuncelle_Click);

            // btnGeriDonBuyuk
            this.btnGeriDonBuyuk.BackColor = System.Drawing.Color.FromArgb(0, 0, 160);
            this.btnGeriDonBuyuk.FlatAppearance.BorderSize = 0;
            this.btnGeriDonBuyuk.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGeriDonBuyuk.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnGeriDonBuyuk.ForeColor = System.Drawing.Color.White;
            this.btnGeriDonBuyuk.Location = new System.Drawing.Point(1100, 440);
            this.btnGeriDonBuyuk.Name = "btnGeriDonBuyuk";
            this.btnGeriDonBuyuk.Size = new System.Drawing.Size(120, 110);
            this.btnGeriDonBuyuk.Text = "↩️\r\nGERİ DÖN";
            this.btnGeriDonBuyuk.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnGeriDonBuyuk.UseVisualStyleBackColor = false;
            this.btnGeriDonBuyuk.Click += new System.EventHandler(this.btnGeriDon_Click);

            // btnGeriKucuk
            this.btnGeriKucuk.BackColor = System.Drawing.Color.FromArgb(0, 0, 160);
            this.btnGeriKucuk.FlatAppearance.BorderSize = 0;
            this.btnGeriKucuk.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGeriKucuk.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.btnGeriKucuk.ForeColor = System.Drawing.Color.White;
            this.btnGeriKucuk.Location = new System.Drawing.Point(10, 580);
            this.btnGeriKucuk.Name = "btnGeriKucuk";
            this.btnGeriKucuk.Size = new System.Drawing.Size(50, 50);
            this.btnGeriKucuk.Text = "↺";
            this.btnGeriKucuk.UseVisualStyleBackColor = false;
            this.btnGeriKucuk.Click += new System.EventHandler(this.btnGeriDon_Click);

            // btnCikisKucuk
            this.btnCikisKucuk.BackColor = System.Drawing.Color.Red;
            this.btnCikisKucuk.FlatAppearance.BorderSize = 0;
            this.btnCikisKucuk.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikisKucuk.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnCikisKucuk.ForeColor = System.Drawing.Color.White;
            this.btnCikisKucuk.Location = new System.Drawing.Point(70, 580);
            this.btnCikisKucuk.Name = "btnCikisKucuk";
            this.btnCikisKucuk.Size = new System.Drawing.Size(50, 50);
            this.btnCikisKucuk.Text = "⏸";
            this.btnCikisKucuk.UseVisualStyleBackColor = false;
            this.btnCikisKucuk.Click += new System.EventHandler(this.btnCikis_Click);

            // RezervasyonlarForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(43, 43, 43);
            this.ClientSize = new System.Drawing.Size(1250, 650);
            this.Controls.Add(this.btnCikisKucuk);
            this.Controls.Add(this.btnGeriKucuk);
            this.Controls.Add(this.btnGeriDonBuyuk);
            this.Controls.Add(this.btnMusteriGuncelle);
            this.Controls.Add(this.btnRezervasyonlar);
            this.Controls.Add(this.btnRezervasyonAc);
            this.Controls.Add(this.btnYeniMusteri);
            this.Controls.Add(this.dgvMusteriler);
            this.Controls.Add(this.txtAdres);
            this.Controls.Add(this.lblAdres);
            this.Controls.Add(this.txtTelefon);
            this.Controls.Add(this.lblTelefon);
            this.Controls.Add(this.txtMusteri);
            this.Controls.Add(this.lblMusteri);
            this.Controls.Add(this.txtAciklama);
            this.Controls.Add(this.lblAciklama);
            this.Controls.Add(this.cmbKisiSayisi);
            this.Controls.Add(this.lblKisiSayisi);
            this.Controls.Add(this.cmbMasaSec);
            this.Controls.Add(this.lblMasaSec);
            this.Controls.Add(this.dtpTarih);
            this.Controls.Add(this.lblTarih);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "RezervasyonlarForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Rezervasyonlar";
            this.Load += new System.EventHandler(this.RezervasyonlarForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMusteriler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTarih;
        private System.Windows.Forms.DateTimePicker dtpTarih;
        private System.Windows.Forms.Label lblMasaSec;
        private System.Windows.Forms.ComboBox cmbMasaSec;
        private System.Windows.Forms.Label lblKisiSayisi;
        private System.Windows.Forms.ComboBox cmbKisiSayisi;
        private System.Windows.Forms.Label lblAciklama;
        private System.Windows.Forms.TextBox txtAciklama;
        
        private System.Windows.Forms.Label lblMusteri;
        private System.Windows.Forms.TextBox txtMusteri;
        private System.Windows.Forms.Label lblTelefon;
        private System.Windows.Forms.TextBox txtTelefon;
        private System.Windows.Forms.Label lblAdres;
        private System.Windows.Forms.TextBox txtAdres;
        
        private System.Windows.Forms.DataGridView dgvMusteriler;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAd;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoyad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTelefon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colAdres;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        
        private System.Windows.Forms.Button btnYeniMusteri;
        private System.Windows.Forms.Button btnRezervasyonAc;
        private System.Windows.Forms.Button btnRezervasyonlar;
        private System.Windows.Forms.Button btnMusteriGuncelle;
        private System.Windows.Forms.Button btnGeriDonBuyuk;
        private System.Windows.Forms.Button btnGeriKucuk;
        private System.Windows.Forms.Button btnCikisKucuk;
    }
}
