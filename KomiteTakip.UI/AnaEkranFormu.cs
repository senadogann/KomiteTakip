using System;
using System.Windows.Forms;
using KomiteTakip.BLL;
using KomiteTakip.Entities;

namespace KomiteTakip.UI;

public partial class AnaEkranFormu : Form
{
    private readonly Servisler _servis;

    public AnaEkranFormu(Servisler servis)
    {
        InitializeComponent();
        _servis = servis;
        GecikenleriGoster();
        AcikGorevleriGoster();
        lblUyeSayi.Text = $"{_servis.Uye.Ara("", 0, true).Length}";
        lblEtkinlikSayi.Text = $"{_servis.Etkinlik.Ara("", "").Length}";
    }

    private void GecikenleriGoster()
    {
        Gorev[] gecikenler = _servis.Gorev.Filtrele(0, "", true);
        foreach (Gorev gorev in gecikenler)
            dgvGeciken.Rows.Add(gorev.Baslik, gorev.UyeAdi, gorev.KomiteAdi, gorev.SonTarih);

        lblGecikenSayi.Text = $"{gecikenler.Length}";
    }

    private void AcikGorevleriGoster()
    {
        int toplam = 0;
        Gorev[] tumGorevler = _servis.Gorev.Filtrele(0, "", false);
        foreach (Uye uye in _servis.Uye.AktifleriListele())
        {
            int acik = _servis.Gorev.ListedenSay(tumGorevler, uye);
            dgvYuk.Rows.Add(uye.AdSoyad, uye.KomiteAdi, acik);
            toplam = toplam + acik;
        }

        lblAcikSayi.Text = $"{toplam}";
    }
}
