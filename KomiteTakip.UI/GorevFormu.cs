using System;
using System.Windows.Forms;
using KomiteTakip.BLL;
using KomiteTakip.Entities;

namespace KomiteTakip.UI;

public partial class GorevFormu : Form
{
    private readonly Servisler _servis;

    public GorevFormu(Servisler servis)
    {
        InitializeComponent();
        _servis = servis;
        dgvGorevler.AutoGenerateColumns = false; // Sadece tasarımdaki sütunlar görünsün.
        SecenekleriDoldur();
        ListeyiYenile();
    }

    private void SecenekleriDoldur()
    {
        cmbUye.DisplayMember = nameof(Uye.AdSoyad);
        foreach (Uye uye in _servis.Uye.AktifleriListele())
            cmbUye.Items.Add(uye);

        cmbEtkinlik.DisplayMember = nameof(Etkinlik.Ad);
        foreach (Etkinlik etkinlik in _servis.Etkinlik.Ara("", "Planlandı"))
            cmbEtkinlik.Items.Add(etkinlik);

        cmbKomiteFiltre.DisplayMember = nameof(Komite.Ad);
        cmbKomiteFiltre.Items.Add(new Komite(0, "Tüm komiteler"));
        foreach (Komite komite in _servis.Uye.KomiteleriListele())
            cmbKomiteFiltre.Items.Add(komite);
        cmbKomiteFiltre.SelectedIndex = 0;

        cmbDurumFiltre.Items.Add("Tüm durumlar");
        cmbDurumFiltre.Items.Add("Atandı");
        cmbDurumFiltre.Items.Add("Devam ediyor");
        cmbDurumFiltre.Items.Add("Tamamlandı");
        cmbDurumFiltre.SelectedIndex = 0;
    }

    private void ListeyiYenile()
    {
        int komiteId = 0;
        if (cmbKomiteFiltre.SelectedItem is Komite komite)
            komiteId = komite.Id;

        string durum = "";
        if (cmbDurumFiltre.SelectedIndex > 0)
            durum = cmbDurumFiltre.Text;

        dgvGorevler.DataSource = _servis.Gorev.Filtrele(komiteId, durum, chkGeciken.Checked);
        // Liste yenilenince ilk satır kendiliğinden seçili kalmasın.
        dgvGorevler.ClearSelection();
        dgvGorevler.CurrentCell = null;

        dgvYuk.Rows.Clear();
        Gorev[] tumGorevler = _servis.Gorev.Filtrele(0, "", false);
        foreach (Uye uye in _servis.Uye.AktifleriListele())
            dgvYuk.Rows.Add(uye.AdSoyad, _servis.Gorev.ListedenSay(tumGorevler, uye));
    }

    private Gorev? SeciliGorev()
    {
        if (dgvGorevler.SelectedRows.Count != 1)
            return null;

        return dgvGorevler.SelectedRows[0].DataBoundItem as Gorev;
    }

    private void BtnAta_Click(object? sender, EventArgs e)
    {
        if (cmbUye.SelectedItem is not Uye uye || cmbEtkinlik.SelectedItem is not Etkinlik etkinlik)
        {
            lblMesaj.Text = "Önce üye ve etkinlik seçin.";
            return;
        }

        try
        {
            SonucuGoster(_servis.Gorev.Ata(txtBaslik.Text, uye, etkinlik, dtpSonTarih.Value));
        }
        catch (Exception hata)
        {
            lblMesaj.Text = Servisler.HataAciklamasi(hata);
        }
    }

    private void BtnGuncelle_Click(object? sender, EventArgs e)
    {
        Gorev? secili = SeciliGorev();
        if (secili is null)
        {
            lblMesaj.Text = "Önce listeden bir görev seçin.";
            return;
        }

        try
        {
            SonucuGoster(_servis.Gorev.Guncelle(secili, txtBaslik.Text, dtpSonTarih.Value));
        }
        catch (Exception hata)
        {
            lblMesaj.Text = Servisler.HataAciklamasi(hata);
        }
    }

    private void BtnBaslat_Click(object? sender, EventArgs e)
    {
        Gorev? secili = SeciliGorev();
        if (secili is null)
        {
            lblMesaj.Text = "Önce listeden bir görev seçin.";
            return;
        }

        try
        {
            SonucuGoster(_servis.Gorev.Baslat(secili));
        }
        catch (Exception hata)
        {
            lblMesaj.Text = Servisler.HataAciklamasi(hata);
        }
    }

    private void BtnTamamla_Click(object? sender, EventArgs e)
    {
        Gorev? secili = SeciliGorev();
        if (secili is null)
        {
            lblMesaj.Text = "Önce listeden bir görev seçin.";
            return;
        }

        try
        {
            SonucuGoster(_servis.Gorev.Tamamla(secili));
        }
        catch (Exception hata)
        {
            lblMesaj.Text = Servisler.HataAciklamasi(hata);
        }
    }

    private void BtnSil_Click(object? sender, EventArgs e)
    {
        Gorev? secili = SeciliGorev();
        if (secili is null)
        {
            lblMesaj.Text = "Önce listeden bir görev seçin.";
            return;
        }

        var cevap = MessageBox.Show(this, secili.Baslik + " silinsin mi?", "Silme onayı",
                                    MessageBoxButtons.YesNo);
        if (cevap != DialogResult.Yes)
        {
            lblMesaj.Text = "Silme iptal edildi. Kayıt değişmedi.";
            return;
        }

        try
        {
            SonucuGoster(_servis.Gorev.Sil(secili));
        }
        catch (Exception hata)
        {
            lblMesaj.Text = Servisler.HataAciklamasi(hata);
        }
    }

    private void BtnTemizle_Click(object? sender, EventArgs e)
    {
        dgvGorevler.ClearSelection();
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
        Gorev? secili = SeciliGorev();
        if (secili is null)
        {
            AlanlariTemizle();
            return;
        }

        // Güncellemede sadece başlık ve son tarih değişebilir.
        txtBaslik.Text = secili.Baslik;
        dtpSonTarih.Value = secili.SonTarih;
    }

    private void AlanlariTemizle()
    {
        txtBaslik.Clear();
        cmbUye.SelectedIndex = -1;
        cmbEtkinlik.SelectedIndex = -1;
        dtpSonTarih.Value = DateTime.Today;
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
