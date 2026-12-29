using System;
using System.Windows.Forms;
using KomiteTakip.BLL;
using KomiteTakip.Entities;

namespace KomiteTakip.UI;

public partial class UyeFormu : Form
{
    private readonly Servisler _servis;

    public UyeFormu(Servisler servis)
    {
        InitializeComponent();
        _servis = servis;
        dgvUyeler.AutoGenerateColumns = false; // Sadece tasarımdaki sütunlar görünsün.
        cmbKomite.DisplayMember = nameof(Komite.Ad);
        cmbKomiteFiltre.DisplayMember = nameof(Komite.Ad);
        KomiteleriDoldur();
        ListeyiYenile();
    }

    private void KomiteleriDoldur()
    {
        cmbKomite.Items.Clear();
        cmbKomiteFiltre.Items.Clear();
        cmbKomiteFiltre.Items.Add(new Komite(0, "Tüm komiteler"));
        foreach (Komite komite in _servis.Uye.KomiteleriListele())
        {
            cmbKomite.Items.Add(komite);
            cmbKomiteFiltre.Items.Add(komite);
        }
        cmbKomiteFiltre.SelectedIndex = 0;
    }

    private void ListeyiYenile()
    {
        int komiteId = 0;
        if (cmbKomiteFiltre.SelectedItem is Komite komite)
            komiteId = komite.Id;

        dgvUyeler.DataSource = _servis.Uye.Ara(txtAra.Text, komiteId, chkPasifler.Checked);
        // Liste yenilenince ilk satır kendiliğinden seçili kalmasın.
        dgvUyeler.ClearSelection();
        dgvUyeler.CurrentCell = null;
    }

    private Uye? SeciliUye()
    {
        if (dgvUyeler.SelectedRows.Count != 1)
            return null;

        return dgvUyeler.SelectedRows[0].DataBoundItem as Uye;
    }

    private void BtnEkle_Click(object? sender, EventArgs e)
    {
        if (cmbKomite.SelectedItem is not Komite komite)
        {
            lblMesaj.Text = "Önce bir komite seçin.";
            return;
        }

        try
        {
            SonucuGoster(_servis.Uye.Ekle(txtAdSoyad.Text, txtOgrenciNo.Text, komite));
        }
        catch (Exception hata)
        {
            lblMesaj.Text = Servisler.HataAciklamasi(hata);
        }
    }

    private void BtnGuncelle_Click(object? sender, EventArgs e)
    {
        Uye? secili = SeciliUye();
        if (secili is null || cmbKomite.SelectedItem is not Komite komite)
        {
            lblMesaj.Text = "Önce listeden bir üye seçin.";
            return;
        }

        try
        {
            SonucuGoster(_servis.Uye.Guncelle(secili, txtAdSoyad.Text, komite));
        }
        catch (Exception hata)
        {
            lblMesaj.Text = Servisler.HataAciklamasi(hata);
        }
    }

    private void BtnPasif_Click(object? sender, EventArgs e)
    {
        Uye? secili = SeciliUye();
        if (secili is null)
        {
            lblMesaj.Text = "Önce listeden bir üye seçin.";
            return;
        }

        try
        {
            SonucuGoster(_servis.Uye.PasifeAl(secili));
        }
        catch (Exception hata)
        {
            lblMesaj.Text = Servisler.HataAciklamasi(hata);
        }
    }

    private void BtnAktif_Click(object? sender, EventArgs e)
    {
        Uye? secili = SeciliUye();
        if (secili is null)
        {
            lblMesaj.Text = "Önce listeden bir üye seçin.";
            return;
        }

        try
        {
            SonucuGoster(_servis.Uye.AktifEt(secili));
        }
        catch (Exception hata)
        {
            lblMesaj.Text = Servisler.HataAciklamasi(hata);
        }
    }

    private void BtnKomiteEkle_Click(object? sender, EventArgs e)
    {
        try
        {
            IslemSonucu sonuc = _servis.Uye.KomiteEkle(txtYeniKomite.Text);
            if (sonuc.Basarili)
            {
                txtYeniKomite.Clear();
                KomiteleriDoldur();
            }
            lblMesaj.Text = sonuc.Mesaj;
        }
        catch (Exception hata)
        {
            lblMesaj.Text = Servisler.HataAciklamasi(hata);
        }
    }

    private void BtnTemizle_Click(object? sender, EventArgs e)
    {
        dgvUyeler.ClearSelection();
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
        Uye? secili = SeciliUye();
        if (secili is null)
        {
            AlanlariTemizle();
            return;
        }

        txtAdSoyad.Text = secili.AdSoyad;
        txtOgrenciNo.Text = secili.OgrenciNo;
        txtOgrenciNo.ReadOnly = true; // Öğrenci numarası sonradan değişmez.
        for (int i = 0; i < cmbKomite.Items.Count; i++)
        {
            if (cmbKomite.Items[i] is Komite komite && komite.Id == secili.Komite.Id)
                cmbKomite.SelectedIndex = i;
        }
    }

    private void AlanlariTemizle()
    {
        txtAdSoyad.Clear();
        txtOgrenciNo.Clear();
        txtOgrenciNo.ReadOnly = false;
        cmbKomite.SelectedIndex = -1;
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
