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
        this.grpEtkinlik = new System.Windows.Forms.GroupBox();
        this.lblAd = new System.Windows.Forms.Label();
        this.txtAd = new System.Windows.Forms.TextBox();
        this.lblTur = new System.Windows.Forms.Label();
        this.cmbTur = new System.Windows.Forms.ComboBox();
        this.lblTarih = new System.Windows.Forms.Label();
        this.dtpTarih = new System.Windows.Forms.DateTimePicker();
        this.lblKomite = new System.Windows.Forms.Label();
        this.cmbKomite = new System.Windows.Forms.ComboBox();
        this.btnEkle = new System.Windows.Forms.Button();
        this.btnGuncelle = new System.Windows.Forms.Button();
        this.btnTemizle = new System.Windows.Forms.Button();
        this.btnTamamla = new System.Windows.Forms.Button();
        this.grpPuan = new System.Windows.Forms.GroupBox();
        this.lblUye = new System.Windows.Forms.Label();
        this.cmbUye = new System.Windows.Forms.ComboBox();
        this.lblPuan = new System.Windows.Forms.Label();
        this.nudPuan = new System.Windows.Forms.NumericUpDown();
        this.chkTekrar = new System.Windows.Forms.CheckBox();
        this.btnPuanVer = new System.Windows.Forms.Button();
        this.lblAra = new System.Windows.Forms.Label();
        this.txtAra = new System.Windows.Forms.TextBox();
        this.cmbDurumFiltre = new System.Windows.Forms.ComboBox();
        this.dgvEtkinlikler = new System.Windows.Forms.DataGridView();
        this.colEtkinliklerAd = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colEtkinliklerTur = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colEtkinliklerTarih = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colEtkinliklerKomite = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colEtkinliklerDurum = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.lblRapor = new System.Windows.Forms.Label();
        this.dgvPuanlar = new System.Windows.Forms.DataGridView();
        this.colPuanlarUye = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colPuanlarPuan = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colPuanlarTekrar = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.lblMesaj = new System.Windows.Forms.Label();
        ((System.ComponentModel.ISupportInitialize)(this.dgvEtkinlikler)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvPuanlar)).BeginInit();
        this.grpEtkinlik.SuspendLayout();
        this.grpPuan.SuspendLayout();
        this.SuspendLayout();
        // grpEtkinlik
        this.grpEtkinlik.Location = new System.Drawing.Point(12, 12);
        this.grpEtkinlik.Name = "grpEtkinlik";
        this.grpEtkinlik.Size = new System.Drawing.Size(290, 330);
        this.grpEtkinlik.Text = "Etkinlik bilgileri";
        // lblAd
        this.lblAd.AutoSize = true;
        this.lblAd.Location = new System.Drawing.Point(12, 28);
        this.lblAd.Name = "lblAd";
        this.lblAd.Text = "Etkinlik adı";
        // txtAd
        this.txtAd.MaxLength = 100;
        this.txtAd.Location = new System.Drawing.Point(12, 46);
        this.txtAd.Name = "txtAd";
        this.txtAd.Size = new System.Drawing.Size(264, 23);
        this.txtAd.TabIndex = 0;
        // lblTur
        this.lblTur.AutoSize = true;
        this.lblTur.Location = new System.Drawing.Point(12, 78);
        this.lblTur.Name = "lblTur";
        this.lblTur.Text = "Tür";
        // cmbTur
        this.cmbTur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbTur.FormattingEnabled = true;
        this.cmbTur.Location = new System.Drawing.Point(12, 96);
        this.cmbTur.Name = "cmbTur";
        this.cmbTur.Size = new System.Drawing.Size(264, 23);
        this.cmbTur.TabIndex = 1;
        // lblTarih
        this.lblTarih.AutoSize = true;
        this.lblTarih.Location = new System.Drawing.Point(12, 128);
        this.lblTarih.Name = "lblTarih";
        this.lblTarih.Text = "Tarih";
        // dtpTarih
        this.dtpTarih.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpTarih.Location = new System.Drawing.Point(12, 146);
        this.dtpTarih.Name = "dtpTarih";
        this.dtpTarih.Size = new System.Drawing.Size(264, 23);
        this.dtpTarih.TabIndex = 2;
        // lblKomite
        this.lblKomite.AutoSize = true;
        this.lblKomite.Location = new System.Drawing.Point(12, 178);
        this.lblKomite.Name = "lblKomite";
        this.lblKomite.Text = "Sorumlu komite";
        // cmbKomite
        this.cmbKomite.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbKomite.FormattingEnabled = true;
        this.cmbKomite.Location = new System.Drawing.Point(12, 196);
        this.cmbKomite.Name = "cmbKomite";
        this.cmbKomite.Size = new System.Drawing.Size(264, 23);
        this.cmbKomite.TabIndex = 3;
        // btnEkle
        this.btnEkle.BackColor = System.Drawing.Color.FromArgb(36, 64, 97);
        this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnEkle.ForeColor = System.Drawing.Color.White;
        this.btnEkle.Location = new System.Drawing.Point(12, 238);
        this.btnEkle.Name = "btnEkle";
        this.btnEkle.Size = new System.Drawing.Size(84, 30);
        this.btnEkle.TabIndex = 4;
        this.btnEkle.Text = "Planla";
        this.btnEkle.Click += new System.EventHandler(this.BtnEkle_Click);
        // btnGuncelle
        this.btnGuncelle.Location = new System.Drawing.Point(102, 238);
        this.btnGuncelle.Name = "btnGuncelle";
        this.btnGuncelle.Size = new System.Drawing.Size(84, 30);
        this.btnGuncelle.TabIndex = 5;
        this.btnGuncelle.Text = "Güncelle";
        this.btnGuncelle.UseVisualStyleBackColor = true;
        this.btnGuncelle.Click += new System.EventHandler(this.BtnGuncelle_Click);
        // btnTemizle
        this.btnTemizle.Location = new System.Drawing.Point(192, 238);
        this.btnTemizle.Name = "btnTemizle";
        this.btnTemizle.Size = new System.Drawing.Size(84, 30);
        this.btnTemizle.TabIndex = 6;
        this.btnTemizle.Text = "Temizle";
        this.btnTemizle.UseVisualStyleBackColor = true;
        this.btnTemizle.Click += new System.EventHandler(this.BtnTemizle_Click);
        // btnTamamla
        this.btnTamamla.Location = new System.Drawing.Point(12, 278);
        this.btnTamamla.Name = "btnTamamla";
        this.btnTamamla.Size = new System.Drawing.Size(264, 30);
        this.btnTamamla.TabIndex = 7;
        this.btnTamamla.Text = "Etkinliği tamamla";
        this.btnTamamla.UseVisualStyleBackColor = true;
        this.btnTamamla.Click += new System.EventHandler(this.BtnTamamla_Click);
        // grpPuan
        this.grpPuan.Location = new System.Drawing.Point(12, 354);
        this.grpPuan.Name = "grpPuan";
        this.grpPuan.Size = new System.Drawing.Size(290, 224);
        this.grpPuan.Text = "Seçili etkinliğe puan ver";
        // lblUye
        this.lblUye.AutoSize = true;
        this.lblUye.Location = new System.Drawing.Point(12, 28);
        this.lblUye.Name = "lblUye";
        this.lblUye.Text = "Puanı veren üye";
        // cmbUye
        this.cmbUye.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbUye.FormattingEnabled = true;
        this.cmbUye.Location = new System.Drawing.Point(12, 46);
        this.cmbUye.Name = "cmbUye";
        this.cmbUye.Size = new System.Drawing.Size(264, 23);
        this.cmbUye.TabIndex = 8;
        // lblPuan
        this.lblPuan.AutoSize = true;
        this.lblPuan.Location = new System.Drawing.Point(12, 82);
        this.lblPuan.Name = "lblPuan";
        this.lblPuan.Text = "Puan (1-5)";
        // nudPuan
        this.nudPuan.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
        this.nudPuan.Value = new decimal(new int[] { 5, 0, 0, 0 });
        this.nudPuan.Location = new System.Drawing.Point(12, 100);
        this.nudPuan.Name = "nudPuan";
        this.nudPuan.Size = new System.Drawing.Size(80, 23);
        this.nudPuan.TabIndex = 9;
        // chkTekrar
        this.chkTekrar.AutoSize = true;
        this.chkTekrar.Checked = true;
        this.chkTekrar.CheckState = System.Windows.Forms.CheckState.Checked;
        this.chkTekrar.Location = new System.Drawing.Point(12, 138);
        this.chkTekrar.Name = "chkTekrar";
        this.chkTekrar.TabIndex = 10;
        this.chkTekrar.Text = "Bu etkinlik tekrar edilsin";
        // btnPuanVer
        this.btnPuanVer.BackColor = System.Drawing.Color.FromArgb(36, 64, 97);
        this.btnPuanVer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnPuanVer.ForeColor = System.Drawing.Color.White;
        this.btnPuanVer.Location = new System.Drawing.Point(12, 176);
        this.btnPuanVer.Name = "btnPuanVer";
        this.btnPuanVer.Size = new System.Drawing.Size(264, 30);
        this.btnPuanVer.TabIndex = 11;
        this.btnPuanVer.Text = "Puanı kaydet";
        this.btnPuanVer.Click += new System.EventHandler(this.BtnPuanVer_Click);
        // lblAra
        this.lblAra.AutoSize = true;
        this.lblAra.Location = new System.Drawing.Point(316, 15);
        this.lblAra.Name = "lblAra";
        this.lblAra.Text = "Ara";
        // txtAra
        this.txtAra.Location = new System.Drawing.Point(346, 12);
        this.txtAra.Name = "txtAra";
        this.txtAra.Size = new System.Drawing.Size(200, 23);
        this.txtAra.TabIndex = 12;
        this.txtAra.TextChanged += new System.EventHandler(this.FiltreDegisti);
        // cmbDurumFiltre
        this.cmbDurumFiltre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbDurumFiltre.FormattingEnabled = true;
        this.cmbDurumFiltre.Location = new System.Drawing.Point(558, 12);
        this.cmbDurumFiltre.Name = "cmbDurumFiltre";
        this.cmbDurumFiltre.Size = new System.Drawing.Size(140, 23);
        this.cmbDurumFiltre.TabIndex = 13;
        this.cmbDurumFiltre.SelectedIndexChanged += new System.EventHandler(this.FiltreDegisti);
        // colEtkinliklerAd
        this.colEtkinliklerAd.DataPropertyName = "Ad";
        this.colEtkinliklerAd.FillWeight = 160F;
        this.colEtkinliklerAd.HeaderText = "Etkinlik";
        this.colEtkinliklerAd.Name = "colEtkinliklerAd";
        this.colEtkinliklerAd.ReadOnly = true;
        // colEtkinliklerTur
        this.colEtkinliklerTur.DataPropertyName = "TurAdi";
        this.colEtkinliklerTur.FillWeight = 65F;
        this.colEtkinliklerTur.HeaderText = "Tür";
        this.colEtkinliklerTur.Name = "colEtkinliklerTur";
        this.colEtkinliklerTur.ReadOnly = true;
        // colEtkinliklerTarih
        this.colEtkinliklerTarih.DataPropertyName = "Tarih";
        this.colEtkinliklerTarih.DefaultCellStyle.Format = "d";
        this.colEtkinliklerTarih.FillWeight = 80F;
        this.colEtkinliklerTarih.HeaderText = "Tarih";
        this.colEtkinliklerTarih.Name = "colEtkinliklerTarih";
        this.colEtkinliklerTarih.ReadOnly = true;
        // colEtkinliklerKomite
        this.colEtkinliklerKomite.DataPropertyName = "KomiteAdi";
        this.colEtkinliklerKomite.FillWeight = 100F;
        this.colEtkinliklerKomite.HeaderText = "Komite";
        this.colEtkinliklerKomite.Name = "colEtkinliklerKomite";
        this.colEtkinliklerKomite.ReadOnly = true;
        // colEtkinliklerDurum
        this.colEtkinliklerDurum.DataPropertyName = "DurumMetni";
        this.colEtkinliklerDurum.FillWeight = 90F;
        this.colEtkinliklerDurum.HeaderText = "Durum";
        this.colEtkinliklerDurum.Name = "colEtkinliklerDurum";
        this.colEtkinliklerDurum.ReadOnly = true;
        // dgvEtkinlikler
        this.dgvEtkinlikler.AllowUserToAddRows = false;
        this.dgvEtkinlikler.AllowUserToDeleteRows = false;
        this.dgvEtkinlikler.AllowUserToResizeRows = false;
        this.dgvEtkinlikler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvEtkinlikler.BackgroundColor = System.Drawing.Color.White;
        this.dgvEtkinlikler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvEtkinlikler.MultiSelect = false;
        this.dgvEtkinlikler.ReadOnly = true;
        this.dgvEtkinlikler.RowHeadersVisible = false;
        this.dgvEtkinlikler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvEtkinlikler.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colEtkinliklerAd, this.colEtkinliklerTur, this.colEtkinliklerTarih, this.colEtkinliklerKomite, this.colEtkinliklerDurum });
        this.dgvEtkinlikler.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
        this.dgvEtkinlikler.Location = new System.Drawing.Point(316, 46);
        this.dgvEtkinlikler.Name = "dgvEtkinlikler";
        this.dgvEtkinlikler.Size = new System.Drawing.Size(772, 296);
        this.dgvEtkinlikler.TabIndex = 14;
        this.dgvEtkinlikler.SelectionChanged += new System.EventHandler(this.SecimDegisti);
        // lblRapor
        this.lblRapor.AutoSize = false;
        this.lblRapor.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
        this.lblRapor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblRapor.Location = new System.Drawing.Point(316, 352);
        this.lblRapor.Name = "lblRapor";
        this.lblRapor.Size = new System.Drawing.Size(772, 40);
        this.lblRapor.Text = "";
        // colPuanlarUye
        this.colPuanlarUye.FillWeight = 160F;
        this.colPuanlarUye.HeaderText = "Üye";
        this.colPuanlarUye.Name = "colPuanlarUye";
        this.colPuanlarUye.ReadOnly = true;
        // colPuanlarPuan
        this.colPuanlarPuan.FillWeight = 60F;
        this.colPuanlarPuan.HeaderText = "Puan";
        this.colPuanlarPuan.Name = "colPuanlarPuan";
        this.colPuanlarPuan.ReadOnly = true;
        // colPuanlarTekrar
        this.colPuanlarTekrar.FillWeight = 100F;
        this.colPuanlarTekrar.HeaderText = "Tekrar edilsin mi?";
        this.colPuanlarTekrar.Name = "colPuanlarTekrar";
        this.colPuanlarTekrar.ReadOnly = true;
        // dgvPuanlar
        this.dgvPuanlar.AllowUserToAddRows = false;
        this.dgvPuanlar.AllowUserToDeleteRows = false;
        this.dgvPuanlar.AllowUserToResizeRows = false;
        this.dgvPuanlar.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvPuanlar.BackgroundColor = System.Drawing.Color.White;
        this.dgvPuanlar.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvPuanlar.MultiSelect = false;
        this.dgvPuanlar.ReadOnly = true;
        this.dgvPuanlar.RowHeadersVisible = false;
        this.dgvPuanlar.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvPuanlar.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colPuanlarUye, this.colPuanlarPuan, this.colPuanlarTekrar });
        this.dgvPuanlar.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
        this.dgvPuanlar.Location = new System.Drawing.Point(316, 398);
        this.dgvPuanlar.Name = "dgvPuanlar";
        this.dgvPuanlar.Size = new System.Drawing.Size(772, 180);
        this.dgvPuanlar.TabIndex = 15;
        // lblMesaj
        this.lblMesaj.AutoSize = false;
        this.lblMesaj.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
        this.lblMesaj.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblMesaj.Location = new System.Drawing.Point(12, 588);
        this.lblMesaj.Name = "lblMesaj";
        this.lblMesaj.Size = new System.Drawing.Size(1076, 24);
        this.lblMesaj.Text = "";
        this.grpEtkinlik.Controls.Add(this.lblAd);
        this.grpEtkinlik.Controls.Add(this.txtAd);
        this.grpEtkinlik.Controls.Add(this.lblTur);
        this.grpEtkinlik.Controls.Add(this.cmbTur);
        this.grpEtkinlik.Controls.Add(this.lblTarih);
        this.grpEtkinlik.Controls.Add(this.dtpTarih);
        this.grpEtkinlik.Controls.Add(this.lblKomite);
        this.grpEtkinlik.Controls.Add(this.cmbKomite);
        this.grpEtkinlik.Controls.Add(this.btnEkle);
        this.grpEtkinlik.Controls.Add(this.btnGuncelle);
        this.grpEtkinlik.Controls.Add(this.btnTemizle);
        this.grpEtkinlik.Controls.Add(this.btnTamamla);
        this.grpPuan.Controls.Add(this.lblUye);
        this.grpPuan.Controls.Add(this.cmbUye);
        this.grpPuan.Controls.Add(this.lblPuan);
        this.grpPuan.Controls.Add(this.nudPuan);
        this.grpPuan.Controls.Add(this.chkTekrar);
        this.grpPuan.Controls.Add(this.btnPuanVer);
        // EtkinlikFormu
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(1100, 620);
        this.Controls.Add(this.grpEtkinlik);
        this.Controls.Add(this.grpPuan);
        this.Controls.Add(this.lblAra);
        this.Controls.Add(this.txtAra);
        this.Controls.Add(this.cmbDurumFiltre);
        this.Controls.Add(this.dgvEtkinlikler);
        this.Controls.Add(this.lblRapor);
        this.Controls.Add(this.dgvPuanlar);
        this.Controls.Add(this.lblMesaj);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.MinimumSize = new System.Drawing.Size(1116, 659);
        this.Name = "EtkinlikFormu";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Etkinlikler ve puanlar";

        ((System.ComponentModel.ISupportInitialize)(this.dgvEtkinlikler)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvPuanlar)).EndInit();
        this.grpEtkinlik.ResumeLayout(false);
        this.grpEtkinlik.PerformLayout();
        this.grpPuan.ResumeLayout(false);
        this.grpPuan.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.GroupBox grpEtkinlik;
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
    private System.Windows.Forms.GroupBox grpPuan;
    private System.Windows.Forms.Label lblUye;
    private System.Windows.Forms.ComboBox cmbUye;
    private System.Windows.Forms.Label lblPuan;
    private System.Windows.Forms.NumericUpDown nudPuan;
    private System.Windows.Forms.CheckBox chkTekrar;
    private System.Windows.Forms.Button btnPuanVer;
    private System.Windows.Forms.Label lblAra;
    private System.Windows.Forms.TextBox txtAra;
    private System.Windows.Forms.ComboBox cmbDurumFiltre;
    private System.Windows.Forms.DataGridView dgvEtkinlikler;
    private System.Windows.Forms.DataGridViewTextBoxColumn colEtkinliklerAd;
    private System.Windows.Forms.DataGridViewTextBoxColumn colEtkinliklerTur;
    private System.Windows.Forms.DataGridViewTextBoxColumn colEtkinliklerTarih;
    private System.Windows.Forms.DataGridViewTextBoxColumn colEtkinliklerKomite;
    private System.Windows.Forms.DataGridViewTextBoxColumn colEtkinliklerDurum;
    private System.Windows.Forms.Label lblRapor;
    private System.Windows.Forms.DataGridView dgvPuanlar;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPuanlarUye;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPuanlarPuan;
    private System.Windows.Forms.DataGridViewTextBoxColumn colPuanlarTekrar;
    private System.Windows.Forms.Label lblMesaj;
}
