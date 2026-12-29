using System;
using System.Drawing;
using System.Windows.Forms;
using KomiteTakip.BLL;

namespace KomiteTakip.UI;

public partial class AnaForm : Form
{
    private readonly Color _normalRenk = Color.FromArgb(15, 30, 49);
    private readonly Color _seciliRenk = Color.FromArgb(1, 80, 225);

    // Tek servis nesnesi burada oluşur, diğer ekranlara kurucuyla verilir.
    private readonly Servisler _servis = new();
    private Form? _acikEkran;

    public AnaForm()
    {
        InitializeComponent();
        lblKayitYeri.Text = "Kayıt yeri: " + _servis.KayitYeri;
        AnaEkraniAc();
    }

    private void AnaEkraniAc()
    {
        try
        {
            EkraniAc(new AnaEkranFormu(_servis), btnAnaEkran);
        }
        catch (Exception hata)
        {
            MessageBox.Show(Servisler.HataAciklamasi(hata));
        }
    }

    private void BtnAnaEkran_Click(object? sender, EventArgs e)
    {
        AnaEkraniAc();
    }

    private void BtnUyeler_Click(object? sender, EventArgs e)
    {
        try
        {
            EkraniAc(new UyeFormu(_servis), btnUyeler);
        }
        catch (Exception hata)
        {
            MessageBox.Show(Servisler.HataAciklamasi(hata));
        }
    }

    private void BtnGorevler_Click(object? sender, EventArgs e)
    {
        try
        {
            EkraniAc(new GorevFormu(_servis), btnGorevler);
        }
        catch (Exception hata)
        {
            MessageBox.Show(Servisler.HataAciklamasi(hata));
        }
    }

    private void BtnEtkinlikler_Click(object? sender, EventArgs e)
    {
        try
        {
            EkraniAc(new EtkinlikFormu(_servis), btnEtkinlikler);
        }
        catch (Exception hata)
        {
            MessageBox.Show(Servisler.HataAciklamasi(hata));
        }
    }

    // Ekranı ayrı pencere olarak değil, sağdaki panelin içinde açar.
    private void EkraniAc(Form ekran, Button secilen)
    {
        if (_acikEkran != null)
            _acikEkran.Close();

        ekran.TopLevel = false; // Ayrı pencere olmasın, panelin içine girebilsin.
        ekran.FormBorderStyle = FormBorderStyle.None;
        ekran.Dock = DockStyle.Fill;
        pnlIcerik.Controls.Add(ekran);
        ekran.Show();
        _acikEkran = ekran;

        // Üst başlığı ve menüde seçili düğmeyi günceller.
        lblBaslik.Text = secilen.Text;
        btnAnaEkran.BackColor = _normalRenk;
        btnUyeler.BackColor = _normalRenk;
        btnGorevler.BackColor = _normalRenk;
        btnEtkinlikler.BackColor = _normalRenk;
        secilen.BackColor = _seciliRenk;
        pnlSecim.Top = secilen.Top;
    }
}
