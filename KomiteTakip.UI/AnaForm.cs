using System;
using System.Windows.Forms;
using KomiteTakip.BLL;
using KomiteTakip.Entities;

namespace KomiteTakip.UI;

public partial class AnaForm : Form
{
    // Tek servis nesnesi burada oluşur, diğer formlara kurucuyla verilir.
    private readonly Servisler _servis = new();

    public AnaForm()
    {
        InitializeComponent();
        Yenile();
    }

    private void BtnUyeler_Click(object? sender, EventArgs e)
    {
        try
        {
            using var pencere = new UyeFormu(_servis);
            pencere.ShowDialog(this);
            Yenile();
        }
        catch (Exception hata)
        {
            lblMesaj.Text = Servisler.HataAciklamasi(hata);
        }
    }

    private void BtnGorevler_Click(object? sender, EventArgs e)
    {
        try
        {
            using var pencere = new GorevFormu(_servis);
            pencere.ShowDialog(this);
            Yenile();
        }
        catch (Exception hata)
        {
            lblMesaj.Text = Servisler.HataAciklamasi(hata);
        }
    }

    private void BtnEtkinlikler_Click(object? sender, EventArgs e)
    {
        try
        {
            using var pencere = new EtkinlikFormu(_servis);
            pencere.ShowDialog(this);
            Yenile();
        }
        catch (Exception hata)
        {
            lblMesaj.Text = Servisler.HataAciklamasi(hata);
        }
    }

    private void Yenile()
    {
        try
        {
            dgvGeciken.Rows.Clear();
            foreach (Gorev gorev in _servis.Gorev.Filtrele(0, "", true))
                dgvGeciken.Rows.Add(gorev.Baslik, gorev.UyeAdi, gorev.KomiteAdi, gorev.SonTarih);

            dgvYuk.Rows.Clear();
            foreach (Uye uye in _servis.Uye.AktifleriListele())
                dgvYuk.Rows.Add(uye.AdSoyad, uye.KomiteAdi, _servis.Gorev.AcikGorevSayisi(uye));

            lblMesaj.Text = "Kayıt yeri: " + _servis.KayitYeri;
        }
        catch (Exception hata)
        {
            lblMesaj.Text = Servisler.HataAciklamasi(hata);
        }
    }
}
