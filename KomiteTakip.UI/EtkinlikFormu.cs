using System;
using System.Windows.Forms;
using KomiteTakip.BLL;
using KomiteTakip.Entities;

namespace KomiteTakip.UI;

public partial class EtkinlikFormu : Form
{
    private readonly Servisler _servis;

    public EtkinlikFormu(Servisler servis)
    {
        InitializeComponent();
        _servis = servis;
        dgvEtkinlikler.AutoGenerateColumns = false; // Sadece tasarımdaki sütunlar görünsün.
        SecenekleriDoldur();
        ListeyiYenile();
    }

    private void SecenekleriDoldur()
    {
        cmbKomite.DisplayMember = nameof(Komite.Ad);
        foreach (Komite komite in _servis.Uye.KomiteleriListele())
            cmbKomite.Items.Add(komite);

        cmbUye.DisplayMember = nameof(Uye.AdSoyad);
        foreach (Uye uye in _servis.Uye.AktifleriListele())
            cmbUye.Items.Add(uye);

        cmbTur.Items.Add("Sosyal");
        cmbTur.Items.Add("Eğitim");
        cmbTur.SelectedIndex = 0;

        cmbDurumFiltre.Items.Add("Tüm durumlar");
        cmbDurumFiltre.Items.Add("Planlandı");
        cmbDurumFiltre.Items.Add("Tamamlandı");
        cmbDurumFiltre.SelectedIndex = 0;
        cmbTurFiltre.Items.Add("Tüm türler");
        cmbTurFiltre.Items.Add("Sosyal");
        cmbTurFiltre.Items.Add("Eğitim");
        cmbTurFiltre.SelectedIndex = 0;
    }

    private void ListeyiYenile()
    {
        string durum = "";
        if (cmbDurumFiltre.SelectedIndex > 0)
            durum = cmbDurumFiltre.Text;

        string tur = "";
        if (cmbTurFiltre.SelectedIndex > 0)
            tur = cmbTurFiltre.Text;

        Etkinlik[] etkinlikler = _servis.Etkinlik.Ara(txtAra.Text, durum);
        dgvEtkinlikler.DataSource = _servis.Etkinlik.TureGoreFiltrele(etkinlikler, tur);
        // Liste yenilenince ilk satır kendiliğinden seçili kalmasın.
        dgvEtkinlikler.ClearSelection();
        dgvEtkinlikler.CurrentCell = null;
    }

    private Etkinlik? SeciliEtkinlik()
    {
        if (dgvEtkinlikler.SelectedRows.Count != 1)
            return null;

        return dgvEtkinlikler.SelectedRows[0].DataBoundItem as Etkinlik;
    }

    private void BtnEkle_Click(object? sender, EventArgs e)
    {
        if (cmbKomite.SelectedItem is not Komite komite)
        {
            lblMesaj.Text = "Önce sorumlu komiteyi seçin.";
            return;
        }

        try
        {
            SonucuGoster(_servis.Etkinlik.Ekle(cmbTur.Text, txtAd.Text, dtpTarih.Value, komite));
        }
        catch (Exception hata)
        {
            lblMesaj.Text = Servisler.HataAciklamasi(hata);
        }
    }

    private void BtnGuncelle_Click(object? sender, EventArgs e)
    {
        Etkinlik? secili = SeciliEtkinlik();
        if (secili is null || cmbKomite.SelectedItem is not Komite komite)
        {
            lblMesaj.Text = "Önce listeden bir etkinlik seçin.";
            return;
        }

        try
        {
            SonucuGoster(_servis.Etkinlik.Guncelle(secili, txtAd.Text, dtpTarih.Value, komite));
        }
        catch (Exception hata)
        {
            lblMesaj.Text = Servisler.HataAciklamasi(hata);
        }
    }

    private void BtnTamamla_Click(object? sender, EventArgs e)
    {
        Etkinlik? secili = SeciliEtkinlik();
        if (secili is null)
        {
            lblMesaj.Text = "Önce listeden bir etkinlik seçin.";
            return;
        }

        try
        {
            SonucuGoster(_servis.Etkinlik.Tamamla(secili));
        }
        catch (Exception hata)
        {
            lblMesaj.Text = Servisler.HataAciklamasi(hata);
        }
    }

    private void BtnPuanVer_Click(object? sender, EventArgs e)
    {
        Etkinlik? secili = SeciliEtkinlik();
        if (secili is null || cmbUye.SelectedItem is not Uye uye)
        {
            lblMesaj.Text = "Önce etkinliği ve puan veren üyeyi seçin.";
            return;
        }

        try
        {
            IslemSonucu sonuc = _servis.Etkinlik.PuanVer(secili, uye, (int)nudPuan.Value, chkTekrar.Checked);
            if (sonuc.Basarili)
                PuanlariGoster(secili);
            lblMesaj.Text = sonuc.Mesaj;
        }
        catch (Exception hata)
        {
            lblMesaj.Text = Servisler.HataAciklamasi(hata);
        }
    }

    private void BtnTemizle_Click(object? sender, EventArgs e)
    {
        dgvEtkinlikler.ClearSelection();
        AlanlariTemizle();
        lblMesaj.Text = "";
    }

    private void FiltreDegisti(object? sender, EventArgs e)
    {
        try
        {
            ListeyiYenile();
        }
        catch (Exception hata)
        {
            lblMesaj.Text = Servisler.HataAciklamasi(hata);
        }
    }

    private void SecimDegisti(object? sender, EventArgs e)
    {
        Etkinlik? secili = SeciliEtkinlik();
        if (secili is null)
        {
            AlanlariTemizle();
            return;
        }

        txtAd.Text = secili.Ad;
        dtpTarih.Value = secili.Tarih;
        cmbTur.SelectedItem = secili.TurAdi;
        cmbTur.Enabled = false; // Etkinliğin türü sonradan değişmez.
        for (int i = 0; i < cmbKomite.Items.Count; i++)
        {
            if (cmbKomite.Items[i] is Komite komite && komite.Id == secili.Komite.Id)
                cmbKomite.SelectedIndex = i;
        }

        try
        {
            PuanlariGoster(secili);
        }
        catch (Exception hata)
        {
            lblMesaj.Text = Servisler.HataAciklamasi(hata);
        }
    }

    private void PuanlariGoster(Etkinlik etkinlik)
    {
        dgvPuanlar.Rows.Clear();
        foreach (Geribildirim puan in _servis.Etkinlik.PuanlariListele(etkinlik))
            dgvPuanlar.Rows.Add(puan.Uye.AdSoyad, puan.Puan, puan.TekrarEdilsin ? "Evet" : "Hayır");

        lblRapor.Text = _servis.Etkinlik.OneriMetni(etkinlik);
    }

    private void AlanlariTemizle()
    {
        txtAd.Clear();
        dtpTarih.Value = DateTime.Today;
        cmbTur.SelectedIndex = 0;
        cmbTur.Enabled = true;
        cmbKomite.SelectedIndex = -1;
        dgvPuanlar.Rows.Clear();
        lblRapor.Text = "Puanları görmek için bir etkinlik seçin.";
    }

    private void SonucuGoster(IslemSonucu sonuc)
    {
        if (sonuc.Basarili)
        {
            ListeyiYenile();
            AlanlariTemizle();
        }
        lblMesaj.Text = sonuc.Mesaj;
    }
}
