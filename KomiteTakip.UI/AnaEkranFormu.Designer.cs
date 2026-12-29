namespace KomiteTakip.UI;

partial class AnaEkranFormu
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
        tblKartlar = new System.Windows.Forms.TableLayoutPanel();
        pnlUye = new System.Windows.Forms.Panel();
        lblUyeSayi = new System.Windows.Forms.Label();
        lblUyeYazi = new System.Windows.Forms.Label();
        pnlUyeRenk = new System.Windows.Forms.Panel();
        pnlAcik = new System.Windows.Forms.Panel();
        lblAcikSayi = new System.Windows.Forms.Label();
        lblAcikYazi = new System.Windows.Forms.Label();
        pnlAcikRenk = new System.Windows.Forms.Panel();
        pnlGeciken = new System.Windows.Forms.Panel();
        lblGecikenSayi = new System.Windows.Forms.Label();
        lblGecikenYazi = new System.Windows.Forms.Label();
        pnlGecikenRenk = new System.Windows.Forms.Panel();
        pnlEtkinlik = new System.Windows.Forms.Panel();
        lblEtkinlikSayi = new System.Windows.Forms.Label();
        lblEtkinlikYazi = new System.Windows.Forms.Label();
        pnlEtkinlikRenk = new System.Windows.Forms.Panel();
        tblTablolar = new System.Windows.Forms.TableLayoutPanel();
        pnlSol = new System.Windows.Forms.Panel();
        colGecikenBaslik = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colGecikenUye = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colGecikenKomite = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colGecikenTarih = new System.Windows.Forms.DataGridViewTextBoxColumn();
        dgvGeciken = new System.Windows.Forms.DataGridView();
        lblSolBaslik = new System.Windows.Forms.Label();
        pnlSag = new System.Windows.Forms.Panel();
        colYukUye = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colYukKomite = new System.Windows.Forms.DataGridViewTextBoxColumn();
        colYukAcik = new System.Windows.Forms.DataGridViewTextBoxColumn();
        dgvYuk = new System.Windows.Forms.DataGridView();
        lblSagBaslik = new System.Windows.Forms.Label();
        tblKartlar.SuspendLayout();
        pnlUye.SuspendLayout();
        pnlAcik.SuspendLayout();
        pnlGeciken.SuspendLayout();
        pnlEtkinlik.SuspendLayout();
        tblTablolar.SuspendLayout();
        pnlSol.SuspendLayout();
        pnlSag.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvGeciken).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dgvYuk).BeginInit();
        SuspendLayout();
        // 
        // tblKartlar
        // 
        tblKartlar.ColumnCount = 4;
        tblKartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        tblKartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        tblKartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        tblKartlar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
        tblKartlar.Controls.Add(pnlUye, 0, 0);
        tblKartlar.Controls.Add(pnlAcik, 1, 0);
        tblKartlar.Controls.Add(pnlGeciken, 2, 0);
        tblKartlar.Controls.Add(pnlEtkinlik, 3, 0);
        tblKartlar.RowCount = 1;
        tblKartlar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        tblKartlar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        tblKartlar.Location = new System.Drawing.Point(14, 14);
        tblKartlar.Name = "tblKartlar";
        tblKartlar.Size = new System.Drawing.Size(942, 112);
        // 
        // pnlUye
        // 
        pnlUye.Controls.Add(lblUyeSayi);
        pnlUye.Controls.Add(lblUyeYazi);
        pnlUye.Controls.Add(pnlUyeRenk);
        pnlUye.BackColor = System.Drawing.Color.White;
        pnlUye.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlUye.Margin = new System.Windows.Forms.Padding(6);
        pnlUye.Name = "pnlUye";
        pnlUye.Size = new System.Drawing.Size(223, 100);
        // 
        // lblUyeSayi
        // 
        lblUyeSayi.AutoSize = true;
        lblUyeSayi.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
        lblUyeSayi.ForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        lblUyeSayi.Text = "0";
        lblUyeSayi.Location = new System.Drawing.Point(20, 10);
        lblUyeSayi.Name = "lblUyeSayi";
        // 
        // lblUyeYazi
        // 
        lblUyeYazi.AutoSize = true;
        lblUyeYazi.Font = new System.Drawing.Font("Segoe UI", 10F);
        lblUyeYazi.ForeColor = System.Drawing.Color.FromArgb(91, 103, 122);
        lblUyeYazi.Text = "Toplam üye";
        lblUyeYazi.Location = new System.Drawing.Point(22, 62);
        lblUyeYazi.Name = "lblUyeYazi";
        // 
        // pnlUyeRenk
        // 
        pnlUyeRenk.BackColor = System.Drawing.Color.FromArgb(1, 80, 225);
        pnlUyeRenk.Dock = System.Windows.Forms.DockStyle.Left;
        pnlUyeRenk.Location = new System.Drawing.Point(0, 0);
        pnlUyeRenk.Name = "pnlUyeRenk";
        pnlUyeRenk.Size = new System.Drawing.Size(6, 100);
        // 
        // pnlAcik
        // 
        pnlAcik.Controls.Add(lblAcikSayi);
        pnlAcik.Controls.Add(lblAcikYazi);
        pnlAcik.Controls.Add(pnlAcikRenk);
        pnlAcik.BackColor = System.Drawing.Color.White;
        pnlAcik.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlAcik.Margin = new System.Windows.Forms.Padding(6);
        pnlAcik.Name = "pnlAcik";
        pnlAcik.Size = new System.Drawing.Size(223, 100);
        // 
        // lblAcikSayi
        // 
        lblAcikSayi.AutoSize = true;
        lblAcikSayi.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
        lblAcikSayi.ForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        lblAcikSayi.Text = "0";
        lblAcikSayi.Location = new System.Drawing.Point(20, 10);
        lblAcikSayi.Name = "lblAcikSayi";
        // 
        // lblAcikYazi
        // 
        lblAcikYazi.AutoSize = true;
        lblAcikYazi.Font = new System.Drawing.Font("Segoe UI", 10F);
        lblAcikYazi.ForeColor = System.Drawing.Color.FromArgb(91, 103, 122);
        lblAcikYazi.Text = "Açık görev";
        lblAcikYazi.Location = new System.Drawing.Point(22, 62);
        lblAcikYazi.Name = "lblAcikYazi";
        // 
        // pnlAcikRenk
        // 
        pnlAcikRenk.BackColor = System.Drawing.Color.FromArgb(103, 150, 237);
        pnlAcikRenk.Dock = System.Windows.Forms.DockStyle.Left;
        pnlAcikRenk.Location = new System.Drawing.Point(0, 0);
        pnlAcikRenk.Name = "pnlAcikRenk";
        pnlAcikRenk.Size = new System.Drawing.Size(6, 100);
        // 
        // pnlGeciken
        // 
        pnlGeciken.Controls.Add(lblGecikenSayi);
        pnlGeciken.Controls.Add(lblGecikenYazi);
        pnlGeciken.Controls.Add(pnlGecikenRenk);
        pnlGeciken.BackColor = System.Drawing.Color.White;
        pnlGeciken.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlGeciken.Margin = new System.Windows.Forms.Padding(6);
        pnlGeciken.Name = "pnlGeciken";
        pnlGeciken.Size = new System.Drawing.Size(223, 100);
        // 
        // lblGecikenSayi
        // 
        lblGecikenSayi.AutoSize = true;
        lblGecikenSayi.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
        lblGecikenSayi.ForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        lblGecikenSayi.Text = "0";
        lblGecikenSayi.Location = new System.Drawing.Point(20, 10);
        lblGecikenSayi.Name = "lblGecikenSayi";
        // 
        // lblGecikenYazi
        // 
        lblGecikenYazi.AutoSize = true;
        lblGecikenYazi.Font = new System.Drawing.Font("Segoe UI", 10F);
        lblGecikenYazi.ForeColor = System.Drawing.Color.FromArgb(91, 103, 122);
        lblGecikenYazi.Text = "Geciken görev";
        lblGecikenYazi.Location = new System.Drawing.Point(22, 62);
        lblGecikenYazi.Name = "lblGecikenYazi";
        // 
        // pnlGecikenRenk
        // 
        pnlGecikenRenk.BackColor = System.Drawing.Color.FromArgb(15, 30, 49);
        pnlGecikenRenk.Dock = System.Windows.Forms.DockStyle.Left;
        pnlGecikenRenk.Location = new System.Drawing.Point(0, 0);
        pnlGecikenRenk.Name = "pnlGecikenRenk";
        pnlGecikenRenk.Size = new System.Drawing.Size(6, 100);
        // 
        // pnlEtkinlik
        // 
        pnlEtkinlik.Controls.Add(lblEtkinlikSayi);
        pnlEtkinlik.Controls.Add(lblEtkinlikYazi);
        pnlEtkinlik.Controls.Add(pnlEtkinlikRenk);
        pnlEtkinlik.BackColor = System.Drawing.Color.White;
        pnlEtkinlik.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlEtkinlik.Margin = new System.Windows.Forms.Padding(6);
        pnlEtkinlik.Name = "pnlEtkinlik";
        pnlEtkinlik.Size = new System.Drawing.Size(223, 100);
        // 
        // lblEtkinlikSayi
        // 
        lblEtkinlikSayi.AutoSize = true;
        lblEtkinlikSayi.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
        lblEtkinlikSayi.ForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        lblEtkinlikSayi.Text = "0";
        lblEtkinlikSayi.Location = new System.Drawing.Point(20, 10);
        lblEtkinlikSayi.Name = "lblEtkinlikSayi";
        // 
        // lblEtkinlikYazi
        // 
        lblEtkinlikYazi.AutoSize = true;
        lblEtkinlikYazi.Font = new System.Drawing.Font("Segoe UI", 10F);
        lblEtkinlikYazi.ForeColor = System.Drawing.Color.FromArgb(91, 103, 122);
        lblEtkinlikYazi.Text = "Etkinlik";
        lblEtkinlikYazi.Location = new System.Drawing.Point(22, 62);
        lblEtkinlikYazi.Name = "lblEtkinlikYazi";
        // 
        // pnlEtkinlikRenk
        // 
        pnlEtkinlikRenk.BackColor = System.Drawing.Color.FromArgb(153, 185, 243);
        pnlEtkinlikRenk.Dock = System.Windows.Forms.DockStyle.Left;
        pnlEtkinlikRenk.Location = new System.Drawing.Point(0, 0);
        pnlEtkinlikRenk.Name = "pnlEtkinlikRenk";
        pnlEtkinlikRenk.Size = new System.Drawing.Size(6, 100);
        // 
        // tblTablolar
        // 
        tblTablolar.ColumnCount = 2;
        tblTablolar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
        tblTablolar.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
        tblTablolar.Controls.Add(pnlSol, 0, 0);
        tblTablolar.Controls.Add(pnlSag, 1, 0);
        tblTablolar.RowCount = 1;
        tblTablolar.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        tblTablolar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
        tblTablolar.Location = new System.Drawing.Point(14, 132);
        tblTablolar.Name = "tblTablolar";
        tblTablolar.Size = new System.Drawing.Size(942, 404);
        // 
        // pnlSol
        // 
        pnlSol.Controls.Add(dgvGeciken);
        pnlSol.Controls.Add(lblSolBaslik);
        pnlSol.BackColor = System.Drawing.Color.White;
        pnlSol.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlSol.Margin = new System.Windows.Forms.Padding(6);
        pnlSol.Padding = new System.Windows.Forms.Padding(16, 8, 16, 16);
        pnlSol.Name = "pnlSol";
        pnlSol.Size = new System.Drawing.Size(460, 392);
        // 
        // dgvGeciken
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
        dgvGeciken.AllowUserToAddRows = false;
        dgvGeciken.AllowUserToDeleteRows = false;
        dgvGeciken.AllowUserToResizeRows = false;
        dgvGeciken.Dock = System.Windows.Forms.DockStyle.Fill;
        dgvGeciken.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        dgvGeciken.BackgroundColor = System.Drawing.Color.White;
        dgvGeciken.BorderStyle = System.Windows.Forms.BorderStyle.None;
        dgvGeciken.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
        dgvGeciken.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
        dgvGeciken.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        dgvGeciken.ColumnHeadersHeight = 34;
        dgvGeciken.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvGeciken.DefaultCellStyle = dataGridViewCellStyle2;
        dgvGeciken.EnableHeadersVisualStyles = false;
        dgvGeciken.GridColor = System.Drawing.Color.FromArgb(224, 230, 242);
        dgvGeciken.MultiSelect = false;
        dgvGeciken.ReadOnly = true;
        dgvGeciken.RowHeadersVisible = false;
        dgvGeciken.RowTemplate.Height = 30;
        dgvGeciken.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        dgvGeciken.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colGecikenBaslik, colGecikenUye, colGecikenKomite, colGecikenTarih });
        dgvGeciken.Name = "dgvGeciken";
        dgvGeciken.TabIndex = 0;
        // 
        // colGecikenBaslik
        // 
        colGecikenBaslik.FillWeight = 150F;
        colGecikenBaslik.HeaderText = "Görev";
        colGecikenBaslik.Name = "colGecikenBaslik";
        colGecikenBaslik.ReadOnly = true;
        // 
        // colGecikenUye
        // 
        colGecikenUye.FillWeight = 110F;
        colGecikenUye.HeaderText = "Üye";
        colGecikenUye.Name = "colGecikenUye";
        colGecikenUye.ReadOnly = true;
        // 
        // colGecikenKomite
        // 
        colGecikenKomite.FillWeight = 100F;
        colGecikenKomite.HeaderText = "Komite";
        colGecikenKomite.Name = "colGecikenKomite";
        colGecikenKomite.ReadOnly = true;
        // 
        // colGecikenTarih
        // 
        dataGridViewCellStyle3.Format = "d";
        colGecikenTarih.DefaultCellStyle = dataGridViewCellStyle3;
        colGecikenTarih.FillWeight = 80F;
        colGecikenTarih.HeaderText = "Son tarih";
        colGecikenTarih.Name = "colGecikenTarih";
        colGecikenTarih.ReadOnly = true;
        // 
        // lblSolBaslik
        // 
        lblSolBaslik.Dock = System.Windows.Forms.DockStyle.Top;
        lblSolBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblSolBaslik.Text = "Geciken görevler";
        lblSolBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        lblSolBaslik.Name = "lblSolBaslik";
        lblSolBaslik.Size = new System.Drawing.Size(428, 36);
        // 
        // pnlSag
        // 
        pnlSag.Controls.Add(dgvYuk);
        pnlSag.Controls.Add(lblSagBaslik);
        pnlSag.BackColor = System.Drawing.Color.White;
        pnlSag.Dock = System.Windows.Forms.DockStyle.Fill;
        pnlSag.Margin = new System.Windows.Forms.Padding(6);
        pnlSag.Padding = new System.Windows.Forms.Padding(16, 8, 16, 16);
        pnlSag.Name = "pnlSag";
        pnlSag.Size = new System.Drawing.Size(460, 392);
        // 
        // dgvYuk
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
        dgvYuk.AllowUserToAddRows = false;
        dgvYuk.AllowUserToDeleteRows = false;
        dgvYuk.AllowUserToResizeRows = false;
        dgvYuk.Dock = System.Windows.Forms.DockStyle.Fill;
        dgvYuk.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        dgvYuk.BackgroundColor = System.Drawing.Color.White;
        dgvYuk.BorderStyle = System.Windows.Forms.BorderStyle.None;
        dgvYuk.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
        dgvYuk.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
        dgvYuk.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
        dgvYuk.ColumnHeadersHeight = 34;
        dgvYuk.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvYuk.DefaultCellStyle = dataGridViewCellStyle5;
        dgvYuk.EnableHeadersVisualStyles = false;
        dgvYuk.GridColor = System.Drawing.Color.FromArgb(224, 230, 242);
        dgvYuk.MultiSelect = false;
        dgvYuk.ReadOnly = true;
        dgvYuk.RowHeadersVisible = false;
        dgvYuk.RowTemplate.Height = 30;
        dgvYuk.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        dgvYuk.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colYukUye, colYukKomite, colYukAcik });
        dgvYuk.Name = "dgvYuk";
        dgvYuk.TabIndex = 1;
        // 
        // colYukUye
        // 
        colYukUye.FillWeight = 130F;
        colYukUye.HeaderText = "Üye";
        colYukUye.Name = "colYukUye";
        colYukUye.ReadOnly = true;
        // 
        // colYukKomite
        // 
        colYukKomite.FillWeight = 110F;
        colYukKomite.HeaderText = "Komite";
        colYukKomite.Name = "colYukKomite";
        colYukKomite.ReadOnly = true;
        // 
        // colYukAcik
        // 
        colYukAcik.FillWeight = 70F;
        colYukAcik.HeaderText = "Açık görev";
        colYukAcik.Name = "colYukAcik";
        colYukAcik.ReadOnly = true;
        // 
        // lblSagBaslik
        // 
        lblSagBaslik.Dock = System.Windows.Forms.DockStyle.Top;
        lblSagBaslik.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
        lblSagBaslik.Text = "Üye başına açık görev";
        lblSagBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        lblSagBaslik.Name = "lblSagBaslik";
        lblSagBaslik.Size = new System.Drawing.Size(428, 36);
        // 
        // AnaEkranFormu
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
        BackColor = System.Drawing.Color.FromArgb(246, 247, 251);
        ClientSize = new System.Drawing.Size(970, 550);
        Controls.Add(tblKartlar);
        Controls.Add(tblTablolar);
        Font = new System.Drawing.Font("Segoe UI", 10F);
        ForeColor = System.Drawing.Color.FromArgb(15, 30, 49);
        AutoScroll = true;
        AutoScrollMinSize = new System.Drawing.Size(760, 540);
        Name = "AnaEkranFormu";
        Text = "Ana ekran";
        tblKartlar.ResumeLayout(false);
        pnlUye.ResumeLayout(false);
        pnlUye.PerformLayout();
        pnlAcik.ResumeLayout(false);
        pnlAcik.PerformLayout();
        pnlGeciken.ResumeLayout(false);
        pnlGeciken.PerformLayout();
        pnlEtkinlik.ResumeLayout(false);
        pnlEtkinlik.PerformLayout();
        tblTablolar.ResumeLayout(false);
        pnlSol.ResumeLayout(false);
        pnlSol.PerformLayout();
        pnlSag.ResumeLayout(false);
        pnlSag.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgvGeciken).EndInit();
        ((System.ComponentModel.ISupportInitialize)dgvYuk).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.TableLayoutPanel tblKartlar;
    private System.Windows.Forms.Panel pnlUye;
    private System.Windows.Forms.Label lblUyeSayi;
    private System.Windows.Forms.Label lblUyeYazi;
    private System.Windows.Forms.Panel pnlUyeRenk;
    private System.Windows.Forms.Panel pnlAcik;
    private System.Windows.Forms.Label lblAcikSayi;
    private System.Windows.Forms.Label lblAcikYazi;
    private System.Windows.Forms.Panel pnlAcikRenk;
    private System.Windows.Forms.Panel pnlGeciken;
    private System.Windows.Forms.Label lblGecikenSayi;
    private System.Windows.Forms.Label lblGecikenYazi;
    private System.Windows.Forms.Panel pnlGecikenRenk;
    private System.Windows.Forms.Panel pnlEtkinlik;
    private System.Windows.Forms.Label lblEtkinlikSayi;
    private System.Windows.Forms.Label lblEtkinlikYazi;
    private System.Windows.Forms.Panel pnlEtkinlikRenk;
    private System.Windows.Forms.TableLayoutPanel tblTablolar;
    private System.Windows.Forms.Panel pnlSol;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGecikenBaslik;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGecikenUye;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGecikenKomite;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGecikenTarih;
    private System.Windows.Forms.DataGridView dgvGeciken;
    private System.Windows.Forms.Label lblSolBaslik;
    private System.Windows.Forms.Panel pnlSag;
    private System.Windows.Forms.DataGridViewTextBoxColumn colYukUye;
    private System.Windows.Forms.DataGridViewTextBoxColumn colYukKomite;
    private System.Windows.Forms.DataGridViewTextBoxColumn colYukAcik;
    private System.Windows.Forms.DataGridView dgvYuk;
    private System.Windows.Forms.Label lblSagBaslik;
}
