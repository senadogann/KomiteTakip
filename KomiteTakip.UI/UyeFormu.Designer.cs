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
        this.grpUye = new System.Windows.Forms.GroupBox();
        this.lblAdSoyad = new System.Windows.Forms.Label();
        this.txtAdSoyad = new System.Windows.Forms.TextBox();
        this.lblOgrenciNo = new System.Windows.Forms.Label();
        this.txtOgrenciNo = new System.Windows.Forms.TextBox();
        this.lblKomite = new System.Windows.Forms.Label();
        this.cmbKomite = new System.Windows.Forms.ComboBox();
        this.btnEkle = new System.Windows.Forms.Button();
        this.btnGuncelle = new System.Windows.Forms.Button();
        this.btnTemizle = new System.Windows.Forms.Button();
        this.btnPasif = new System.Windows.Forms.Button();
        this.btnAktif = new System.Windows.Forms.Button();
        this.grpKomite = new System.Windows.Forms.GroupBox();
        this.lblYeniKomite = new System.Windows.Forms.Label();
        this.txtYeniKomite = new System.Windows.Forms.TextBox();
        this.btnKomiteEkle = new System.Windows.Forms.Button();
        this.lblAra = new System.Windows.Forms.Label();
        this.txtAra = new System.Windows.Forms.TextBox();
        this.cmbKomiteFiltre = new System.Windows.Forms.ComboBox();
        this.chkPasifler = new System.Windows.Forms.CheckBox();
        this.dgvUyeler = new System.Windows.Forms.DataGridView();
        this.colUyelerAd = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colUyelerNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colUyelerKomite = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colUyelerDurum = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.lblMesaj = new System.Windows.Forms.Label();
        ((System.ComponentModel.ISupportInitialize)(this.dgvUyeler)).BeginInit();
        this.grpUye.SuspendLayout();
        this.grpKomite.SuspendLayout();
        this.SuspendLayout();
        // grpUye
        this.grpUye.Location = new System.Drawing.Point(12, 12);
        this.grpUye.Name = "grpUye";
        this.grpUye.Size = new System.Drawing.Size(290, 270);
        this.grpUye.Text = "Üye bilgileri";
        // lblAdSoyad
        this.lblAdSoyad.AutoSize = true;
        this.lblAdSoyad.Location = new System.Drawing.Point(12, 28);
        this.lblAdSoyad.Name = "lblAdSoyad";
        this.lblAdSoyad.Text = "Ad soyad";
        // txtAdSoyad
        this.txtAdSoyad.MaxLength = 100;
        this.txtAdSoyad.Location = new System.Drawing.Point(12, 46);
        this.txtAdSoyad.Name = "txtAdSoyad";
        this.txtAdSoyad.Size = new System.Drawing.Size(264, 23);
        this.txtAdSoyad.TabIndex = 0;
        // lblOgrenciNo
        this.lblOgrenciNo.AutoSize = true;
        this.lblOgrenciNo.Location = new System.Drawing.Point(12, 78);
        this.lblOgrenciNo.Name = "lblOgrenciNo";
        this.lblOgrenciNo.Text = "Öğrenci numarası";
        // txtOgrenciNo
        this.txtOgrenciNo.MaxLength = 20;
        this.txtOgrenciNo.Location = new System.Drawing.Point(12, 96);
        this.txtOgrenciNo.Name = "txtOgrenciNo";
        this.txtOgrenciNo.Size = new System.Drawing.Size(264, 23);
        this.txtOgrenciNo.TabIndex = 1;
        // lblKomite
        this.lblKomite.AutoSize = true;
        this.lblKomite.Location = new System.Drawing.Point(12, 128);
        this.lblKomite.Name = "lblKomite";
        this.lblKomite.Text = "Komite";
        // cmbKomite
        this.cmbKomite.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbKomite.FormattingEnabled = true;
        this.cmbKomite.Location = new System.Drawing.Point(12, 146);
        this.cmbKomite.Name = "cmbKomite";
        this.cmbKomite.Size = new System.Drawing.Size(264, 23);
        this.cmbKomite.TabIndex = 2;
        // btnEkle
        this.btnEkle.BackColor = System.Drawing.Color.FromArgb(36, 64, 97);
        this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnEkle.ForeColor = System.Drawing.Color.White;
        this.btnEkle.Location = new System.Drawing.Point(12, 186);
        this.btnEkle.Name = "btnEkle";
        this.btnEkle.Size = new System.Drawing.Size(84, 30);
        this.btnEkle.TabIndex = 3;
        this.btnEkle.Text = "Ekle";
        this.btnEkle.Click += new System.EventHandler(this.BtnEkle_Click);
        // btnGuncelle
        this.btnGuncelle.Location = new System.Drawing.Point(102, 186);
        this.btnGuncelle.Name = "btnGuncelle";
        this.btnGuncelle.Size = new System.Drawing.Size(84, 30);
        this.btnGuncelle.TabIndex = 4;
        this.btnGuncelle.Text = "Güncelle";
        this.btnGuncelle.UseVisualStyleBackColor = true;
        this.btnGuncelle.Click += new System.EventHandler(this.BtnGuncelle_Click);
        // btnTemizle
        this.btnTemizle.Location = new System.Drawing.Point(192, 186);
        this.btnTemizle.Name = "btnTemizle";
        this.btnTemizle.Size = new System.Drawing.Size(84, 30);
        this.btnTemizle.TabIndex = 5;
        this.btnTemizle.Text = "Temizle";
        this.btnTemizle.UseVisualStyleBackColor = true;
        this.btnTemizle.Click += new System.EventHandler(this.BtnTemizle_Click);
        // btnPasif
        this.btnPasif.Location = new System.Drawing.Point(12, 224);
        this.btnPasif.Name = "btnPasif";
        this.btnPasif.Size = new System.Drawing.Size(129, 30);
        this.btnPasif.TabIndex = 6;
        this.btnPasif.Text = "Pasife al";
        this.btnPasif.UseVisualStyleBackColor = true;
        this.btnPasif.Click += new System.EventHandler(this.BtnPasif_Click);
        // btnAktif
        this.btnAktif.Location = new System.Drawing.Point(147, 224);
        this.btnAktif.Name = "btnAktif";
        this.btnAktif.Size = new System.Drawing.Size(129, 30);
        this.btnAktif.TabIndex = 7;
        this.btnAktif.Text = "Aktif et";
        this.btnAktif.UseVisualStyleBackColor = true;
        this.btnAktif.Click += new System.EventHandler(this.BtnAktif_Click);
        // grpKomite
        this.grpKomite.Location = new System.Drawing.Point(12, 294);
        this.grpKomite.Name = "grpKomite";
        this.grpKomite.Size = new System.Drawing.Size(290, 96);
        this.grpKomite.Text = "Yeni komite";
        // lblYeniKomite
        this.lblYeniKomite.AutoSize = true;
        this.lblYeniKomite.Location = new System.Drawing.Point(12, 28);
        this.lblYeniKomite.Name = "lblYeniKomite";
        this.lblYeniKomite.Text = "Komite adı";
        // txtYeniKomite
        this.txtYeniKomite.MaxLength = 100;
        this.txtYeniKomite.Location = new System.Drawing.Point(12, 48);
        this.txtYeniKomite.Name = "txtYeniKomite";
        this.txtYeniKomite.Size = new System.Drawing.Size(174, 23);
        this.txtYeniKomite.TabIndex = 8;
        // btnKomiteEkle
        this.btnKomiteEkle.Location = new System.Drawing.Point(192, 45);
        this.btnKomiteEkle.Name = "btnKomiteEkle";
        this.btnKomiteEkle.Size = new System.Drawing.Size(84, 30);
        this.btnKomiteEkle.TabIndex = 9;
        this.btnKomiteEkle.Text = "Ekle";
        this.btnKomiteEkle.UseVisualStyleBackColor = true;
        this.btnKomiteEkle.Click += new System.EventHandler(this.BtnKomiteEkle_Click);
        // lblAra
        this.lblAra.AutoSize = true;
        this.lblAra.Location = new System.Drawing.Point(316, 15);
        this.lblAra.Name = "lblAra";
        this.lblAra.Text = "Ara";
        // txtAra
        this.txtAra.Location = new System.Drawing.Point(346, 12);
        this.txtAra.Name = "txtAra";
        this.txtAra.Size = new System.Drawing.Size(180, 23);
        this.txtAra.TabIndex = 10;
        this.txtAra.TextChanged += new System.EventHandler(this.FiltreDegisti);
        // cmbKomiteFiltre
        this.cmbKomiteFiltre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbKomiteFiltre.FormattingEnabled = true;
        this.cmbKomiteFiltre.Location = new System.Drawing.Point(538, 12);
        this.cmbKomiteFiltre.Name = "cmbKomiteFiltre";
        this.cmbKomiteFiltre.Size = new System.Drawing.Size(170, 23);
        this.cmbKomiteFiltre.TabIndex = 11;
        this.cmbKomiteFiltre.SelectedIndexChanged += new System.EventHandler(this.FiltreDegisti);
        // chkPasifler
        this.chkPasifler.AutoSize = true;
        this.chkPasifler.Location = new System.Drawing.Point(722, 14);
        this.chkPasifler.Name = "chkPasifler";
        this.chkPasifler.TabIndex = 12;
        this.chkPasifler.Text = "Pasifleri de göster";
        this.chkPasifler.CheckedChanged += new System.EventHandler(this.FiltreDegisti);
        // colUyelerAd
        this.colUyelerAd.DataPropertyName = "AdSoyad";
        this.colUyelerAd.FillWeight = 150F;
        this.colUyelerAd.HeaderText = "Ad soyad";
        this.colUyelerAd.Name = "colUyelerAd";
        this.colUyelerAd.ReadOnly = true;
        // colUyelerNo
        this.colUyelerNo.DataPropertyName = "OgrenciNo";
        this.colUyelerNo.FillWeight = 100F;
        this.colUyelerNo.HeaderText = "Öğrenci no";
        this.colUyelerNo.Name = "colUyelerNo";
        this.colUyelerNo.ReadOnly = true;
        // colUyelerKomite
        this.colUyelerKomite.DataPropertyName = "KomiteAdi";
        this.colUyelerKomite.FillWeight = 110F;
        this.colUyelerKomite.HeaderText = "Komite";
        this.colUyelerKomite.Name = "colUyelerKomite";
        this.colUyelerKomite.ReadOnly = true;
        // colUyelerDurum
        this.colUyelerDurum.DataPropertyName = "DurumMetni";
        this.colUyelerDurum.FillWeight = 60F;
        this.colUyelerDurum.HeaderText = "Durum";
        this.colUyelerDurum.Name = "colUyelerDurum";
        this.colUyelerDurum.ReadOnly = true;
        // dgvUyeler
        this.dgvUyeler.AllowUserToAddRows = false;
        this.dgvUyeler.AllowUserToDeleteRows = false;
        this.dgvUyeler.AllowUserToResizeRows = false;
        this.dgvUyeler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvUyeler.BackgroundColor = System.Drawing.Color.White;
        this.dgvUyeler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvUyeler.MultiSelect = false;
        this.dgvUyeler.ReadOnly = true;
        this.dgvUyeler.RowHeadersVisible = false;
        this.dgvUyeler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvUyeler.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colUyelerAd, this.colUyelerNo, this.colUyelerKomite, this.colUyelerDurum });
        this.dgvUyeler.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
        this.dgvUyeler.Location = new System.Drawing.Point(316, 46);
        this.dgvUyeler.Name = "dgvUyeler";
        this.dgvUyeler.Size = new System.Drawing.Size(612, 452);
        this.dgvUyeler.TabIndex = 13;
        this.dgvUyeler.SelectionChanged += new System.EventHandler(this.SecimDegisti);
        // lblMesaj
        this.lblMesaj.AutoSize = false;
        this.lblMesaj.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
        this.lblMesaj.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblMesaj.Location = new System.Drawing.Point(12, 508);
        this.lblMesaj.Name = "lblMesaj";
        this.lblMesaj.Size = new System.Drawing.Size(916, 24);
        this.lblMesaj.Text = "";
        this.grpUye.Controls.Add(this.lblAdSoyad);
        this.grpUye.Controls.Add(this.txtAdSoyad);
        this.grpUye.Controls.Add(this.lblOgrenciNo);
        this.grpUye.Controls.Add(this.txtOgrenciNo);
        this.grpUye.Controls.Add(this.lblKomite);
        this.grpUye.Controls.Add(this.cmbKomite);
        this.grpUye.Controls.Add(this.btnEkle);
        this.grpUye.Controls.Add(this.btnGuncelle);
        this.grpUye.Controls.Add(this.btnTemizle);
        this.grpUye.Controls.Add(this.btnPasif);
        this.grpUye.Controls.Add(this.btnAktif);
        this.grpKomite.Controls.Add(this.lblYeniKomite);
        this.grpKomite.Controls.Add(this.txtYeniKomite);
        this.grpKomite.Controls.Add(this.btnKomiteEkle);
        // UyeFormu
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(940, 540);
        this.Controls.Add(this.grpUye);
        this.Controls.Add(this.grpKomite);
        this.Controls.Add(this.lblAra);
        this.Controls.Add(this.txtAra);
        this.Controls.Add(this.cmbKomiteFiltre);
        this.Controls.Add(this.chkPasifler);
        this.Controls.Add(this.dgvUyeler);
        this.Controls.Add(this.lblMesaj);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.MinimumSize = new System.Drawing.Size(956, 579);
        this.Name = "UyeFormu";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Üyeler ve komiteler";

        ((System.ComponentModel.ISupportInitialize)(this.dgvUyeler)).EndInit();
        this.grpUye.ResumeLayout(false);
        this.grpUye.PerformLayout();
        this.grpKomite.ResumeLayout(false);
        this.grpKomite.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.GroupBox grpUye;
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
    private System.Windows.Forms.GroupBox grpKomite;
    private System.Windows.Forms.Label lblYeniKomite;
    private System.Windows.Forms.TextBox txtYeniKomite;
    private System.Windows.Forms.Button btnKomiteEkle;
    private System.Windows.Forms.Label lblAra;
    private System.Windows.Forms.TextBox txtAra;
    private System.Windows.Forms.ComboBox cmbKomiteFiltre;
    private System.Windows.Forms.CheckBox chkPasifler;
    private System.Windows.Forms.DataGridView dgvUyeler;
    private System.Windows.Forms.DataGridViewTextBoxColumn colUyelerAd;
    private System.Windows.Forms.DataGridViewTextBoxColumn colUyelerNo;
    private System.Windows.Forms.DataGridViewTextBoxColumn colUyelerKomite;
    private System.Windows.Forms.DataGridViewTextBoxColumn colUyelerDurum;
    private System.Windows.Forms.Label lblMesaj;
}
