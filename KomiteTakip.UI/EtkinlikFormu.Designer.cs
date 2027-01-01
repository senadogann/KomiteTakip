namespace KomiteTakip.UI;

partial class EtkinlikFormu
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
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
        pnlEtkinlik = new System.Windows.Forms.Panel();
        lblEtkinlikBaslik = new System.Windows.Forms.Label();
        lblAd = new System.Windows.Forms.Label();
        txtAd = new System.Windows.Forms.TextBox();
        lblTur = new System.Windows.Forms.Label();
        cmbTur = new System.Windows.Forms.ComboBox();
        lblTarih = new System.Windows.Forms.Label();
        dtpTarih = new System.Windows.Forms.DateTimePicker();
        lblKomite = new System.Windows.Forms.Label();
        cmbKomite = new System.Windows.Forms.ComboBox();
        btnEkle = new System.Windows.Forms.Button();
        btnGuncelle = new System.Windows.Forms.Button();
        btnTemizle = new System.Windows.Forms.Button();
        btnTamamla = new System.Windows.Forms.Button();
        pnlPuan = new System.Windows.Forms.Panel();
        lblPuanBaslik = new System.Windows.Forms.Label();
        lblUye = new System.Windows.Forms.Label();
        cmbUye = new System.Windows.Forms.ComboBox();
        lblPuan = new System.Windows.Forms.Label();
        nudPuan = new System.Windows.Forms.NumericUpDown();
        chkTekrar = new System.Windows.Forms.CheckBox();
        btnPuanVer = new System.Windows.Forms.Button();
        pnlListe = new System.Windows.Forms.Panel();
        lblAra = new System.Windows.Forms.Label();
        txtAra = new System.Windows.Forms.TextBox();
        cmbDurumFiltre = new System.Windows.Forms.ComboBox();
        cmbTurFiltre = new System.Windows.Forms.ComboBox();
        colEtkinliklerAd = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colEtkinliklerTur = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colEtkinliklerTarih = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colEtkinliklerKomite = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colEtkinliklerDurum = new System.Windows.Forms.DataGridViewTextBoxColumn();
        dgvEtkinlikler = new System.Windows.Forms.DataGridView();
        lblRapor = new System.Windows.Forms.Label();
        colPuanlarUye = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colPuanlarPuan = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colPuanlarTekrar = new System.Windows.Forms.DataGridViewTextBoxColumn();
        dgvPuanlar = new System.Windows.Forms.DataGridView();
        lblMesaj = new System.Windows.Forms.Label();
        pnlEtkinlik.SuspendLayout();
        pnlPuan.SuspendLayout();
        pnlListe.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudPuan).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvEtkinlikler).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvPuanlar).BeginInit();
        SuspendLayout();
        // 
        // pnlEtkinlik
        // 
        pnlEtkinlik.Controls.Add(lblEtkinlikBaslik);
        pnlEtkinlik.Controls.Add(lblAd);
        pnlEtkinlik.Controls.Add(txtAd);
        pnlEtkinlik.Controls.Add(lblTur);
        pnlEtkinlik.Controls.Add(cmbTur);
        pnlEtkinlik.Controls.Add(lblTarih);
        pnlEtkinlik.Controls.Add(dtpTarih);
        pnlEtkinlik.Controls.Add(lblKomite);
        pnlEtkinlik.Controls.Add(cmbKomite);
        pnlEtkinlik.Controls.Add(btnEkle);
        pnlEtkinlik.Controls.Add(btnGuncelle);
        pnlEtkinlik.Controls.Add(btnTemizle);
        pnlEtkinlik.Controls.Add(btnTamamla);
        pnlEtkinlik.BackColor = System.Drawing.Color.White;
        pnlEtkinlik.Location = new System.Drawing.Point(20, 20);
        pnlEtkinlik.Name = "pnlEtkinlik";
        pnlEtkinlik.Size = new System.Drawing.Size(300, 300);
        // 
        // lblEtkinlikBaslik
        // 
        lblEtkinlikBaslik.AutoSize = true;
        lblEtkinlikBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblEtkinlikBaslik.ForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        lblEtkinlikBaslik.Text = "Etkinlik bilgileri";
        lblEtkinlikBaslik.Location = new System.Drawing.Point(16, 12);
        lblEtkinlikBaslik.Name = "lblEtkinlikBaslik";
        // 
        // lblAd
        // 
        lblAd.AutoSize = true;
        lblAd.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblAd.ForeColor = System.Drawing.Color.FromArgb(91, 103, 122);
        lblAd.Text = "Etkinlik adı";
        lblAd.Location = new System.Drawing.Point(16, 42);
        lblAd.Name = "lblAd";
        // 
        // txtAd
        // 
        txtAd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        txtAd.MaxLength = 100;
        txtAd.Location = new System.Drawing.Point(16, 62);
        txtAd.Name = "txtAd";
        txtAd.Size = new System.Drawing.Size(268, 25);
        txtAd.TabIndex = 0;
        // 
        // lblTur
        // 
        lblTur.AutoSize = true;
        lblTur.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblTur.ForeColor = System.Drawing.Color.FromArgb(91, 103, 122);
        lblTur.Text = "Tür";
        lblTur.Location = new System.Drawing.Point(16, 96);
        lblTur.Name = "lblTur";
        // 
        // cmbTur
        // 
        cmbTur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbTur.FormattingEnabled = true;
        cmbTur.Location = new System.Drawing.Point(16, 116);
        cmbTur.Name = "cmbTur";
        cmbTur.Size = new System.Drawing.Size(130, 25);
        cmbTur.TabIndex = 1;
        // 
        // lblTarih
        // 
        lblTarih.AutoSize = true;
        lblTarih.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblTarih.ForeColor = System.Drawing.Color.FromArgb(91, 103, 122);
        lblTarih.Text = "Tarih";
        lblTarih.Location = new System.Drawing.Point(154, 96);
        lblTarih.Name = "lblTarih";
        // 
        // dtpTarih
        // 
        dtpTarih.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        dtpTarih.Location = new System.Drawing.Point(154, 116);
        dtpTarih.Name = "dtpTarih";
        dtpTarih.Size = new System.Drawing.Size(130, 25);
        dtpTarih.TabIndex = 2;
        // 
        // lblKomite
        // 
        lblKomite.AutoSize = true;
        lblKomite.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblKomite.ForeColor = System.Drawing.Color.FromArgb(91, 103, 122);
        lblKomite.Text = "Sorumlu komite";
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
        cmbKomite.TabIndex = 3;
        // 
        // btnEkle
        // 
        btnEkle.FlatAppearance.BorderSize = 0;
        btnEkle.BackColor = System.Drawing.Color.FromArgb(1, 80, 225);
        btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnEkle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        btnEkle.ForeColor = System.Drawing.Color.White;
        btnEkle.Text = "Planla";
        btnEkle.UseVisualStyleBackColor = false;
        btnEkle.Location = new System.Drawing.Point(16, 212);
        btnEkle.Name = "btnEkle";
        btnEkle.Size = new System.Drawing.Size(84, 34);
        btnEkle.TabIndex = 4;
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
        btnGuncelle.TabIndex = 5;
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
        btnTemizle.TabIndex = 6;
        btnTemizle.Click += BtnTemizle_Click;
        // 
        // btnTamamla
        // 
        btnTamamla.FlatAppearance.BorderSize = 0;
        btnTamamla.BackColor = System.Drawing.Color.FromArgb(230, 237, 252);
        btnTamamla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnTamamla.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        btnTamamla.ForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        btnTamamla.Text = "Etkinliği tamamla";
        btnTamamla.UseVisualStyleBackColor = false;
        btnTamamla.Location = new System.Drawing.Point(16, 252);
        btnTamamla.Name = "btnTamamla";
        btnTamamla.Size = new System.Drawing.Size(268, 34);
        btnTamamla.TabIndex = 7;
        btnTamamla.Click += BtnTamamla_Click;
        // 
        // pnlPuan
        // 
        pnlPuan.Controls.Add(lblPuanBaslik);
        pnlPuan.Controls.Add(lblUye);
        pnlPuan.Controls.Add(cmbUye);
        pnlPuan.Controls.Add(lblPuan);
        pnlPuan.Controls.Add(nudPuan);
        pnlPuan.Controls.Add(chkTekrar);
        pnlPuan.Controls.Add(btnPuanVer);
        pnlPuan.BackColor = System.Drawing.Color.White;
        pnlPuan.Location = new System.Drawing.Point(20, 332);
        pnlPuan.Name = "pnlPuan";
        pnlPuan.Size = new System.Drawing.Size(300, 198);
        // 
        // lblPuanBaslik
        // 
        lblPuanBaslik.AutoSize = true;
        lblPuanBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblPuanBaslik.ForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        lblPuanBaslik.Text = "Seçili etkinliğe puan ver";
        lblPuanBaslik.Location = new System.Drawing.Point(16, 12);
        lblPuanBaslik.Name = "lblPuanBaslik";
        // 
        // lblUye
        // 
        lblUye.AutoSize = true;
        lblUye.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblUye.ForeColor = System.Drawing.Color.FromArgb(91, 103, 122);
        lblUye.Text = "Puanı veren üye";
        lblUye.Location = new System.Drawing.Point(16, 40);
        lblUye.Name = "lblUye";
        // 
        // cmbUye
        // 
        cmbUye.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbUye.FormattingEnabled = true;
        cmbUye.Location = new System.Drawing.Point(16, 60);
        cmbUye.Name = "cmbUye";
        cmbUye.Size = new System.Drawing.Size(268, 25);
        cmbUye.TabIndex = 8;
        // 
        // lblPuan
        // 
        lblPuan.AutoSize = true;
        lblPuan.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblPuan.ForeColor = System.Drawing.Color.FromArgb(91, 103, 122);
        lblPuan.Text = "Puan (1-5)";
        lblPuan.Location = new System.Drawing.Point(16, 94);
        lblPuan.Name = "lblPuan";
        // 
        // nudPuan
        // 
        nudPuan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        nudPuan.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
        nudPuan.Value = new decimal(new int[] { 5, 0, 0, 0 });
        nudPuan.Location = new System.Drawing.Point(16, 114);
        nudPuan.Name = "nudPuan";
        nudPuan.Size = new System.Drawing.Size(80, 25);
        nudPuan.TabIndex = 9;
        // 
        // chkTekrar
        // 
        chkTekrar.AutoSize = true;
        chkTekrar.Checked = true;
        chkTekrar.CheckState = System.Windows.Forms.CheckState.Checked;
        chkTekrar.Text = "Tekrar edilsin";
        chkTekrar.Location = new System.Drawing.Point(110, 116);
        chkTekrar.Name = "chkTekrar";
        chkTekrar.TabIndex = 10;
        // 
        // btnPuanVer
        // 
        btnPuanVer.FlatAppearance.BorderSize = 0;
        btnPuanVer.BackColor = System.Drawing.Color.FromArgb(1, 80, 225);
        btnPuanVer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnPuanVer.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        btnPuanVer.ForeColor = System.Drawing.Color.White;
        btnPuanVer.Text = "Puanı kaydet";
        btnPuanVer.UseVisualStyleBackColor = false;
        btnPuanVer.Location = new System.Drawing.Point(16, 152);
        btnPuanVer.Name = "btnPuanVer";
        btnPuanVer.Size = new System.Drawing.Size(268, 34);
        btnPuanVer.TabIndex = 11;
        btnPuanVer.Click += BtnPuanVer_Click;
        // 
        // pnlListe
        // 
        pnlListe.Controls.Add(lblAra);
        pnlListe.Controls.Add(txtAra);
        pnlListe.Controls.Add(cmbDurumFiltre);
        pnlListe.Controls.Add(cmbTurFiltre);
        pnlListe.Controls.Add(dgvEtkinlikler);
        pnlListe.Controls.Add(lblRapor);
        pnlListe.Controls.Add(dgvPuanlar);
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
        txtAra.TabIndex = 12;
        txtAra.TextChanged += FiltreDegisti;
        // 
        // cmbDurumFiltre
        // 
        cmbDurumFiltre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbDurumFiltre.FormattingEnabled = true;
        cmbDurumFiltre.Location = new System.Drawing.Point(228, 16);
        cmbDurumFiltre.Name = "cmbDurumFiltre";
        cmbDurumFiltre.Size = new System.Drawing.Size(150, 25);
        cmbDurumFiltre.TabIndex = 13;
        cmbDurumFiltre.SelectedIndexChanged += FiltreDegisti;
        // 
        // cmbTurFiltre
        // 
        cmbTurFiltre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbTurFiltre.FormattingEnabled = true;
        cmbTurFiltre.Location = new System.Drawing.Point(390, 16);
        cmbTurFiltre.Name = "cmbTurFiltre";
        cmbTurFiltre.Size = new System.Drawing.Size(130, 25);
        cmbTurFiltre.TabIndex = 14;
        cmbTurFiltre.SelectedIndexChanged += FiltreDegisti;
        // 
        // dgvEtkinlikler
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
        dgvEtkinlikler.AllowUserToAddRows = false;
        dgvEtkinlikler.AllowUserToDeleteRows = false;
        dgvEtkinlikler.AllowUserToResizeRows = false;
        dgvEtkinlikler.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        dgvEtkinlikler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        dgvEtkinlikler.BackgroundColor = System.Drawing.Color.White;
        dgvEtkinlikler.BorderStyle = System.Windows.Forms.BorderStyle.None;
        dgvEtkinlikler.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
        dgvEtkinlikler.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
        dgvEtkinlikler.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        dgvEtkinlikler.ColumnHeadersHeight = 34;
        dgvEtkinlikler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvEtkinlikler.DefaultCellStyle = dataGridViewCellStyle2;
        dgvEtkinlikler.EnableHeadersVisualStyles = false;
        dgvEtkinlikler.GridColor = System.Drawing.Color.FromArgb(224, 230, 242);
        dgvEtkinlikler.MultiSelect = false;
        dgvEtkinlikler.ReadOnly = true;
        dgvEtkinlikler.RowHeadersVisible = false;
        dgvEtkinlikler.RowTemplate.Height = 30;
        dgvEtkinlikler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        dgvEtkinlikler.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colEtkinliklerAd, colEtkinliklerTur, colEtkinliklerTarih, colEtkinliklerKomite, colEtkinliklerDurum });
        dgvEtkinlikler.Location = new System.Drawing.Point(16, 56);
        dgvEtkinlikler.Name = "dgvEtkinlikler";
        dgvEtkinlikler.Size = new System.Drawing.Size(586, 226);
        dgvEtkinlikler.TabIndex = 15;
        dgvEtkinlikler.SelectionChanged += SecimDegisti;
        // 
        // colEtkinliklerAd
        // 
        colEtkinliklerAd.DataPropertyName = "Ad";
        colEtkinliklerAd.FillWeight = 160F;
        colEtkinliklerAd.HeaderText = "Etkinlik";
        colEtkinliklerAd.Name = "colEtkinliklerAd";
        colEtkinliklerAd.ReadOnly = true;
        // 
        // colEtkinliklerTur
        // 
        colEtkinliklerTur.DataPropertyName = "TurAdi";
        colEtkinliklerTur.FillWeight = 65F;
        colEtkinliklerTur.HeaderText = "Tür";
        colEtkinliklerTur.Name = "colEtkinliklerTur";
        colEtkinliklerTur.ReadOnly = true;
        // 
        // colEtkinliklerTarih
        // 
        colEtkinliklerTarih.DataPropertyName = "Tarih";
        dataGridViewCellStyle3.Format = "d";
        colEtkinliklerTarih.DefaultCellStyle = dataGridViewCellStyle3;
        colEtkinliklerTarih.FillWeight = 80F;
        colEtkinliklerTarih.HeaderText = "Tarih";
        colEtkinliklerTarih.Name = "colEtkinliklerTarih";
        colEtkinliklerTarih.ReadOnly = true;
        // 
        // colEtkinliklerKomite
        // 
        colEtkinliklerKomite.DataPropertyName = "KomiteAdi";
        colEtkinliklerKomite.FillWeight = 100F;
        colEtkinliklerKomite.HeaderText = "Komite";
        colEtkinliklerKomite.Name = "colEtkinliklerKomite";
        colEtkinliklerKomite.ReadOnly = true;
        // 
        // colEtkinliklerDurum
        // 
        colEtkinliklerDurum.DataPropertyName = "DurumMetni";
        colEtkinliklerDurum.FillWeight = 90F;
        colEtkinliklerDurum.HeaderText = "Durum";
        colEtkinliklerDurum.Name = "colEtkinliklerDurum";
        colEtkinliklerDurum.ReadOnly = true;
        // 
        // lblRapor
        // 
        lblRapor.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        lblRapor.AutoSize = false;
        lblRapor.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
        lblRapor.ForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        lblRapor.Text = "";
        lblRapor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        lblRapor.Location = new System.Drawing.Point(16, 292);
        lblRapor.Name = "lblRapor";
        lblRapor.Size = new System.Drawing.Size(586, 44);
        // 
        // dgvPuanlar
        // 
        dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(230, 237, 252);
        dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(230, 237, 252);
        dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
        dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle5.BackColor = System.Drawing.Color.White;
        dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(217, 231, 255);
        dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
        dgvPuanlar.AllowUserToAddRows = false;
        dgvPuanlar.AllowUserToDeleteRows = false;
        dgvPuanlar.AllowUserToResizeRows = false;
        dgvPuanlar.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        dgvPuanlar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        dgvPuanlar.BackgroundColor = System.Drawing.Color.White;
        dgvPuanlar.BorderStyle = System.Windows.Forms.BorderStyle.None;
        dgvPuanlar.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
        dgvPuanlar.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
        dgvPuanlar.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
        dgvPuanlar.ColumnHeadersHeight = 34;
        dgvPuanlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvPuanlar.DefaultCellStyle = dataGridViewCellStyle5;
        dgvPuanlar.EnableHeadersVisualStyles = false;
        dgvPuanlar.GridColor = System.Drawing.Color.FromArgb(224, 230, 242);
        dgvPuanlar.MultiSelect = false;
        dgvPuanlar.ReadOnly = true;
        dgvPuanlar.RowHeadersVisible = false;
        dgvPuanlar.RowTemplate.Height = 30;
        dgvPuanlar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        dgvPuanlar.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colPuanlarUye, colPuanlarPuan, colPuanlarTekrar });
        dgvPuanlar.Location = new System.Drawing.Point(16, 342);
        dgvPuanlar.Name = "dgvPuanlar";
        dgvPuanlar.Size = new System.Drawing.Size(586, 126);
        dgvPuanlar.TabIndex = 16;
        // 
        // colPuanlarUye
        // 
        colPuanlarUye.FillWeight = 160F;
        colPuanlarUye.HeaderText = "Üye";
        colPuanlarUye.Name = "colPuanlarUye";
        colPuanlarUye.ReadOnly = true;
        // 
        // colPuanlarPuan
        // 
        colPuanlarPuan.FillWeight = 60F;
        colPuanlarPuan.HeaderText = "Puan";
        colPuanlarPuan.Name = "colPuanlarPuan";
        colPuanlarPuan.ReadOnly = true;
        // 
        // colPuanlarTekrar
        // 
        colPuanlarTekrar.FillWeight = 100F;
        colPuanlarTekrar.HeaderText = "Tekrar edilsin mi?";
        colPuanlarTekrar.Name = "colPuanlarTekrar";
        colPuanlarTekrar.ReadOnly = true;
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
        // EtkinlikFormu
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        BackColor = System.Drawing.Color.FromArgb(246, 247, 251);
        ClientSize = new System.Drawing.Size(970, 550);
        Controls.Add(pnlEtkinlik);
        Controls.Add(pnlPuan);
        Controls.Add(pnlListe);
        Font = new System.Drawing.Font("Segoe UI", 10F);
        ForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        AutoScroll = true;
        AutoScrollMinSize = new System.Drawing.Size(760, 540);
        Name = "EtkinlikFormu";
        Text = "Etkinlikler ve puanlar";
        pnlEtkinlik.ResumeLayout(false);
        pnlEtkinlik.PerformLayout();
        pnlPuan.ResumeLayout(false);
        pnlPuan.PerformLayout();
        pnlListe.ResumeLayout(false);
        pnlListe.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudPuan).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvEtkinlikler).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvPuanlar).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel pnlEtkinlik;
    private System.Windows.Forms.Label lblEtkinlikBaslik;
    private System.Windows.Forms.Label lblAd;
    private System.Windows.Forms.TextBox txtAd;
    private System.Windows.Forms.Label lblTur;
    private System.Windows.Forms.ComboBox cmbTur;
    private System.Windows.Forms.Label lblTarih;
    private System.Windows.Forms.DateTimePicker dtpTarih;
    private System.Windows.Forms.Label lblKomite;
    private System.Windows.Forms.ComboBox cmbKomite;
    private System.Windows.Forms.Button btnEkle;
    private System.Windows.Forms.Button btnGuncelle;
    private System.Windows.Forms.Button btnTemizle;
    private System.Windows.Forms.Button btnTamamla;
    private System.Windows.Forms.Panel pnlPuan;
    private System.Windows.Forms.Label lblPuanBaslik;
    private System.Windows.Forms.Label lblUye;
    private System.Windows.Forms.ComboBox cmbUye;
    private System.Windows.Forms.Label lblPuan;
    private System.Windows.Forms.NumericUpDown nudPuan;
    private System.Windows.Forms.CheckBox chkTekrar;
    private System.Windows.Forms.Button btnPuanVer;
    private System.Windows.Forms.Panel pnlListe;
    private System.Windows.Forms.Label lblAra;
    private System.Windows.Forms.TextBox txtAra;
    private System.Windows.Forms.ComboBox cmbDurumFiltre;
    private System.Windows.Forms.ComboBox cmbTurFiltre;
    private System.Windows.Forms.DataGridViewTextBoxColumn colEtkinliklerAd;
    private System.Windows.Forms.DataGridViewTextBoxColumn colEtkinliklerTur;
    private System.Windows.Forms.DataGridViewTextBoxColumn colEtkinliklerTarih;
    private System.Windows.Forms.DataGridViewTextBoxColumn colEtkinliklerKomite;
    private System.Windows.Forms.DataGridViewTextBoxColumn colEtkinliklerDurum;
    private System.Windows.Forms.DataGridView dgvEtkinlikler;
    private System.Windows.Forms.Label lblRapor;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPuanlarUye;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPuanlarPuan;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPuanlarTekrar;
    private System.Windows.Forms.DataGridView dgvPuanlar;
    private System.Windows.Forms.Label lblMesaj;
}
