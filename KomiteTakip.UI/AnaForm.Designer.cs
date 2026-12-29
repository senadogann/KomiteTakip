namespace KomiteTakip.UI;

partial class AnaForm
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
        this.pnlUst = new System.Windows.Forms.Panel();
        this.lblBaslik = new System.Windows.Forms.Label();
        this.btnUyeler = new System.Windows.Forms.Button();
        this.btnGorevler = new System.Windows.Forms.Button();
        this.btnEtkinlikler = new System.Windows.Forms.Button();
        this.lblGecikenBaslik = new System.Windows.Forms.Label();
        this.dgvGeciken = new System.Windows.Forms.DataGridView();
        this.colGecikenBaslik = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colGecikenUye = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colGecikenKomite = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colGecikenTarih = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.lblYukBaslik = new System.Windows.Forms.Label();
        this.dgvYuk = new System.Windows.Forms.DataGridView();
        this.colYukUye = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colYukKomite = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colYukAcik = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.lblMesaj = new System.Windows.Forms.Label();
        ((System.ComponentModel.ISupportInitialize)(this.dgvGeciken)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvYuk)).BeginInit();
        this.pnlUst.SuspendLayout();
        this.SuspendLayout();
        // pnlUst
        this.pnlUst.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
        this.pnlUst.BackColor = System.Drawing.Color.FromArgb(36, 64, 97);
        this.pnlUst.Location = new System.Drawing.Point(0, 0);
        this.pnlUst.Name = "pnlUst";
        this.pnlUst.Size = new System.Drawing.Size(900, 64);
        // lblBaslik
        this.lblBaslik.AutoSize = true;
        this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
        this.lblBaslik.ForeColor = System.Drawing.Color.White;
        this.lblBaslik.Location = new System.Drawing.Point(16, 17);
        this.lblBaslik.Name = "lblBaslik";
        this.lblBaslik.Text = "Komite Görev ve Etkinlik Takibi";
        // btnUyeler
        this.btnUyeler.BackColor = System.Drawing.Color.FromArgb(36, 64, 97);
        this.btnUyeler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnUyeler.ForeColor = System.Drawing.Color.White;
        this.btnUyeler.Location = new System.Drawing.Point(16, 84);
        this.btnUyeler.Name = "btnUyeler";
        this.btnUyeler.Size = new System.Drawing.Size(180, 48);
        this.btnUyeler.TabIndex = 0;
        this.btnUyeler.Text = "Üyeler ve komiteler";
        this.btnUyeler.Click += new System.EventHandler(this.BtnUyeler_Click);
        // btnGorevler
        this.btnGorevler.BackColor = System.Drawing.Color.FromArgb(36, 64, 97);
        this.btnGorevler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnGorevler.ForeColor = System.Drawing.Color.White;
        this.btnGorevler.Location = new System.Drawing.Point(16, 142);
        this.btnGorevler.Name = "btnGorevler";
        this.btnGorevler.Size = new System.Drawing.Size(180, 48);
        this.btnGorevler.TabIndex = 1;
        this.btnGorevler.Text = "Görevler";
        this.btnGorevler.Click += new System.EventHandler(this.BtnGorevler_Click);
        // btnEtkinlikler
        this.btnEtkinlikler.BackColor = System.Drawing.Color.FromArgb(36, 64, 97);
        this.btnEtkinlikler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnEtkinlikler.ForeColor = System.Drawing.Color.White;
        this.btnEtkinlikler.Location = new System.Drawing.Point(16, 200);
        this.btnEtkinlikler.Name = "btnEtkinlikler";
        this.btnEtkinlikler.Size = new System.Drawing.Size(180, 48);
        this.btnEtkinlikler.TabIndex = 2;
        this.btnEtkinlikler.Text = "Etkinlikler ve puanlar";
        this.btnEtkinlikler.Click += new System.EventHandler(this.BtnEtkinlikler_Click);
        // lblGecikenBaslik
        this.lblGecikenBaslik.AutoSize = true;
        this.lblGecikenBaslik.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblGecikenBaslik.Location = new System.Drawing.Point(214, 84);
        this.lblGecikenBaslik.Name = "lblGecikenBaslik";
        this.lblGecikenBaslik.Text = "Geciken görevler";
        // colGecikenBaslik
        this.colGecikenBaslik.FillWeight = 180F;
        this.colGecikenBaslik.HeaderText = "Görev";
        this.colGecikenBaslik.Name = "colGecikenBaslik";
        this.colGecikenBaslik.ReadOnly = true;
        // colGecikenUye
        this.colGecikenUye.FillWeight = 110F;
        this.colGecikenUye.HeaderText = "Üye";
        this.colGecikenUye.Name = "colGecikenUye";
        this.colGecikenUye.ReadOnly = true;
        // colGecikenKomite
        this.colGecikenKomite.FillWeight = 100F;
        this.colGecikenKomite.HeaderText = "Komite";
        this.colGecikenKomite.Name = "colGecikenKomite";
        this.colGecikenKomite.ReadOnly = true;
        // colGecikenTarih
        this.colGecikenTarih.DefaultCellStyle.Format = "d";
        this.colGecikenTarih.FillWeight = 80F;
        this.colGecikenTarih.HeaderText = "Son tarih";
        this.colGecikenTarih.Name = "colGecikenTarih";
        this.colGecikenTarih.ReadOnly = true;
        // dgvGeciken
        this.dgvGeciken.AllowUserToAddRows = false;
        this.dgvGeciken.AllowUserToDeleteRows = false;
        this.dgvGeciken.AllowUserToResizeRows = false;
        this.dgvGeciken.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvGeciken.BackgroundColor = System.Drawing.Color.White;
        this.dgvGeciken.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvGeciken.MultiSelect = false;
        this.dgvGeciken.ReadOnly = true;
        this.dgvGeciken.RowHeadersVisible = false;
        this.dgvGeciken.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvGeciken.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colGecikenBaslik, this.colGecikenUye, this.colGecikenKomite, this.colGecikenTarih });
        this.dgvGeciken.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
        this.dgvGeciken.Location = new System.Drawing.Point(214, 106);
        this.dgvGeciken.Name = "dgvGeciken";
        this.dgvGeciken.Size = new System.Drawing.Size(670, 160);
        this.dgvGeciken.TabIndex = 3;
        // lblYukBaslik
        this.lblYukBaslik.AutoSize = true;
        this.lblYukBaslik.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
        this.lblYukBaslik.Location = new System.Drawing.Point(214, 282);
        this.lblYukBaslik.Name = "lblYukBaslik";
        this.lblYukBaslik.Text = "Üye başına açık görev";
        // colYukUye
        this.colYukUye.FillWeight = 150F;
        this.colYukUye.HeaderText = "Üye";
        this.colYukUye.Name = "colYukUye";
        this.colYukUye.ReadOnly = true;
        // colYukKomite
        this.colYukKomite.FillWeight = 130F;
        this.colYukKomite.HeaderText = "Komite";
        this.colYukKomite.Name = "colYukKomite";
        this.colYukKomite.ReadOnly = true;
        // colYukAcik
        this.colYukAcik.FillWeight = 80F;
        this.colYukAcik.HeaderText = "Açık görev";
        this.colYukAcik.Name = "colYukAcik";
        this.colYukAcik.ReadOnly = true;
        // dgvYuk
        this.dgvYuk.AllowUserToAddRows = false;
        this.dgvYuk.AllowUserToDeleteRows = false;
        this.dgvYuk.AllowUserToResizeRows = false;
        this.dgvYuk.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvYuk.BackgroundColor = System.Drawing.Color.White;
        this.dgvYuk.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvYuk.MultiSelect = false;
        this.dgvYuk.ReadOnly = true;
        this.dgvYuk.RowHeadersVisible = false;
        this.dgvYuk.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvYuk.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colYukUye, this.colYukKomite, this.colYukAcik });
        this.dgvYuk.Anchor = (System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
        this.dgvYuk.Location = new System.Drawing.Point(214, 304);
        this.dgvYuk.Name = "dgvYuk";
        this.dgvYuk.Size = new System.Drawing.Size(670, 212);
        this.dgvYuk.TabIndex = 4;
        // lblMesaj
        this.lblMesaj.AutoSize = false;
        this.lblMesaj.Anchor = (System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right);
        this.lblMesaj.Location = new System.Drawing.Point(16, 530);
        this.lblMesaj.Name = "lblMesaj";
        this.lblMesaj.Size = new System.Drawing.Size(868, 20);
        this.lblMesaj.Text = "";
        this.pnlUst.Controls.Add(this.lblBaslik);
        // AnaForm
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(900, 560);
        this.Controls.Add(this.pnlUst);
        this.Controls.Add(this.btnUyeler);
        this.Controls.Add(this.btnGorevler);
        this.Controls.Add(this.btnEtkinlikler);
        this.Controls.Add(this.lblGecikenBaslik);
        this.Controls.Add(this.dgvGeciken);
        this.Controls.Add(this.lblYukBaslik);
        this.Controls.Add(this.dgvYuk);
        this.Controls.Add(this.lblMesaj);
        this.Font = new System.Drawing.Font("Segoe UI", 9F);
        this.MinimumSize = new System.Drawing.Size(916, 599);
        this.Name = "AnaForm";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "Topluluk Komite Görev ve Etkinlik Takip Sistemi";

        ((System.ComponentModel.ISupportInitialize)(this.dgvGeciken)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.dgvYuk)).EndInit();
        this.pnlUst.ResumeLayout(false);
        this.pnlUst.PerformLayout();
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private System.Windows.Forms.Panel pnlUst;
    private System.Windows.Forms.Label lblBaslik;
    private System.Windows.Forms.Button btnUyeler;
    private System.Windows.Forms.Button btnGorevler;
    private System.Windows.Forms.Button btnEtkinlikler;
    private System.Windows.Forms.Label lblGecikenBaslik;
    private System.Windows.Forms.DataGridView dgvGeciken;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGecikenBaslik;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGecikenUye;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGecikenKomite;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGecikenTarih;
    private System.Windows.Forms.Label lblYukBaslik;
    private System.Windows.Forms.DataGridView dgvYuk;
    private System.Windows.Forms.DataGridViewTextBoxColumn colYukUye;
    private System.Windows.Forms.DataGridViewTextBoxColumn colYukKomite;
    private System.Windows.Forms.DataGridViewTextBoxColumn colYukAcik;
    private System.Windows.Forms.Label lblMesaj;
}
