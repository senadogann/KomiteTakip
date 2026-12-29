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
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
        grpGorev = new System.Windows.Forms.GroupBox();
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
        lblYukBaslik = new System.Windows.Forms.Label();
        dgvYuk = new System.Windows.Forms.DataGridView();
        colYukUye = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colYukAcik = new System.Windows.Forms.DataGridViewTextBoxColumn();
        cmbKomiteFiltre = new System.Windows.Forms.ComboBox();
        cmbDurumFiltre = new System.Windows.Forms.ComboBox();
        chkGeciken = new System.Windows.Forms.CheckBox();
        dgvGorevler = new System.Windows.Forms.DataGridView();
        colGorevlerBaslik = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colGorevlerUye = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colGorevlerKomite = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colGorevlerEtkinlik = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colGorevlerTarih = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colGorevlerDurum = new System.Windows.Forms.DataGridViewTextBoxColumn();
        lblMesaj = new System.Windows.Forms.Label();
        grpGorev.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvYuk).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvGorevler).BeginInit();
        SuspendLayout();
        // 
        // grpGorev
        // 
        grpGorev.Controls.Add(lblGorevBaslik);
        grpGorev.Controls.Add(txtBaslik);
        grpGorev.Controls.Add(lblUye);
        grpGorev.Controls.Add(cmbUye);
        grpGorev.Controls.Add(lblEtkinlik);
        grpGorev.Controls.Add(cmbEtkinlik);
        grpGorev.Controls.Add(lblSonTarih);
        grpGorev.Controls.Add(dtpSonTarih);
        grpGorev.Controls.Add(btnAta);
        grpGorev.Controls.Add(btnGuncelle);
        grpGorev.Controls.Add(btnTemizle);
        grpGorev.Controls.Add(btnBaslat);
        grpGorev.Controls.Add(btnTamamla);
        grpGorev.Controls.Add(btnSil);
        grpGorev.Location = new System.Drawing.Point(17, 20);
        grpGorev.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        grpGorev.Name = "grpGorev";
        grpGorev.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
        grpGorev.Size = new System.Drawing.Size(414, 550);
        grpGorev.TabIndex = 0;
        grpGorev.TabStop = false;
        grpGorev.Text = "Görev bilgileri";
        // 
        // lblGorevBaslik
        // 
        lblGorevBaslik.AutoSize = true;
        lblGorevBaslik.Location = new System.Drawing.Point(17, 47);
        lblGorevBaslik.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
        lblGorevBaslik.Name = "lblGorevBaslik";
        lblGorevBaslik.Size = new System.Drawing.Size(56, 25);
        lblGorevBaslik.TabIndex = 0;
        lblGorevBaslik.Text = "Başlık";
        // 
        // txtBaslik
        // 
        txtBaslik.Location = new System.Drawing.Point(17, 77);
        txtBaslik.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        txtBaslik.MaxLength = 100;
        txtBaslik.Name = "txtBaslik";
        txtBaslik.Size = new System.Drawing.Size(375, 31);
        txtBaslik.TabIndex = 0;
        // 
        // lblUye
        // 
        lblUye.AutoSize = true;
        lblUye.Location = new System.Drawing.Point(17, 130);
        lblUye.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
        lblUye.Name = "lblUye";
        lblUye.Size = new System.Drawing.Size(100, 25);
        lblUye.TabIndex = 1;
        lblUye.Text = "Görevli üye";
        // 
        // cmbUye
        // 
        cmbUye.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbUye.FormattingEnabled = true;
        cmbUye.Location = new System.Drawing.Point(17, 160);
        cmbUye.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        cmbUye.Name = "cmbUye";
        cmbUye.Size = new System.Drawing.Size(375, 33);
        cmbUye.TabIndex = 1;
        // 
        // lblEtkinlik
        // 
        lblEtkinlik.AutoSize = true;
        lblEtkinlik.Location = new System.Drawing.Point(17, 213);
        lblEtkinlik.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
        lblEtkinlik.Name = "lblEtkinlik";
        lblEtkinlik.Size = new System.Drawing.Size(67, 25);
        lblEtkinlik.TabIndex = 2;
        lblEtkinlik.Text = "Etkinlik";
        // 
        // cmbEtkinlik
        // 
        cmbEtkinlik.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbEtkinlik.FormattingEnabled = true;
        cmbEtkinlik.Location = new System.Drawing.Point(17, 243);
        cmbEtkinlik.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        cmbEtkinlik.Name = "cmbEtkinlik";
        cmbEtkinlik.Size = new System.Drawing.Size(375, 33);
        cmbEtkinlik.TabIndex = 2;
        // 
        // lblSonTarih
        // 
        lblSonTarih.AutoSize = true;
        lblSonTarih.Location = new System.Drawing.Point(17, 297);
        lblSonTarih.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
        lblSonTarih.Name = "lblSonTarih";
        lblSonTarih.Size = new System.Drawing.Size(83, 25);
        lblSonTarih.TabIndex = 3;
        lblSonTarih.Text = "Son tarih";
        // 
        // dtpSonTarih
        // 
        dtpSonTarih.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        dtpSonTarih.Location = new System.Drawing.Point(17, 327);
        dtpSonTarih.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        dtpSonTarih.Name = "dtpSonTarih";
        dtpSonTarih.Size = new System.Drawing.Size(375, 31);
        dtpSonTarih.TabIndex = 3;
        // 
        // btnAta
        // 
        btnAta.BackColor = System.Drawing.Color.FromArgb(36, 64, 97);
        btnAta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnAta.ForeColor = System.Drawing.Color.White;
        btnAta.Location = new System.Drawing.Point(17, 397);
        btnAta.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        btnAta.Name = "btnAta";
        btnAta.Size = new System.Drawing.Size(120, 50);
        btnAta.TabIndex = 4;
        btnAta.Text = "Görevi ata";
        btnAta.UseVisualStyleBackColor = false;
        btnAta.Click += BtnAta_Click;
        // 
        // btnGuncelle
        // 
        btnGuncelle.Location = new System.Drawing.Point(146, 397);
        btnGuncelle.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        btnGuncelle.Name = "btnGuncelle";
        btnGuncelle.Size = new System.Drawing.Size(120, 50);
        btnGuncelle.TabIndex = 5;
        btnGuncelle.Text = "Güncelle";
        btnGuncelle.UseVisualStyleBackColor = true;
        btnGuncelle.Click += BtnGuncelle_Click;
        // 
        // btnTemizle
        // 
        btnTemizle.Location = new System.Drawing.Point(274, 397);
        btnTemizle.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        btnTemizle.Name = "btnTemizle";
        btnTemizle.Size = new System.Drawing.Size(120, 50);
        btnTemizle.TabIndex = 6;
        btnTemizle.Text = "Temizle";
        btnTemizle.UseVisualStyleBackColor = true;
        btnTemizle.Click += BtnTemizle_Click;
        // 
        // btnBaslat
        // 
        btnBaslat.Location = new System.Drawing.Point(17, 463);
        btnBaslat.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        btnBaslat.Name = "btnBaslat";
        btnBaslat.Size = new System.Drawing.Size(120, 50);
        btnBaslat.TabIndex = 7;
        btnBaslat.Text = "Başlat";
        btnBaslat.UseVisualStyleBackColor = true;
        btnBaslat.Click += BtnBaslat_Click;
        // 
        // btnTamamla
        // 
        btnTamamla.Location = new System.Drawing.Point(146, 463);
        btnTamamla.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        btnTamamla.Name = "btnTamamla";
        btnTamamla.Size = new System.Drawing.Size(120, 50);
        btnTamamla.TabIndex = 8;
        btnTamamla.Text = "Tamamla";
        btnTamamla.UseVisualStyleBackColor = true;
        btnTamamla.Click += BtnTamamla_Click;
        // 
        // btnSil
        // 
        btnSil.Location = new System.Drawing.Point(274, 463);
        btnSil.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        btnSil.Name = "btnSil";
        btnSil.Size = new System.Drawing.Size(120, 50);
        btnSil.TabIndex = 9;
        btnSil.Text = "Sil";
        btnSil.UseVisualStyleBackColor = true;
        btnSil.Click += BtnSil_Click;
        // 
        // lblYukBaslik
        // 
        lblYukBaslik.AutoSize = true;
        lblYukBaslik.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblYukBaslik.Location = new System.Drawing.Point(17, 593);
        lblYukBaslik.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
        lblYukBaslik.Name = "lblYukBaslik";
        lblYukBaslik.Size = new System.Drawing.Size(198, 25);
        lblYukBaslik.TabIndex = 1;
        lblYukBaslik.Text = "Üye başına açık görev";
        // 
        // dgvYuk
        // 
        dgvYuk.AllowUserToAddRows = false;
        dgvYuk.AllowUserToDeleteRows = false;
        dgvYuk.AllowUserToResizeRows = false;
        dgvYuk.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        dgvYuk.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        dgvYuk.BackgroundColor = System.Drawing.Color.White;
        dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
        dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
        dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
        dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        dgvYuk.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        dgvYuk.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvYuk.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colYukUye, colYukAcik });
        dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
        dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
        dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
        dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
        dgvYuk.DefaultCellStyle = dataGridViewCellStyle2;
        dgvYuk.Location = new System.Drawing.Point(17, 630);
        dgvYuk.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        dgvYuk.MultiSelect = false;
        dgvYuk.Name = "dgvYuk";
        dgvYuk.ReadOnly = true;
        dgvYuk.RowHeadersVisible = false;
        dgvYuk.RowHeadersWidth = 62;
        dgvYuk.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        dgvYuk.Size = new System.Drawing.Size(414, 333);
        dgvYuk.TabIndex = 10;
        // 
        // colYukUye
        // 
        colYukUye.FillWeight = 140F;
        colYukUye.HeaderText = "Üye";
        colYukUye.MinimumWidth = 8;
        colYukUye.Name = "colYukUye";
        colYukUye.ReadOnly = true;
        // 
        // colYukAcik
        // 
        colYukAcik.FillWeight = 80F;
        colYukAcik.HeaderText = "Açık görev";
        colYukAcik.MinimumWidth = 8;
        colYukAcik.Name = "colYukAcik";
        colYukAcik.ReadOnly = true;
        // 
        // cmbKomiteFiltre
        // 
        cmbKomiteFiltre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbKomiteFiltre.FormattingEnabled = true;
        cmbKomiteFiltre.Location = new System.Drawing.Point(451, 20);
        cmbKomiteFiltre.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        cmbKomiteFiltre.Name = "cmbKomiteFiltre";
        cmbKomiteFiltre.Size = new System.Drawing.Size(227, 33);
        cmbKomiteFiltre.TabIndex = 11;
        cmbKomiteFiltre.SelectedIndexChanged += FiltreDegisti;
        // 
        // cmbDurumFiltre
        // 
        cmbDurumFiltre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cmbDurumFiltre.FormattingEnabled = true;
        cmbDurumFiltre.Location = new System.Drawing.Point(694, 20);
        cmbDurumFiltre.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        cmbDurumFiltre.Name = "cmbDurumFiltre";
        cmbDurumFiltre.Size = new System.Drawing.Size(213, 33);
        cmbDurumFiltre.TabIndex = 12;
        cmbDurumFiltre.SelectedIndexChanged += FiltreDegisti;
        // 
        // chkGeciken
        // 
        chkGeciken.AutoSize = true;
        chkGeciken.Location = new System.Drawing.Point(929, 23);
        chkGeciken.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        chkGeciken.Name = "chkGeciken";
        chkGeciken.Size = new System.Drawing.Size(178, 29);
        chkGeciken.TabIndex = 13;
        chkGeciken.Text = "Sadece gecikenler";
        chkGeciken.CheckedChanged += FiltreDegisti;
        // 
        // dgvGorevler
        // 
        dgvGorevler.AllowUserToAddRows = false;
        dgvGorevler.AllowUserToDeleteRows = false;
        dgvGorevler.AllowUserToResizeRows = false;
        dgvGorevler.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        dgvGorevler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        dgvGorevler.BackgroundColor = System.Drawing.Color.White;
        dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
        dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
        dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
        dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        dgvGorevler.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
        dgvGorevler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dgvGorevler.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colGorevlerBaslik, colGorevlerUye, colGorevlerKomite, colGorevlerEtkinlik, colGorevlerTarih, colGorevlerDurum });
        dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
        dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI", 9F);
        dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
        dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
        dgvGorevler.DefaultCellStyle = dataGridViewCellStyle5;
        dgvGorevler.Location = new System.Drawing.Point(451, 77);
        dgvGorevler.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        dgvGorevler.MultiSelect = false;
        dgvGorevler.Name = "dgvGorevler";
        dgvGorevler.ReadOnly = true;
        dgvGorevler.RowHeadersVisible = false;
        dgvGorevler.RowHeadersWidth = 62;
        dgvGorevler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        dgvGorevler.Size = new System.Drawing.Size(1103, 887);
        dgvGorevler.TabIndex = 14;
        dgvGorevler.SelectionChanged += SecimDegisti;
        // 
        // colGorevlerBaslik
        // 
        colGorevlerBaslik.DataPropertyName = "Baslik";
        colGorevlerBaslik.FillWeight = 170F;
        colGorevlerBaslik.HeaderText = "Görev";
        colGorevlerBaslik.MinimumWidth = 8;
        colGorevlerBaslik.Name = "colGorevlerBaslik";
        colGorevlerBaslik.ReadOnly = true;
        // 
        // colGorevlerUye
        // 
        colGorevlerUye.DataPropertyName = "UyeAdi";
        colGorevlerUye.FillWeight = 110F;
        colGorevlerUye.HeaderText = "Üye";
        colGorevlerUye.MinimumWidth = 8;
        colGorevlerUye.Name = "colGorevlerUye";
        colGorevlerUye.ReadOnly = true;
        // 
        // colGorevlerKomite
        // 
        colGorevlerKomite.DataPropertyName = "KomiteAdi";
        colGorevlerKomite.FillWeight = 95F;
        colGorevlerKomite.HeaderText = "Komite";
        colGorevlerKomite.MinimumWidth = 8;
        colGorevlerKomite.Name = "colGorevlerKomite";
        colGorevlerKomite.ReadOnly = true;
        // 
        // colGorevlerEtkinlik
        // 
        colGorevlerEtkinlik.DataPropertyName = "EtkinlikAdi";
        colGorevlerEtkinlik.FillWeight = 125F;
        colGorevlerEtkinlik.HeaderText = "Etkinlik";
        colGorevlerEtkinlik.MinimumWidth = 8;
        colGorevlerEtkinlik.Name = "colGorevlerEtkinlik";
        colGorevlerEtkinlik.ReadOnly = true;
        // 
        // colGorevlerTarih
        // 
        colGorevlerTarih.DataPropertyName = "SonTarih";
        dataGridViewCellStyle4.Format = "d";
        colGorevlerTarih.DefaultCellStyle = dataGridViewCellStyle4;
        colGorevlerTarih.FillWeight = 75F;
        colGorevlerTarih.HeaderText = "Son tarih";
        colGorevlerTarih.MinimumWidth = 8;
        colGorevlerTarih.Name = "colGorevlerTarih";
        colGorevlerTarih.ReadOnly = true;
        // 
        // colGorevlerDurum
        // 
        colGorevlerDurum.DataPropertyName = "DurumMetni";
        colGorevlerDurum.FillWeight = 90F;
        colGorevlerDurum.HeaderText = "Durum";
        colGorevlerDurum.MinimumWidth = 8;
        colGorevlerDurum.Name = "colGorevlerDurum";
        colGorevlerDurum.ReadOnly = true;
        // 
        // lblMesaj
        // 
        lblMesaj.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        lblMesaj.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        lblMesaj.Location = new System.Drawing.Point(17, 980);
        lblMesaj.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
        lblMesaj.Name = "lblMesaj";
        lblMesaj.Size = new System.Drawing.Size(1537, 40);
        lblMesaj.TabIndex = 15;
        // 
        // GorevFormu
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(1571, 1033);
        Controls.Add(grpGorev);
        Controls.Add(lblYukBaslik);
        Controls.Add(dgvYuk);
        Controls.Add(cmbKomiteFiltre);
        Controls.Add(cmbDurumFiltre);
        Controls.Add(chkGeciken);
        Controls.Add(dgvGorevler);
        Controls.Add(lblMesaj);
        Font = new System.Drawing.Font("Segoe UI", 9F);
        Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
        MinimumSize = new System.Drawing.Size(1585, 1061);
        Name = "GorevFormu";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        Text = "Görevler";
        Load += GorevFormu_Load;
        grpGorev.ResumeLayout(false);
        grpGorev.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvYuk).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvGorevler).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private System.Windows.Forms.GroupBox grpGorev;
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
    private System.Windows.Forms.Label lblYukBaslik;
    private System.Windows.Forms.DataGridView dgvYuk;
    private System.Windows.Forms.DataGridViewTextBoxColumn colYukUye;
    private System.Windows.Forms.DataGridViewTextBoxColumn colYukAcik;
    private System.Windows.Forms.ComboBox cmbKomiteFiltre;
    private System.Windows.Forms.ComboBox cmbDurumFiltre;
    private System.Windows.Forms.CheckBox chkGeciken;
    private System.Windows.Forms.DataGridView dgvGorevler;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGorevlerBaslik;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGorevlerUye;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGorevlerKomite;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGorevlerEtkinlik;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGorevlerTarih;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGorevlerDurum;
    private System.Windows.Forms.Label lblMesaj;
}
