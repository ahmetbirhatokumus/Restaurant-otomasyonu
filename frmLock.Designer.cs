namespace RestaurantOtomasyon
{
    partial class frmLock
    {
        private System.ComponentModel.IContainer components = null;

        // Top bar
        private System.Windows.Forms.Label lblSiparisler;
        private System.Windows.Forms.Label lblSiparisCount;

        // Order items grid
        private System.Windows.Forms.DataGridView dgvOrderItems;

        // Özel İndirim GroupBox
        private System.Windows.Forms.GroupBox grpOzelIndirim;
        private System.Windows.Forms.CheckBox chkIndirimUygula;

        // Ödeme Bilgileri GroupBox
        private System.Windows.Forms.GroupBox grpOdemeBilgileri;
        private System.Windows.Forms.Label lblIndirimLabel;
        private System.Windows.Forms.Label lblIndirimValue;
        private System.Windows.Forms.Label lblIndirimTL;
        private System.Windows.Forms.Label lblKDVLabel;
        private System.Windows.Forms.Label lblKDVValue;
        private System.Windows.Forms.Label lblKDVTL;
        private System.Windows.Forms.Label lblFiyatLabel;
        private System.Windows.Forms.Label lblFiyatValue;
        private System.Windows.Forms.Label lblFiyatTL;
        private System.Windows.Forms.Label lblAraToplamLabel;
        private System.Windows.Forms.Label lblAraToplamValue;
        private System.Windows.Forms.Label lblAraToplamTL;

        // Özel Aktivite
        private System.Windows.Forms.GroupBox grpOzelAktivite;
        private System.Windows.Forms.Label lblIndirimTutari;
        private System.Windows.Forms.TextBox txtIndirimTutari;

        // Ödeme Türü GroupBox
        private System.Windows.Forms.GroupBox grpOdemeTuru;
        private System.Windows.Forms.RadioButton rbNakit;
        private System.Windows.Forms.RadioButton rbKrediKarti;
        private System.Windows.Forms.RadioButton rbTicket;

        // Right side buttons
        private System.Windows.Forms.Button btnHesapOzeti;
        private System.Windows.Forms.Button btnHesapKapat;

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
            this.lblSiparisler = new System.Windows.Forms.Label();
            this.lblSiparisCount = new System.Windows.Forms.Label();
            this.dgvOrderItems = new System.Windows.Forms.DataGridView();
            this.grpOzelIndirim = new System.Windows.Forms.GroupBox();
            this.chkIndirimUygula = new System.Windows.Forms.CheckBox();
            this.grpOzelAktivite = new System.Windows.Forms.GroupBox();
            this.lblIndirimTutari = new System.Windows.Forms.Label();
            this.txtIndirimTutari = new System.Windows.Forms.TextBox();
            this.grpOdemeBilgileri = new System.Windows.Forms.GroupBox();
            this.lblIndirimLabel = new System.Windows.Forms.Label();
            this.lblIndirimValue = new System.Windows.Forms.Label();
            this.lblIndirimTL = new System.Windows.Forms.Label();
            this.lblKDVLabel = new System.Windows.Forms.Label();
            this.lblKDVValue = new System.Windows.Forms.Label();
            this.lblKDVTL = new System.Windows.Forms.Label();
            this.lblFiyatLabel = new System.Windows.Forms.Label();
            this.lblFiyatValue = new System.Windows.Forms.Label();
            this.lblFiyatTL = new System.Windows.Forms.Label();
            this.lblAraToplamLabel = new System.Windows.Forms.Label();
            this.lblAraToplamValue = new System.Windows.Forms.Label();
            this.lblAraToplamTL = new System.Windows.Forms.Label();
            this.grpOdemeTuru = new System.Windows.Forms.GroupBox();
            this.rbNakit = new System.Windows.Forms.RadioButton();
            this.rbKrediKarti = new System.Windows.Forms.RadioButton();
            this.rbTicket = new System.Windows.Forms.RadioButton();
            this.btnHesapOzeti = new System.Windows.Forms.Button();
            this.btnHesapKapat = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderItems)).BeginInit();
            this.grpOzelIndirim.SuspendLayout();
            this.grpOzelAktivite.SuspendLayout();
            this.grpOdemeBilgileri.SuspendLayout();
            this.grpOdemeTuru.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblSiparisler
            // 
            this.lblSiparisler.AutoSize = true;
            this.lblSiparisler.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSiparisler.ForeColor = System.Drawing.Color.White;
            this.lblSiparisler.Location = new System.Drawing.Point(17, 13);
            this.lblSiparisler.Name = "lblSiparisler";
            this.lblSiparisler.Size = new System.Drawing.Size(100, 28);
            this.lblSiparisler.TabIndex = 0;
            this.lblSiparisler.Text = "Siparişler";
            // 
            // lblSiparisCount
            // 
            this.lblSiparisCount.AutoSize = true;
            this.lblSiparisCount.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblSiparisCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.lblSiparisCount.Location = new System.Drawing.Point(126, 13);
            this.lblSiparisCount.Name = "lblSiparisCount";
            this.lblSiparisCount.Size = new System.Drawing.Size(24, 28);
            this.lblSiparisCount.TabIndex = 1;
            this.lblSiparisCount.Text = "0";
            // 
            // dgvOrderItems
            // 
            this.dgvOrderItems.AllowUserToAddRows = false;
            this.dgvOrderItems.AllowUserToDeleteRows = false;
            this.dgvOrderItems.BackgroundColor = System.Drawing.Color.White;
            this.dgvOrderItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvOrderItems.DefaultCellStyle = dataGridViewCellStyle1;
            this.dgvOrderItems.Location = new System.Drawing.Point(17, 47);
            this.dgvOrderItems.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgvOrderItems.Name = "dgvOrderItems";
            this.dgvOrderItems.ReadOnly = true;
            this.dgvOrderItems.RowHeadersWidth = 51;
            this.dgvOrderItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvOrderItems.Size = new System.Drawing.Size(549, 240);
            this.dgvOrderItems.TabIndex = 2;
            // 
            // grpOzelIndirim
            // 
            this.grpOzelIndirim.Controls.Add(this.chkIndirimUygula);
            this.grpOzelIndirim.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            this.grpOzelIndirim.ForeColor = System.Drawing.Color.White;
            this.grpOzelIndirim.Location = new System.Drawing.Point(583, 13);
            this.grpOzelIndirim.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpOzelIndirim.Name = "grpOzelIndirim";
            this.grpOzelIndirim.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpOzelIndirim.Size = new System.Drawing.Size(194, 93);
            this.grpOzelIndirim.TabIndex = 3;
            this.grpOzelIndirim.TabStop = false;
            this.grpOzelIndirim.Text = "Özel İndirim";
            // 
            // chkIndirimUygula
            // 
            this.chkIndirimUygula.AutoSize = true;
            this.chkIndirimUygula.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Italic);
            this.chkIndirimUygula.ForeColor = System.Drawing.Color.White;
            this.chkIndirimUygula.Location = new System.Drawing.Point(17, 40);
            this.chkIndirimUygula.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.chkIndirimUygula.Name = "chkIndirimUygula";
            this.chkIndirimUygula.Size = new System.Drawing.Size(156, 29);
            this.chkIndirimUygula.TabIndex = 0;
            this.chkIndirimUygula.Text = "İndirim Uygula";
            this.chkIndirimUygula.CheckedChanged += new System.EventHandler(this.chkIndirimUygula_CheckedChanged);
            // 
            // grpOzelAktivite
            // 
            this.grpOzelAktivite.Controls.Add(this.lblIndirimTutari);
            this.grpOzelAktivite.Controls.Add(this.txtIndirimTutari);
            this.grpOzelAktivite.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic);
            this.grpOzelAktivite.ForeColor = System.Drawing.Color.White;
            this.grpOzelAktivite.Location = new System.Drawing.Point(802, 13);
            this.grpOzelAktivite.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpOzelAktivite.Name = "grpOzelAktivite";
            this.grpOzelAktivite.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpOzelAktivite.Size = new System.Drawing.Size(194, 113);
            this.grpOzelAktivite.TabIndex = 4;
            this.grpOzelAktivite.TabStop = false;
            this.grpOzelAktivite.Text = "Özel Aktivite";
            // 
            // lblIndirimTutari
            // 
            this.lblIndirimTutari.AutoSize = true;
            this.lblIndirimTutari.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblIndirimTutari.ForeColor = System.Drawing.Color.White;
            this.lblIndirimTutari.Location = new System.Drawing.Point(11, 33);
            this.lblIndirimTutari.Name = "lblIndirimTutari";
            this.lblIndirimTutari.Size = new System.Drawing.Size(166, 23);
            this.lblIndirimTutari.TabIndex = 0;
            this.lblIndirimTutari.Text = "İndirim Tutarı Giriniz";
            // 
            // txtIndirimTutari
            // 
            this.txtIndirimTutari.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtIndirimTutari.Location = new System.Drawing.Point(11, 67);
            this.txtIndirimTutari.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtIndirimTutari.Name = "txtIndirimTutari";
            this.txtIndirimTutari.Size = new System.Drawing.Size(171, 32);
            this.txtIndirimTutari.TabIndex = 0;
            // 
            // grpOdemeBilgileri
            // 
            this.grpOdemeBilgileri.Controls.Add(this.lblIndirimLabel);
            this.grpOdemeBilgileri.Controls.Add(this.lblIndirimValue);
            this.grpOdemeBilgileri.Controls.Add(this.lblIndirimTL);
            this.grpOdemeBilgileri.Controls.Add(this.lblKDVLabel);
            this.grpOdemeBilgileri.Controls.Add(this.lblKDVValue);
            this.grpOdemeBilgileri.Controls.Add(this.lblKDVTL);
            this.grpOdemeBilgileri.Controls.Add(this.lblFiyatLabel);
            this.grpOdemeBilgileri.Controls.Add(this.lblFiyatValue);
            this.grpOdemeBilgileri.Controls.Add(this.lblFiyatTL);
            this.grpOdemeBilgileri.Controls.Add(this.lblAraToplamLabel);
            this.grpOdemeBilgileri.Controls.Add(this.lblAraToplamValue);
            this.grpOdemeBilgileri.Controls.Add(this.lblAraToplamTL);
            this.grpOdemeBilgileri.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpOdemeBilgileri.ForeColor = System.Drawing.Color.White;
            this.grpOdemeBilgileri.Location = new System.Drawing.Point(17, 300);
            this.grpOdemeBilgileri.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpOdemeBilgileri.Name = "grpOdemeBilgileri";
            this.grpOdemeBilgileri.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpOdemeBilgileri.Size = new System.Drawing.Size(274, 213);
            this.grpOdemeBilgileri.TabIndex = 5;
            this.grpOdemeBilgileri.TabStop = false;
            this.grpOdemeBilgileri.Text = "Ödeme Bilgileri";
            // 
            // lblIndirimLabel
            // 
            this.lblIndirimLabel.AutoSize = true;
            this.lblIndirimLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblIndirimLabel.ForeColor = System.Drawing.Color.White;
            this.lblIndirimLabel.Location = new System.Drawing.Point(11, 33);
            this.lblIndirimLabel.Name = "lblIndirimLabel";
            this.lblIndirimLabel.Size = new System.Drawing.Size(77, 25);
            this.lblIndirimLabel.TabIndex = 0;
            this.lblIndirimLabel.Text = "İndirim";
            // 
            // lblIndirimValue
            // 
            this.lblIndirimValue.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblIndirimValue.ForeColor = System.Drawing.Color.White;
            this.lblIndirimValue.Location = new System.Drawing.Point(149, 33);
            this.lblIndirimValue.Name = "lblIndirimValue";
            this.lblIndirimValue.Size = new System.Drawing.Size(69, 27);
            this.lblIndirimValue.TabIndex = 1;
            this.lblIndirimValue.Text = "0";
            this.lblIndirimValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblIndirimTL
            // 
            this.lblIndirimTL.AutoSize = true;
            this.lblIndirimTL.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblIndirimTL.ForeColor = System.Drawing.Color.White;
            this.lblIndirimTL.Location = new System.Drawing.Point(223, 33);
            this.lblIndirimTL.Name = "lblIndirimTL";
            this.lblIndirimTL.Size = new System.Drawing.Size(33, 25);
            this.lblIndirimTL.TabIndex = 2;
            this.lblIndirimTL.Text = "TL";
            // 
            // lblKDVLabel
            // 
            this.lblKDVLabel.AutoSize = true;
            this.lblKDVLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblKDVLabel.ForeColor = System.Drawing.Color.White;
            this.lblKDVLabel.Location = new System.Drawing.Point(11, 73);
            this.lblKDVLabel.Name = "lblKDVLabel";
            this.lblKDVLabel.Size = new System.Drawing.Size(51, 25);
            this.lblKDVLabel.TabIndex = 3;
            this.lblKDVLabel.Text = "KDV";
            // 
            // lblKDVValue
            // 
            this.lblKDVValue.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblKDVValue.ForeColor = System.Drawing.Color.White;
            this.lblKDVValue.Location = new System.Drawing.Point(149, 73);
            this.lblKDVValue.Name = "lblKDVValue";
            this.lblKDVValue.Size = new System.Drawing.Size(69, 27);
            this.lblKDVValue.TabIndex = 4;
            this.lblKDVValue.Text = "0";
            this.lblKDVValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblKDVTL
            // 
            this.lblKDVTL.AutoSize = true;
            this.lblKDVTL.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblKDVTL.ForeColor = System.Drawing.Color.White;
            this.lblKDVTL.Location = new System.Drawing.Point(223, 73);
            this.lblKDVTL.Name = "lblKDVTL";
            this.lblKDVTL.Size = new System.Drawing.Size(33, 25);
            this.lblKDVTL.TabIndex = 5;
            this.lblKDVTL.Text = "TL";
            // 
            // lblFiyatLabel
            // 
            this.lblFiyatLabel.AutoSize = true;
            this.lblFiyatLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblFiyatLabel.ForeColor = System.Drawing.Color.White;
            this.lblFiyatLabel.Location = new System.Drawing.Point(11, 113);
            this.lblFiyatLabel.Name = "lblFiyatLabel";
            this.lblFiyatLabel.Size = new System.Drawing.Size(54, 25);
            this.lblFiyatLabel.TabIndex = 6;
            this.lblFiyatLabel.Text = "Fiyat";
            // 
            // lblFiyatValue
            // 
            this.lblFiyatValue.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblFiyatValue.ForeColor = System.Drawing.Color.White;
            this.lblFiyatValue.Location = new System.Drawing.Point(149, 113);
            this.lblFiyatValue.Name = "lblFiyatValue";
            this.lblFiyatValue.Size = new System.Drawing.Size(69, 27);
            this.lblFiyatValue.TabIndex = 7;
            this.lblFiyatValue.Text = "0";
            this.lblFiyatValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblFiyatTL
            // 
            this.lblFiyatTL.AutoSize = true;
            this.lblFiyatTL.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblFiyatTL.ForeColor = System.Drawing.Color.White;
            this.lblFiyatTL.Location = new System.Drawing.Point(223, 113);
            this.lblFiyatTL.Name = "lblFiyatTL";
            this.lblFiyatTL.Size = new System.Drawing.Size(33, 25);
            this.lblFiyatTL.TabIndex = 8;
            this.lblFiyatTL.Text = "TL";
            // 
            // lblAraToplamLabel
            // 
            this.lblAraToplamLabel.AutoSize = true;
            this.lblAraToplamLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblAraToplamLabel.ForeColor = System.Drawing.Color.White;
            this.lblAraToplamLabel.Location = new System.Drawing.Point(11, 160);
            this.lblAraToplamLabel.Name = "lblAraToplamLabel";
            this.lblAraToplamLabel.Size = new System.Drawing.Size(113, 25);
            this.lblAraToplamLabel.TabIndex = 9;
            this.lblAraToplamLabel.Text = "Ara Toplam";
            // 
            // lblAraToplamValue
            // 
            this.lblAraToplamValue.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblAraToplamValue.ForeColor = System.Drawing.Color.White;
            this.lblAraToplamValue.Location = new System.Drawing.Point(149, 160);
            this.lblAraToplamValue.Name = "lblAraToplamValue";
            this.lblAraToplamValue.Size = new System.Drawing.Size(69, 27);
            this.lblAraToplamValue.TabIndex = 10;
            this.lblAraToplamValue.Text = "0";
            this.lblAraToplamValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblAraToplamTL
            // 
            this.lblAraToplamTL.AutoSize = true;
            this.lblAraToplamTL.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblAraToplamTL.ForeColor = System.Drawing.Color.White;
            this.lblAraToplamTL.Location = new System.Drawing.Point(223, 160);
            this.lblAraToplamTL.Name = "lblAraToplamTL";
            this.lblAraToplamTL.Size = new System.Drawing.Size(33, 25);
            this.lblAraToplamTL.TabIndex = 11;
            this.lblAraToplamTL.Text = "TL";
            // 
            // grpOdemeTuru
            // 
            this.grpOdemeTuru.Controls.Add(this.rbNakit);
            this.grpOdemeTuru.Controls.Add(this.rbKrediKarti);
            this.grpOdemeTuru.Controls.Add(this.rbTicket);
            this.grpOdemeTuru.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpOdemeTuru.ForeColor = System.Drawing.Color.White;
            this.grpOdemeTuru.Location = new System.Drawing.Point(303, 300);
            this.grpOdemeTuru.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpOdemeTuru.Name = "grpOdemeTuru";
            this.grpOdemeTuru.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.grpOdemeTuru.Size = new System.Drawing.Size(229, 213);
            this.grpOdemeTuru.TabIndex = 6;
            this.grpOdemeTuru.TabStop = false;
            this.grpOdemeTuru.Text = "Ödeme Türü";
            // 
            // rbNakit
            // 
            this.rbNakit.AutoSize = true;
            this.rbNakit.Checked = true;
            this.rbNakit.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.rbNakit.ForeColor = System.Drawing.Color.White;
            this.rbNakit.Location = new System.Drawing.Point(23, 40);
            this.rbNakit.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.rbNakit.Name = "rbNakit";
            this.rbNakit.Size = new System.Drawing.Size(85, 32);
            this.rbNakit.TabIndex = 0;
            this.rbNakit.TabStop = true;
            this.rbNakit.Text = "Nakit";
            // 
            // rbKrediKarti
            // 
            this.rbKrediKarti.AutoSize = true;
            this.rbKrediKarti.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.rbKrediKarti.ForeColor = System.Drawing.Color.White;
            this.rbKrediKarti.Location = new System.Drawing.Point(23, 93);
            this.rbKrediKarti.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.rbKrediKarti.Name = "rbKrediKarti";
            this.rbKrediKarti.Size = new System.Drawing.Size(136, 32);
            this.rbKrediKarti.TabIndex = 1;
            this.rbKrediKarti.Text = "Kredi Kartı";
            // 
            // rbTicket
            // 
            this.rbTicket.AutoSize = true;
            this.rbTicket.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.rbTicket.ForeColor = System.Drawing.Color.White;
            this.rbTicket.Location = new System.Drawing.Point(23, 147);
            this.rbTicket.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.rbTicket.Name = "rbTicket";
            this.rbTicket.Size = new System.Drawing.Size(91, 32);
            this.rbTicket.TabIndex = 2;
            this.rbTicket.Text = "Ticket";
            // 
            // btnHesapOzeti
            // 
            this.btnHesapOzeti.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(150)))), ((int)(((byte)(80)))));
            this.btnHesapOzeti.FlatAppearance.BorderSize = 0;
            this.btnHesapOzeti.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHesapOzeti.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnHesapOzeti.ForeColor = System.Drawing.Color.White;
            this.btnHesapOzeti.Location = new System.Drawing.Point(583, 133);
            this.btnHesapOzeti.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnHesapOzeti.Name = "btnHesapOzeti";
            this.btnHesapOzeti.Size = new System.Drawing.Size(194, 120);
            this.btnHesapOzeti.TabIndex = 7;
            this.btnHesapOzeti.Text = "🔍\nHESAP\nÖZETİ";
            this.btnHesapOzeti.UseVisualStyleBackColor = false;
            this.btnHesapOzeti.Click += new System.EventHandler(this.btnHesapOzeti_Click);
            // 
            // btnHesapKapat
            // 
            this.btnHesapKapat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(50)))), ((int)(((byte)(20)))));
            this.btnHesapKapat.FlatAppearance.BorderSize = 0;
            this.btnHesapKapat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHesapKapat.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnHesapKapat.ForeColor = System.Drawing.Color.White;
            this.btnHesapKapat.Location = new System.Drawing.Point(583, 267);
            this.btnHesapKapat.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnHesapKapat.Name = "btnHesapKapat";
            this.btnHesapKapat.Size = new System.Drawing.Size(194, 120);
            this.btnHesapKapat.TabIndex = 8;
            this.btnHesapKapat.Text = "☑\nHESAP\nKAPAT";
            this.btnHesapKapat.UseVisualStyleBackColor = false;
            this.btnHesapKapat.Click += new System.EventHandler(this.btnHesapKapat_Click);
            // 
            // frmLock
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.ClientSize = new System.Drawing.Size(1056, 533);
            this.Controls.Add(this.lblSiparisler);
            this.Controls.Add(this.lblSiparisCount);
            this.Controls.Add(this.dgvOrderItems);
            this.Controls.Add(this.grpOzelIndirim);
            this.Controls.Add(this.grpOzelAktivite);
            this.Controls.Add(this.grpOdemeBilgileri);
            this.Controls.Add(this.grpOdemeTuru);
            this.Controls.Add(this.btnHesapOzeti);
            this.Controls.Add(this.btnHesapKapat);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmLock";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ödeme";
            this.Load += new System.EventHandler(this.PaymentForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvOrderItems)).EndInit();
            this.grpOzelIndirim.ResumeLayout(false);
            this.grpOzelIndirim.PerformLayout();
            this.grpOzelAktivite.ResumeLayout(false);
            this.grpOzelAktivite.PerformLayout();
            this.grpOdemeBilgileri.ResumeLayout(false);
            this.grpOdemeBilgileri.PerformLayout();
            this.grpOdemeTuru.ResumeLayout(false);
            this.grpOdemeTuru.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
