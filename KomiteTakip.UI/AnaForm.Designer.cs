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
        pnlIcerik = new System.Windows.Forms.Panel();
        pnlUst = new System.Windows.Forms.Panel();
        lblBaslik = new System.Windows.Forms.Label();
        pnlMenu = new System.Windows.Forms.Panel();
        lblUygulama = new System.Windows.Forms.Label();
        lblAltBaslik = new System.Windows.Forms.Label();
        pnlSecim = new System.Windows.Forms.Panel();
        btnAnaEkran = new System.Windows.Forms.Button();
        btnUyeler = new System.Windows.Forms.Button();
        btnGorevler = new System.Windows.Forms.Button();
        btnEtkinlikler = new System.Windows.Forms.Button();
        lblKayitYeri = new System.Windows.Forms.Label();
        pnlUst.SuspendLayout();
        pnlMenu.SuspendLayout();
        SuspendLayout();
        // 
        // pnlIcerik
        // 
        pnlIcerik.BackColor = System.Drawing.Color.FromArgb(246, 247, 251);
        pnlIcerik.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlIcerik.Location = new System.Drawing.Point(210, 56);
        pnlIcerik.Name = "pnlIcerik";
        pnlIcerik.Size = new System.Drawing.Size(970, 574);
        // 
        // pnlUst
        // 
        pnlUst.Controls.Add(lblBaslik);
        pnlUst.BackColor = System.Drawing.Color.White;
        pnlUst.Dock = System.Windows.Forms.DockStyle.Top;
        pnlUst.Location = new System.Drawing.Point(210, 0);
        pnlUst.Name = "pnlUst";
        pnlUst.Size = new System.Drawing.Size(970, 56);
        // 
        // lblBaslik
        // 
        lblBaslik.AutoSize = true;
        lblBaslik.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
        lblBaslik.ForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        lblBaslik.Text = "Ana Ekran";
        lblBaslik.Location = new System.Drawing.Point(20, 14);
        lblBaslik.Name = "lblBaslik";
        // 
        // pnlMenu
        // 
        pnlMenu.Controls.Add(lblUygulama);
        pnlMenu.Controls.Add(lblAltBaslik);
        pnlMenu.Controls.Add(pnlSecim);
        pnlMenu.Controls.Add(btnAnaEkran);
        pnlMenu.Controls.Add(btnUyeler);
        pnlMenu.Controls.Add(btnGorevler);
        pnlMenu.Controls.Add(btnEtkinlikler);
        pnlMenu.Controls.Add(lblKayitYeri);
        pnlMenu.BackColor = System.Drawing.Color.FromArgb(15, 30, 49);
        pnlMenu.Dock = System.Windows.Forms.DockStyle.Left;
        pnlMenu.Location = new System.Drawing.Point(0, 0);
        pnlMenu.Name = "pnlMenu";
        pnlMenu.Size = new System.Drawing.Size(210, 630);
        // 
        // lblUygulama
        // 
        lblUygulama.AutoSize = true;
        lblUygulama.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
        lblUygulama.ForeColor = System.Drawing.Color.White;
        lblUygulama.Text = "Komite Takip";
        lblUygulama.Location = new System.Drawing.Point(18, 16);
        lblUygulama.Name = "lblUygulama";
        // 
        // lblAltBaslik
        // 
        lblAltBaslik.AutoSize = true;
        lblAltBaslik.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblAltBaslik.ForeColor = System.Drawing.Color.FromArgb(200, 211, 230);
        lblAltBaslik.Text = "Görev ve etkinlik yönetimi";
        lblAltBaslik.Location = new System.Drawing.Point(20, 48);
        lblAltBaslik.Name = "lblAltBaslik";
        // 
        // pnlSecim
        // 
        pnlSecim.BackColor = System.Drawing.Color.FromArgb(217, 231, 255);
        pnlSecim.Location = new System.Drawing.Point(0, 92);
        pnlSecim.Name = "pnlSecim";
        pnlSecim.Size = new System.Drawing.Size(5, 44);
        // 
        // btnAnaEkran
        // 
        btnAnaEkran.FlatAppearance.BorderSize = 0;
        btnAnaEkran.BackColor = System.Drawing.Color.FromArgb(15, 30, 49);
        btnAnaEkran.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnAnaEkran.ForeColor = System.Drawing.Color.White;
        btnAnaEkran.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
        btnAnaEkran.Text = "Ana Ekran";
        btnAnaEkran.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        btnAnaEkran.UseVisualStyleBackColor = false;
        btnAnaEkran.Location = new System.Drawing.Point(5, 92);
        btnAnaEkran.Name = "btnAnaEkran";
        btnAnaEkran.Size = new System.Drawing.Size(205, 44);
        btnAnaEkran.TabIndex = 0;
        btnAnaEkran.Click += BtnAnaEkran_Click;
        // 
        // btnUyeler
        // 
        btnUyeler.FlatAppearance.BorderSize = 0;
        btnUyeler.BackColor = System.Drawing.Color.FromArgb(15, 30, 49);
        btnUyeler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnUyeler.ForeColor = System.Drawing.Color.White;
        btnUyeler.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
        btnUyeler.Text = "Üyeler ve Komiteler";
        btnUyeler.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        btnUyeler.UseVisualStyleBackColor = false;
        btnUyeler.Location = new System.Drawing.Point(5, 140);
        btnUyeler.Name = "btnUyeler";
        btnUyeler.Size = new System.Drawing.Size(205, 44);
        btnUyeler.TabIndex = 1;
        btnUyeler.Click += BtnUyeler_Click;
        // 
        // btnGorevler
        // 
        btnGorevler.FlatAppearance.BorderSize = 0;
        btnGorevler.BackColor = System.Drawing.Color.FromArgb(15, 30, 49);
        btnGorevler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnGorevler.ForeColor = System.Drawing.Color.White;
        btnGorevler.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
        btnGorevler.Text = "Görevler";
        btnGorevler.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        btnGorevler.UseVisualStyleBackColor = false;
        btnGorevler.Location = new System.Drawing.Point(5, 188);
        btnGorevler.Name = "btnGorevler";
        btnGorevler.Size = new System.Drawing.Size(205, 44);
        btnGorevler.TabIndex = 2;
        btnGorevler.Click += BtnGorevler_Click;
        // 
        // btnEtkinlikler
        // 
        btnEtkinlikler.FlatAppearance.BorderSize = 0;
        btnEtkinlikler.BackColor = System.Drawing.Color.FromArgb(15, 30, 49);
        btnEtkinlikler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        btnEtkinlikler.ForeColor = System.Drawing.Color.White;
        btnEtkinlikler.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
        btnEtkinlikler.Text = "Etkinlikler ve Puanlar";
        btnEtkinlikler.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        btnEtkinlikler.UseVisualStyleBackColor = false;
        btnEtkinlikler.Location = new System.Drawing.Point(5, 236);
        btnEtkinlikler.Name = "btnEtkinlikler";
        btnEtkinlikler.Size = new System.Drawing.Size(205, 44);
        btnEtkinlikler.TabIndex = 3;
        btnEtkinlikler.Click += BtnEtkinlikler_Click;
        // 
        // lblKayitYeri
        // 
        lblKayitYeri.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
        lblKayitYeri.AutoSize = false;
        lblKayitYeri.Font = new System.Drawing.Font("Segoe UI", 8.5F);
        lblKayitYeri.ForeColor = System.Drawing.Color.FromArgb(200, 211, 230);
        lblKayitYeri.Text = "Kayıt yeri:";
        lblKayitYeri.Location = new System.Drawing.Point(18, 568);
        lblKayitYeri.Name = "lblKayitYeri";
        lblKayitYeri.Size = new System.Drawing.Size(180, 48);
        // 
        // AnaForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        BackColor = System.Drawing.Color.FromArgb(246, 247, 251);
        ClientSize = new System.Drawing.Size(1180, 630);
        Controls.Add(pnlIcerik);
        Controls.Add(pnlUst);
        Controls.Add(pnlMenu);
        Font = new System.Drawing.Font("Segoe UI", 10F);
        ForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        MinimumSize = new System.Drawing.Size(1000, 600);
        Name = "AnaForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "Topluluk Komite Görev ve Etkinlik Takip Sistemi";
        WindowState = System.Windows.Forms.FormWindowState.Maximized;
        pnlUst.ResumeLayout(false);
        pnlUst.PerformLayout();
        pnlMenu.ResumeLayout(false);
        pnlMenu.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Panel pnlIcerik;
    private System.Windows.Forms.Panel pnlUst;
    private System.Windows.Forms.Label lblBaslik;
    private System.Windows.Forms.Panel pnlMenu;
    private System.Windows.Forms.Label lblUygulama;
    private System.Windows.Forms.Label lblAltBaslik;
    private System.Windows.Forms.Panel pnlSecim;
    private System.Windows.Forms.Button btnAnaEkran;
    private System.Windows.Forms.Button btnUyeler;
    private System.Windows.Forms.Button btnGorevler;
    private System.Windows.Forms.Button btnEtkinlikler;
    private System.Windows.Forms.Label lblKayitYeri;
}
