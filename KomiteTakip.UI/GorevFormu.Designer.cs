namespace KomiteTakip.UI;

partial class GorevFormu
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
        pnlGorev = new System.Windows.Forms.Panel();
        lblGorevBilgi = new System.Windows.Forms.Label();
        lblGorevBaslik = new System.Windows.Forms.Label();
        txtBaslik = new System.Windows.Forms.TextBox();
        lblUye = new System.Windows.Forms.Label();
        cmbUye = new System.Windows.Forms.ComboBox();
        lblEtkinlik = new System.Windows.Forms.Label();
        cmbEtkinlik = new System.Windows.Forms.ComboBox();
        lblSonTarih = new System.Windows.Forms.Label();
        dtpSonTarih = new System.Windows.Forms.DateTimePicker();
        btnAta = new System.Windows.Forms.Button();
        btnGuncelle = new System.Windows.Forms.Button();
        btnTemizle = new System.Windows.Forms.Button();
        btnBaslat = new System.Windows.Forms.Button();
        btnTamamla = new System.Windows.Forms.Button();
        btnSil = new System.Windows.Forms.Button();
        pnlYuk = new System.Windows.Forms.Panel();
        lblYukBaslik = new System.Windows.Forms.Label();
        colYukUye = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colYukAcik = new System.Windows.Forms.DataGridViewTextBoxColumn();
        dgvYuk = new System.Windows.Forms.DataGridView();
        pnlListe = new System.Windows.Forms.Panel();
        cmbKomiteFiltre = new System.Windows.Forms.ComboBox();
        cmbDurumFiltre = new System.Windows.Forms.ComboBox();
        chkGeciken = new System.Windows.Forms.CheckBox();
        colGorevlerBaslik = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colGorevlerUye = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colGorevlerKomite = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colGorevlerEtkinlik = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colGorevlerTarih = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colGorevlerDurum = new System.Windows.Forms.DataGridViewTextBoxColumn();
        dgvGorevler = new System.Windows.Forms.DataGridView();
        lblMesaj = new System.Windows.Forms.Label();
        pnlGorev.SuspendLayout();
        pnlYuk.SuspendLayout();
        pnlListe.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvYuk).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvGorevler).BeginInit();
        SuspendLayout();
        // 
        // pnlGorev
        // 
        pnlGorev.Controls.Add(lblGorevBilgi);
        pnlGorev.Controls.Add(lblGorevBaslik);
        pnlGorev.Controls.Add(txtBaslik);
        pnlGorev.Controls.Add(lblUye);
        pnlGorev.Controls.Add(cmbUye);
        pnlGorev.Controls.Add(lblEtkinlik);
        pnlGorev.Controls.Add(cmbEtkinlik);
        pnlGorev.Controls.Add(lblSonTarih);
        pnlGorev.Controls.Add(dtpSonTarih);
        pnlGorev.Controls.Add(btnAta);
        pnlGorev.Controls.Add(btnGuncelle);
        pnlGorev.Controls.Add(btnTemizle);
        pnlGorev.Controls.Add(btnBaslat);
        pnlGorev.Controls.Add(btnTamamla);
        pnlGorev.Controls.Add(btnSil);
        pnlGorev.BackColor = System.Drawing.Color.White;
        pnlGorev.Location = new System.Drawing.Point(20, 20);
        pnlGorev.Name = "pnlGorev";
        pnlGorev.Size = new System.Drawing.Size(300, 354);
        // 
        // lblGorevBilgi
        // 
        lblGorevBilgi.AutoSize = true;
        lblGorevBilgi.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblGorevBilgi.ForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        lblGorevBilgi.Text = "Görev bilgileri";
        lblGorevBilgi.Location = new System.Drawing.Point(16, 12);
        lblGorevBilgi.Name = "lblGorevBilgi";
        // 
        // lblGorevBaslik
        // 
        lblGorevBaslik.AutoSize = true;
        lblGorevBaslik.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblGorevBaslik.ForeColor = System.Drawing.Color.FromArgb(91, 103, 122);
        lblGorevBaslik.Text = "Başlık";
        lblGorevBaslik.Location = new System.Drawing.Point(16, 42);
        lblGorevBaslik.Name = "lblGorevBaslik";
        // 
        // txtBaslik
        // 
        txtBaslik.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        txtBaslik.MaxLength = 100;
        txtBaslik.Location = new System.Drawing.Point(16, 62);
        txtBaslik.Name = "txtBaslik";
        txtBaslik.Size = new System.Drawing.Size(268, 25);
        txtBaslik.TabIndex = 0;
        // 
        // lblUye
        // 
        lblUye.AutoSize = true;
        lblUye.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblUye.ForeColor = System.Drawing.Color.FromArgb(91, 103, 122);
        lblUye.Text = "Görevli üye";
        lblUye.Location = new System.Drawing.Point(16, 96);
        lblUye.Name = "lblUye";
        // 
        // cmbUye
        // 
        cmbUye.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbUye.FormattingEnabled = true;
        cmbUye.Location = new System.Drawing.Point(16, 116);
        cmbUye.Name = "cmbUye";
        cmbUye.Size = new System.Drawing.Size(268, 25);
        cmbUye.TabIndex = 1;
        // 
        // lblEtkinlik
        // 
        lblEtkinlik.AutoSize = true;
        lblEtkinlik.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblEtkinlik.ForeColor = System.Drawing.Color.FromArgb(91, 103, 122);
        lblEtkinlik.Text = "Etkinlik";
        lblEtkinlik.Location = new System.Drawing.Point(16, 150);
        lblEtkinlik.Name = "lblEtkinlik";
        // 
        // cmbEtkinlik
        // 
        cmbEtkinlik.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbEtkinlik.FormattingEnabled = true;
        cmbEtkinlik.Location = new System.Drawing.Point(16, 170);
        cmbEtkinlik.Name = "cmbEtkinlik";
        cmbEtkinlik.Size = new System.Drawing.Size(268, 25);
        cmbEtkinlik.TabIndex = 2;
        // 
        // lblSonTarih
        // 
        lblSonTarih.AutoSize = true;
        lblSonTarih.Font = new System.Drawing.Font("Segoe UI", 9F);
        lblSonTarih.ForeColor = System.Drawing.Color.FromArgb(91, 103, 122);
        lblSonTarih.Text = "Son tarih";
        lblSonTarih.Location = new System.Drawing.Point(16, 204);
        lblSonTarih.Name = "lblSonTarih";
        // 
        // dtpSonTarih
        // 
        dtpSonTarih.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        dtpSonTarih.Location = new System.Drawing.Point(16, 224);
        dtpSonTarih.Name = "dtpSonTarih";
        dtpSonTarih.Size = new System.Drawing.Size(268, 25);
        dtpSonTarih.TabIndex = 3;
        // 
        // btnAta
        // 
        btnAta.FlatAppearance.BorderSize = 0;
        btnAta.BackColor = System.Drawing.Color.FromArgb(1, 80, 225);
        btnAta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnAta.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        btnAta.ForeColor = System.Drawing.Color.White;
        btnAta.Text = "Görevi ata";
        btnAta.UseVisualStyleBackColor = false;
        btnAta.Location = new System.Drawing.Point(16, 266);
        btnAta.Name = "btnAta";
        btnAta.Size = new System.Drawing.Size(84, 34);
        btnAta.TabIndex = 4;
        btnAta.Click += BtnAta_Click;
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
        btnGuncelle.Location = new System.Drawing.Point(108, 266);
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
        btnTemizle.Location = new System.Drawing.Point(200, 266);
        btnTemizle.Name = "btnTemizle";
        btnTemizle.Size = new System.Drawing.Size(84, 34);
        btnTemizle.TabIndex = 6;
        btnTemizle.Click += BtnTemizle_Click;
        // 
        // btnBaslat
        // 
        btnBaslat.FlatAppearance.BorderSize = 0;
        btnBaslat.BackColor = System.Drawing.Color.FromArgb(230, 237, 252);
        btnBaslat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnBaslat.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        btnBaslat.ForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        btnBaslat.Text = "Başlat";
        btnBaslat.UseVisualStyleBackColor = false;
        btnBaslat.Location = new System.Drawing.Point(16, 306);
        btnBaslat.Name = "btnBaslat";
        btnBaslat.Size = new System.Drawing.Size(84, 34);
        btnBaslat.TabIndex = 7;
        btnBaslat.Click += BtnBaslat_Click;
        // 
        // btnTamamla
        // 
        btnTamamla.FlatAppearance.BorderSize = 0;
        btnTamamla.BackColor = System.Drawing.Color.FromArgb(230, 237, 252);
        btnTamamla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnTamamla.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        btnTamamla.ForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        btnTamamla.Text = "Tamamla";
        btnTamamla.UseVisualStyleBackColor = false;
        btnTamamla.Location = new System.Drawing.Point(108, 306);
        btnTamamla.Name = "btnTamamla";
        btnTamamla.Size = new System.Drawing.Size(84, 34);
        btnTamamla.TabIndex = 8;
        btnTamamla.Click += BtnTamamla_Click;
        // 
        // btnSil
        // 
        btnSil.FlatAppearance.BorderSize = 0;
        btnSil.BackColor = System.Drawing.Color.FromArgb(230, 237, 252);
        btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnSil.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        btnSil.ForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        btnSil.Text = "Sil";
        btnSil.UseVisualStyleBackColor = false;
        btnSil.Location = new System.Drawing.Point(200, 306);
        btnSil.Name = "btnSil";
        btnSil.Size = new System.Drawing.Size(84, 34);
        btnSil.TabIndex = 9;
        btnSil.Click += BtnSil_Click;
        // 
        // pnlYuk
        // 
        pnlYuk.Controls.Add(lblYukBaslik);
        pnlYuk.Controls.Add(dgvYuk);
        pnlYuk.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        pnlYuk.BackColor = System.Drawing.Color.White;
        pnlYuk.Location = new System.Drawing.Point(20, 386);
        pnlYuk.Name = "pnlYuk";
        pnlYuk.Size = new System.Drawing.Size(300, 144);
        // 
        // lblYukBaslik
        // 
        lblYukBaslik.AutoSize = true;
        lblYukBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblYukBaslik.ForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        lblYukBaslik.Text = "Üye başına açık görev";
        lblYukBaslik.Location = new System.Drawing.Point(16, 12);
        lblYukBaslik.Name = "lblYukBaslik";
        // 
        // dgvYuk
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
        dgvYuk.AllowUserToAddRows = false;
        dgvYuk.AllowUserToDeleteRows = false;
        dgvYuk.AllowUserToResizeRows = false;
        dgvYuk.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        dgvYuk.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        dgvYuk.BackgroundColor = System.Drawing.Color.White;
        dgvYuk.BorderStyle = System.Windows.Forms.BorderStyle.None;
        dgvYuk.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
        dgvYuk.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
        dgvYuk.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        dgvYuk.ColumnHeadersHeight = 34;
        dgvYuk.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvYuk.DefaultCellStyle = dataGridViewCellStyle2;
        dgvYuk.EnableHeadersVisualStyles = false;
        dgvYuk.GridColor = System.Drawing.Color.FromArgb(224, 230, 242);
        dgvYuk.MultiSelect = false;
        dgvYuk.ReadOnly = true;
        dgvYuk.RowHeadersVisible = false;
        dgvYuk.RowTemplate.Height = 30;
        dgvYuk.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        dgvYuk.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colYukUye, colYukAcik });
        dgvYuk.Location = new System.Drawing.Point(16, 42);
        dgvYuk.Name = "dgvYuk";
        dgvYuk.Size = new System.Drawing.Size(268, 90);
        dgvYuk.TabIndex = 10;
        // 
        // colYukUye
        // 
        colYukUye.FillWeight = 140F;
        colYukUye.HeaderText = "Üye";
        colYukUye.Name = "colYukUye";
        colYukUye.ReadOnly = true;
        // 
        // colYukAcik
        // 
        colYukAcik.FillWeight = 80F;
        colYukAcik.HeaderText = "Açık görev";
        colYukAcik.Name = "colYukAcik";
        colYukAcik.ReadOnly = true;
        // 
        // pnlListe
        // 
        pnlListe.Controls.Add(cmbKomiteFiltre);
        pnlListe.Controls.Add(cmbDurumFiltre);
        pnlListe.Controls.Add(chkGeciken);
        pnlListe.Controls.Add(dgvGorevler);
        pnlListe.Controls.Add(lblMesaj);
        pnlListe.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        pnlListe.BackColor = System.Drawing.Color.White;
        pnlListe.Location = new System.Drawing.Point(332, 20);
        pnlListe.Name = "pnlListe";
        pnlListe.Size = new System.Drawing.Size(618, 510);
        // 
        // cmbKomiteFiltre
        // 
        cmbKomiteFiltre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbKomiteFiltre.FormattingEnabled = true;
        cmbKomiteFiltre.Location = new System.Drawing.Point(16, 16);
        cmbKomiteFiltre.Name = "cmbKomiteFiltre";
        cmbKomiteFiltre.Size = new System.Drawing.Size(150, 25);
        cmbKomiteFiltre.TabIndex = 11;
        cmbKomiteFiltre.SelectedIndexChanged += FiltreDegisti;
        // 
        // cmbDurumFiltre
        // 
        cmbDurumFiltre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbDurumFiltre.FormattingEnabled = true;
        cmbDurumFiltre.Location = new System.Drawing.Point(176, 16);
        cmbDurumFiltre.Name = "cmbDurumFiltre";
        cmbDurumFiltre.Size = new System.Drawing.Size(130, 25);
        cmbDurumFiltre.TabIndex = 12;
        cmbDurumFiltre.SelectedIndexChanged += FiltreDegisti;
        // 
        // chkGeciken
        // 
        chkGeciken.AutoSize = true;
        chkGeciken.Text = "Sadece gecikenler";
        chkGeciken.Location = new System.Drawing.Point(318, 18);
        chkGeciken.Name = "chkGeciken";
        chkGeciken.TabIndex = 13;
        chkGeciken.CheckedChanged += FiltreDegisti;
        // 
        // dgvGorevler
        // 
        dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(230, 237, 252);
        dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
        dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(230, 237, 252);
        dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
        dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
        dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 9.5F);
        dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(217, 231, 255);
        dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
        dgvGorevler.AllowUserToAddRows = false;
        dgvGorevler.AllowUserToDeleteRows = false;
        dgvGorevler.AllowUserToResizeRows = false;
        dgvGorevler.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        dgvGorevler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        dgvGorevler.BackgroundColor = System.Drawing.Color.White;
        dgvGorevler.BorderStyle = System.Windows.Forms.BorderStyle.None;
        dgvGorevler.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
        dgvGorevler.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
        dgvGorevler.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
        dgvGorevler.ColumnHeadersHeight = 34;
        dgvGorevler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvGorevler.DefaultCellStyle = dataGridViewCellStyle4;
        dgvGorevler.EnableHeadersVisualStyles = false;
        dgvGorevler.GridColor = System.Drawing.Color.FromArgb(224, 230, 242);
        dgvGorevler.MultiSelect = false;
        dgvGorevler.ReadOnly = true;
        dgvGorevler.RowHeadersVisible = false;
        dgvGorevler.RowTemplate.Height = 30;
        dgvGorevler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        dgvGorevler.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colGorevlerBaslik, colGorevlerUye, colGorevlerKomite, colGorevlerEtkinlik, colGorevlerTarih, colGorevlerDurum });
        dgvGorevler.Location = new System.Drawing.Point(16, 56);
        dgvGorevler.Name = "dgvGorevler";
        dgvGorevler.Size = new System.Drawing.Size(586, 412);
        dgvGorevler.TabIndex = 14;
        dgvGorevler.SelectionChanged += SecimDegisti;
        // 
        // colGorevlerBaslik
        // 
        colGorevlerBaslik.DataPropertyName = "Baslik";
        colGorevlerBaslik.FillWeight = 160F;
        colGorevlerBaslik.HeaderText = "Görev";
        colGorevlerBaslik.Name = "colGorevlerBaslik";
        colGorevlerBaslik.ReadOnly = true;
        // 
        // colGorevlerUye
        // 
        colGorevlerUye.DataPropertyName = "UyeAdi";
        colGorevlerUye.FillWeight = 105F;
        colGorevlerUye.HeaderText = "Üye";
        colGorevlerUye.Name = "colGorevlerUye";
        colGorevlerUye.ReadOnly = true;
        // 
        // colGorevlerKomite
        // 
        colGorevlerKomite.DataPropertyName = "KomiteAdi";
        colGorevlerKomite.FillWeight = 95F;
        colGorevlerKomite.HeaderText = "Komite";
        colGorevlerKomite.Name = "colGorevlerKomite";
        colGorevlerKomite.ReadOnly = true;
        // 
        // colGorevlerEtkinlik
        // 
        colGorevlerEtkinlik.DataPropertyName = "EtkinlikAdi";
        colGorevlerEtkinlik.FillWeight = 125F;
        colGorevlerEtkinlik.HeaderText = "Etkinlik";
        colGorevlerEtkinlik.Name = "colGorevlerEtkinlik";
        colGorevlerEtkinlik.ReadOnly = true;
        // 
        // colGorevlerTarih
        // 
        colGorevlerTarih.DataPropertyName = "SonTarih";
        dataGridViewCellStyle5.Format = "d";
        colGorevlerTarih.DefaultCellStyle = dataGridViewCellStyle5;
        colGorevlerTarih.FillWeight = 80F;
        colGorevlerTarih.HeaderText = "Son tarih";
        colGorevlerTarih.Name = "colGorevlerTarih";
        colGorevlerTarih.ReadOnly = true;
        // 
        // colGorevlerDurum
        // 
        colGorevlerDurum.DataPropertyName = "DurumMetni";
        colGorevlerDurum.FillWeight = 95F;
        colGorevlerDurum.HeaderText = "Durum";
        colGorevlerDurum.Name = "colGorevlerDurum";
        colGorevlerDurum.ReadOnly = true;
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
        // GorevFormu
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        BackColor = System.Drawing.Color.FromArgb(246, 247, 251);
        ClientSize = new System.Drawing.Size(970, 550);
        Controls.Add(pnlGorev);
        Controls.Add(pnlYuk);
        Controls.Add(pnlListe);
        Font = new System.Drawing.Font("Segoe UI", 10F);
        ForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        AutoScroll = true;
        AutoScrollMinSize = new System.Drawing.Size(760, 540);
        Name = "GorevFormu";
        Text = "Görevler";
        pnlGorev.ResumeLayout(false);
        pnlGorev.PerformLayout();
        pnlYuk.ResumeLayout(false);
        pnlYuk.PerformLayout();
        pnlListe.ResumeLayout(false);
        pnlListe.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvYuk).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvGorevler).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel pnlGorev;
    private System.Windows.Forms.Label lblGorevBilgi;
    private System.Windows.Forms.Label lblGorevBaslik;
    private System.Windows.Forms.TextBox txtBaslik;
    private System.Windows.Forms.Label lblUye;
    private System.Windows.Forms.ComboBox cmbUye;
    private System.Windows.Forms.Label lblEtkinlik;
    private System.Windows.Forms.ComboBox cmbEtkinlik;
    private System.Windows.Forms.Label lblSonTarih;
    private System.Windows.Forms.DateTimePicker dtpSonTarih;
    private System.Windows.Forms.Button btnAta;
    private System.Windows.Forms.Button btnGuncelle;
    private System.Windows.Forms.Button btnTemizle;
    private System.Windows.Forms.Button btnBaslat;
    private System.Windows.Forms.Button btnTamamla;
    private System.Windows.Forms.Button btnSil;
    private System.Windows.Forms.Panel pnlYuk;
    private System.Windows.Forms.Label lblYukBaslik;
    private System.Windows.Forms.DataGridViewTextBoxColumn colYukUye;
    private System.Windows.Forms.DataGridViewTextBoxColumn colYukAcik;
    private System.Windows.Forms.DataGridView dgvYuk;
    private System.Windows.Forms.Panel pnlListe;
    private System.Windows.Forms.ComboBox cmbKomiteFiltre;
    private System.Windows.Forms.ComboBox cmbDurumFiltre;
    private System.Windows.Forms.CheckBox chkGeciken;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGorevlerBaslik;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGorevlerUye;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGorevlerKomite;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGorevlerEtkinlik;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGorevlerTarih;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGorevlerDurum;
    private System.Windows.Forms.DataGridView dgvGorevler;
    private System.Windows.Forms.Label lblMesaj;
}
