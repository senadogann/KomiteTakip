namespace KomiteTakip.UI;

partial class UyeFormu
{
    private System.ComponentModel.IContainer components = null!;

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
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
        pnlUye = new System.Windows.Forms.Panel();
        lblUyeBaslik = new System.Windows.Forms.Label();
        lblAdSoyad = new System.Windows.Forms.Label();
        txtAdSoyad = new System.Windows.Forms.TextBox();
        lblOgrenciNo = new System.Windows.Forms.Label();
        txtOgrenciNo = new System.Windows.Forms.TextBox();
        lblKomite = new System.Windows.Forms.Label();
        cmbKomite = new System.Windows.Forms.ComboBox();
        btnEkle = new System.Windows.Forms.Button();
        btnGuncelle = new System.Windows.Forms.Button();
        btnTemizle = new System.Windows.Forms.Button();
        btnPasif = new System.Windows.Forms.Button();
        btnAktif = new System.Windows.Forms.Button();
        pnlKomite = new System.Windows.Forms.Panel();
        lblKomiteBaslik = new System.Windows.Forms.Label();
        txtYeniKomite = new System.Windows.Forms.TextBox();
        btnKomiteEkle = new System.Windows.Forms.Button();
        pnlListe = new System.Windows.Forms.Panel();
        lblAra = new System.Windows.Forms.Label();
        txtAra = new System.Windows.Forms.TextBox();
        cmbKomiteFiltre = new System.Windows.Forms.ComboBox();
        chkPasifler = new System.Windows.Forms.CheckBox();
        colUyelerAd = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colUyelerNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colUyelerKomite = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colUyelerDurum = new System.Windows.Forms.DataGridViewTextBoxColumn();
        dgvUyeler = new System.Windows.Forms.DataGridView();
        lblMesaj = new System.Windows.Forms.Label();
        pnlUye.SuspendLayout();
        pnlKomite.SuspendLayout();
        pnlListe.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvUyeler).BeginInit();
        SuspendLayout();
        // 
        // pnlUye
        // 
        pnlUye.Controls.Add(lblUyeBaslik);
        pnlUye.Controls.Add(lblAdSoyad);
        pnlUye.Controls.Add(txtAdSoyad);
        pnlUye.Controls.Add(lblOgrenciNo);
        pnlUye.Controls.Add(txtOgrenciNo);
        pnlUye.Controls.Add(lblKomite);
        pnlUye.Controls.Add(cmbKomite);
        pnlUye.Controls.Add(btnEkle);
        pnlUye.Controls.Add(btnGuncelle);
        pnlUye.Controls.Add(btnTemizle);
        pnlUye.Controls.Add(btnPasif);
        pnlUye.Controls.Add(btnAktif);
        pnlUye.BackColor = System.Drawing.Color.White;
        pnlUye.Location = new System.Drawing.Point(20, 20);
        pnlUye.Name = "pnlUye";
        pnlUye.Size = new System.Drawing.Size(300, 300);
        // 
        // lblUyeBaslik
        // 
        lblUyeBaslik.AutoSize = true;
        lblUyeBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblUyeBaslik.ForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        lblUyeBaslik.Text = "Üye bilgileri";
        lblUyeBaslik.Location = new System.Drawing.Point(16, 12);
        lblUyeBaslik.Name = "lblUyeBaslik";
        // 
        // lblAdSoyad
        // 
        lblAdSoyad.AutoSize = true;
        lblAdSoyad.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblAdSoyad.ForeColor = System.Drawing.Color.FromArgb(91, 103, 122);
        lblAdSoyad.Text = "Ad soyad";
        lblAdSoyad.Location = new System.Drawing.Point(16, 42);
        lblAdSoyad.Name = "lblAdSoyad";
        // 
        // txtAdSoyad
        // 
        txtAdSoyad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        txtAdSoyad.MaxLength = 100;
        txtAdSoyad.Location = new System.Drawing.Point(16, 62);
        txtAdSoyad.Name = "txtAdSoyad";
        txtAdSoyad.Size = new System.Drawing.Size(268, 25);
        txtAdSoyad.TabIndex = 0;
        // 
        // lblOgrenciNo
        // 
        lblOgrenciNo.AutoSize = true;
        lblOgrenciNo.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblOgrenciNo.ForeColor = System.Drawing.Color.FromArgb(91, 103, 122);
        lblOgrenciNo.Text = "Öğrenci numarası";
        lblOgrenciNo.Location = new System.Drawing.Point(16, 96);
        lblOgrenciNo.Name = "lblOgrenciNo";
        // 
        // txtOgrenciNo
        // 
        txtOgrenciNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        txtOgrenciNo.MaxLength = 20;
        txtOgrenciNo.Location = new System.Drawing.Point(16, 116);
        txtOgrenciNo.Name = "txtOgrenciNo";
        txtOgrenciNo.Size = new System.Drawing.Size(268, 25);
        txtOgrenciNo.TabIndex = 1;
        // 
        // lblKomite
        // 
        lblKomite.AutoSize = true;
        lblKomite.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblKomite.ForeColor = System.Drawing.Color.FromArgb(91, 103, 122);
        lblKomite.Text = "Komite";
        lblKomite.Location = new System.Drawing.Point(16, 150);
        lblKomite.Name = "lblKomite";
        // 
        // cmbKomite
        // 
        cmbKomite.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbKomite.FormattingEnabled = true;
        cmbKomite.Location = new System.Drawing.Point(16, 170);
        cmbKomite.Name = "cmbKomite";
        cmbKomite.Size = new System.Drawing.Size(268, 25);
        cmbKomite.TabIndex = 2;
        // 
        // btnEkle
        // 
        btnEkle.FlatAppearance.BorderSize = 0;
        btnEkle.BackColor = System.Drawing.Color.FromArgb(1, 80, 225);
        btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnEkle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        btnEkle.ForeColor = System.Drawing.Color.White;
        btnEkle.Text = "Ekle";
        btnEkle.UseVisualStyleBackColor = false;
        btnEkle.Location = new System.Drawing.Point(16, 212);
        btnEkle.Name = "btnEkle";
        btnEkle.Size = new System.Drawing.Size(84, 34);
        btnEkle.TabIndex = 3;
        btnEkle.Click += BtnEkle_Click;
        // 
        // btnGuncelle
        // 
        btnGuncelle.FlatAppearance.BorderSize = 0;
        btnGuncelle.BackColor = System.Drawing.Color.FromArgb(230, 237, 252);
        btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnGuncelle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        btnGuncelle.ForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        btnGuncelle.Text = "Güncelle";
        btnGuncelle.UseVisualStyleBackColor = false;
        btnGuncelle.Location = new System.Drawing.Point(108, 212);
        btnGuncelle.Name = "btnGuncelle";
        btnGuncelle.Size = new System.Drawing.Size(84, 34);
        btnGuncelle.TabIndex = 4;
        btnGuncelle.Click += BtnGuncelle_Click;
        // 
        // btnTemizle
        // 
        btnTemizle.FlatAppearance.BorderSize = 0;
        btnTemizle.BackColor = System.Drawing.Color.FromArgb(230, 237, 252);
        btnTemizle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnTemizle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        btnTemizle.ForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        btnTemizle.Text = "Temizle";
        btnTemizle.UseVisualStyleBackColor = false;
        btnTemizle.Location = new System.Drawing.Point(200, 212);
        btnTemizle.Name = "btnTemizle";
        btnTemizle.Size = new System.Drawing.Size(84, 34);
        btnTemizle.TabIndex = 5;
        btnTemizle.Click += BtnTemizle_Click;
        // 
        // btnPasif
        // 
        btnPasif.FlatAppearance.BorderSize = 0;
        btnPasif.BackColor = System.Drawing.Color.FromArgb(230, 237, 252);
        btnPasif.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnPasif.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        btnPasif.ForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        btnPasif.Text = "Pasife al";
        btnPasif.UseVisualStyleBackColor = false;
        btnPasif.Location = new System.Drawing.Point(16, 252);
        btnPasif.Name = "btnPasif";
        btnPasif.Size = new System.Drawing.Size(130, 34);
        btnPasif.TabIndex = 6;
        btnPasif.Click += BtnPasif_Click;
        // 
        // btnAktif
        // 
        btnAktif.FlatAppearance.BorderSize = 0;
        btnAktif.BackColor = System.Drawing.Color.FromArgb(230, 237, 252);
        btnAktif.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnAktif.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        btnAktif.ForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        btnAktif.Text = "Aktif et";
        btnAktif.UseVisualStyleBackColor = false;
        btnAktif.Location = new System.Drawing.Point(154, 252);
        btnAktif.Name = "btnAktif";
        btnAktif.Size = new System.Drawing.Size(130, 34);
        btnAktif.TabIndex = 7;
        btnAktif.Click += BtnAktif_Click;
        // 
        // pnlKomite
        // 
        pnlKomite.Controls.Add(lblKomiteBaslik);
        pnlKomite.Controls.Add(txtYeniKomite);
        pnlKomite.Controls.Add(btnKomiteEkle);
        pnlKomite.BackColor = System.Drawing.Color.White;
        pnlKomite.Location = new System.Drawing.Point(20, 332);
        pnlKomite.Name = "pnlKomite";
        pnlKomite.Size = new System.Drawing.Size(300, 102);
        // 
        // lblKomiteBaslik
        // 
        lblKomiteBaslik.AutoSize = true;
        lblKomiteBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblKomiteBaslik.ForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        lblKomiteBaslik.Text = "Yeni komite";
        lblKomiteBaslik.Location = new System.Drawing.Point(16, 12);
        lblKomiteBaslik.Name = "lblKomiteBaslik";
        // 
        // txtYeniKomite
        // 
        txtYeniKomite.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        txtYeniKomite.MaxLength = 100;
        txtYeniKomite.Location = new System.Drawing.Point(16, 52);
        txtYeniKomite.Name = "txtYeniKomite";
        txtYeniKomite.Size = new System.Drawing.Size(176, 25);
        txtYeniKomite.TabIndex = 8;
        // 
        // btnKomiteEkle
        // 
        btnKomiteEkle.FlatAppearance.BorderSize = 0;
        btnKomiteEkle.BackColor = System.Drawing.Color.FromArgb(1, 80, 225);
        btnKomiteEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnKomiteEkle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        btnKomiteEkle.ForeColor = System.Drawing.Color.White;
        btnKomiteEkle.Text = "Ekle";
        btnKomiteEkle.UseVisualStyleBackColor = false;
        btnKomiteEkle.Location = new System.Drawing.Point(200, 48);
        btnKomiteEkle.Name = "btnKomiteEkle";
        btnKomiteEkle.Size = new System.Drawing.Size(84, 34);
        btnKomiteEkle.TabIndex = 9;
        btnKomiteEkle.Click += BtnKomiteEkle_Click;
        // 
        // pnlListe
        // 
        pnlListe.Controls.Add(lblAra);
        pnlListe.Controls.Add(txtAra);
        pnlListe.Controls.Add(cmbKomiteFiltre);
        pnlListe.Controls.Add(chkPasifler);
        pnlListe.Controls.Add(dgvUyeler);
        pnlListe.Controls.Add(lblMesaj);
        pnlListe.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        pnlListe.BackColor = System.Drawing.Color.White;
        pnlListe.Location = new System.Drawing.Point(332, 20);
        pnlListe.Name = "pnlListe";
        pnlListe.Size = new System.Drawing.Size(618, 510);
        // 
        // lblAra
        // 
        lblAra.AutoSize = true;
        lblAra.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblAra.ForeColor = System.Drawing.Color.FromArgb(91, 103, 122);
        lblAra.Text = "Ara";
        lblAra.Location = new System.Drawing.Point(16, 20);
        lblAra.Name = "lblAra";
        // 
        // txtAra
        // 
        txtAra.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        txtAra.MaxLength = 100;
        txtAra.Location = new System.Drawing.Point(46, 16);
        txtAra.Name = "txtAra";
        txtAra.Size = new System.Drawing.Size(170, 25);
        txtAra.TabIndex = 10;
        txtAra.TextChanged += FiltreDegisti;
        // 
        // cmbKomiteFiltre
        // 
        cmbKomiteFiltre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbKomiteFiltre.FormattingEnabled = true;
        cmbKomiteFiltre.Location = new System.Drawing.Point(228, 16);
        cmbKomiteFiltre.Name = "cmbKomiteFiltre";
        cmbKomiteFiltre.Size = new System.Drawing.Size(170, 25);
        cmbKomiteFiltre.TabIndex = 11;
        cmbKomiteFiltre.SelectedIndexChanged += FiltreDegisti;
        // 
        // chkPasifler
        // 
        chkPasifler.AutoSize = true;
        chkPasifler.Text = "Pasifleri de göster";
        chkPasifler.Location = new System.Drawing.Point(414, 18);
        chkPasifler.Name = "chkPasifler";
        chkPasifler.TabIndex = 12;
        chkPasifler.CheckedChanged += FiltreDegisti;
        // 
        // dgvUyeler
        // 
        dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(230, 237, 252);
        dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(230, 237, 252);
        dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
        dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = System.Drawing.Color.White;
        dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(217, 231, 255);
        dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
        dgvUyeler.AllowUserToAddRows = false;
        dgvUyeler.AllowUserToDeleteRows = false;
        dgvUyeler.AllowUserToResizeRows = false;
        dgvUyeler.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        dgvUyeler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        dgvUyeler.BackgroundColor = System.Drawing.Color.White;
        dgvUyeler.BorderStyle = System.Windows.Forms.BorderStyle.None;
        dgvUyeler.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
        dgvUyeler.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
        dgvUyeler.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        dgvUyeler.ColumnHeadersHeight = 34;
        dgvUyeler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvUyeler.DefaultCellStyle = dataGridViewCellStyle2;
        dgvUyeler.EnableHeadersVisualStyles = false;
        dgvUyeler.GridColor = System.Drawing.Color.FromArgb(224, 230, 242);
        dgvUyeler.MultiSelect = false;
        dgvUyeler.ReadOnly = true;
        dgvUyeler.RowHeadersVisible = false;
        dgvUyeler.RowTemplate.Height = 30;
        dgvUyeler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        dgvUyeler.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colUyelerAd, colUyelerNo, colUyelerKomite, colUyelerDurum });
        dgvUyeler.Location = new System.Drawing.Point(16, 56);
        dgvUyeler.Name = "dgvUyeler";
        dgvUyeler.Size = new System.Drawing.Size(586, 412);
        dgvUyeler.TabIndex = 13;
        dgvUyeler.SelectionChanged += SecimDegisti;
        // 
        // colUyelerAd
        // 
        colUyelerAd.DataPropertyName = "AdSoyad";
        colUyelerAd.FillWeight = 150F;
        colUyelerAd.HeaderText = "Ad soyad";
        colUyelerAd.Name = "colUyelerAd";
        colUyelerAd.ReadOnly = true;
        // 
        // colUyelerNo
        // 
        colUyelerNo.DataPropertyName = "OgrenciNo";
        colUyelerNo.FillWeight = 100F;
        colUyelerNo.HeaderText = "Öğrenci no";
        colUyelerNo.Name = "colUyelerNo";
        colUyelerNo.ReadOnly = true;
        // 
        // colUyelerKomite
        // 
        colUyelerKomite.DataPropertyName = "KomiteAdi";
        colUyelerKomite.FillWeight = 110F;
        colUyelerKomite.HeaderText = "Komite";
        colUyelerKomite.Name = "colUyelerKomite";
        colUyelerKomite.ReadOnly = true;
        // 
        // colUyelerDurum
        // 
        colUyelerDurum.DataPropertyName = "DurumMetni";
        colUyelerDurum.FillWeight = 60F;
        colUyelerDurum.HeaderText = "Durum";
        colUyelerDurum.Name = "colUyelerDurum";
        colUyelerDurum.ReadOnly = true;
        // 
        // lblMesaj
        // 
        lblMesaj.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        lblMesaj.AutoSize = false;
        lblMesaj.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        lblMesaj.ForeColor = System.Drawing.Color.FromArgb(1, 80, 225);
        lblMesaj.Text = "";
        lblMesaj.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        lblMesaj.Location = new System.Drawing.Point(16, 476);
        lblMesaj.Name = "lblMesaj";
        lblMesaj.Size = new System.Drawing.Size(586, 26);
        // 
        // UyeFormu
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        BackColor = System.Drawing.Color.FromArgb(246, 247, 251);
        ClientSize = new System.Drawing.Size(970, 550);
        Controls.Add(pnlUye);
        Controls.Add(pnlKomite);
        Controls.Add(pnlListe);
        Font = new System.Drawing.Font("Segoe UI", 10F);
        ForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        AutoScroll = true;
        AutoScrollMinSize = new System.Drawing.Size(760, 540);
        Name = "UyeFormu";
        Text = "Üyeler ve komiteler";
        pnlUye.ResumeLayout(false);
        pnlUye.PerformLayout();
        pnlKomite.ResumeLayout(false);
        pnlKomite.PerformLayout();
        pnlListe.ResumeLayout(false);
        pnlListe.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvUyeler).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel pnlUye;
    private System.Windows.Forms.Label lblUyeBaslik;
    private System.Windows.Forms.Label lblAdSoyad;
    private System.Windows.Forms.TextBox txtAdSoyad;
    private System.Windows.Forms.Label lblOgrenciNo;
    private System.Windows.Forms.TextBox txtOgrenciNo;
    private System.Windows.Forms.Label lblKomite;
    private System.Windows.Forms.ComboBox cmbKomite;
    private System.Windows.Forms.Button btnEkle;
    private System.Windows.Forms.Button btnGuncelle;
    private System.Windows.Forms.Button btnTemizle;
    private System.Windows.Forms.Button btnPasif;
    private System.Windows.Forms.Button btnAktif;
    private System.Windows.Forms.Panel pnlKomite;
    private System.Windows.Forms.Label lblKomiteBaslik;
    private System.Windows.Forms.TextBox txtYeniKomite;
    private System.Windows.Forms.Button btnKomiteEkle;
    private System.Windows.Forms.Panel pnlListe;
    private System.Windows.Forms.Label lblAra;
    private System.Windows.Forms.TextBox txtAra;
    private System.Windows.Forms.ComboBox cmbKomiteFiltre;
    private System.Windows.Forms.CheckBox chkPasifler;
    private System.Windows.Forms.DataGridViewTextBoxColumn colUyelerAd;
    private System.Windows.Forms.DataGridViewTextBoxColumn colUyelerNo;
    private System.Windows.Forms.DataGridViewTextBoxColumn colUyelerKomite;
    private System.Windows.Forms.DataGridViewTextBoxColumn colUyelerDurum;
    private System.Windows.Forms.DataGridView dgvUyeler;
    private System.Windows.Forms.Label lblMesaj;
}
