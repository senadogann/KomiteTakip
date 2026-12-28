using System;
using System.Collections.Generic;
using KomiteTakip.Entities;
using KomiteTakip.Entities.Depolar;

namespace KomiteTakip.BLL;

public class GorevServisi
{
    /// <summary>KURAL 1: Bir üyenin aynı anda en fazla bu kadar açık görevi olabilir.</summary>
    public const int EnFazlaAcikGorev = 3;

    private readonly IGorevDeposu gorevler;
    private readonly IUyeDeposu uyeler;
    private readonly IEtkinlikDeposu etkinlikler;

    public GorevServisi(IGorevDeposu gorevler, IUyeDeposu uyeler, IEtkinlikDeposu etkinlikler)
    {
        this.gorevler = gorevler;
        this.uyeler = uyeler;
        this.etkinlikler = etkinlikler;
    }

    /// <summary>Yeni görev oluşturup üyeye atar. etkinlikId 0 ise görev etkinliğe bağlı değildir.</summary>
    public IslemSonucu Ata(string baslik, int uyeId, int etkinlikId, DateTime sonTarih)
    {
        Uye? uye = uyeler.Bul(uyeId);
        if (uye == null) return IslemSonucu.Ret("Görevin verileceği üyeyi seçin.");
        if (!uye.Aktif) return IslemSonucu.Ret("Pasif üyeye görev verilemez.");
        if (sonTarih.Date < DateTime.Today) return IslemSonucu.Ret("Son tarih geçmiş bir gün olamaz.");

        Etkinlik? etkinlik = null;
        if (etkinlikId != 0)
        {
            etkinlik = etkinlikler.Bul(etkinlikId);
            if (etkinlik == null) return IslemSonucu.Ret("Etkinlik bulunamadı.");
            if (etkinlik.Tamamlandi) return IslemSonucu.Ret("Tamamlanmış etkinliğe görev eklenemez.");
        }

        // KURAL 1
        int acik = AcikGorevSayisi(uyeId);
        if (acik >= EnFazlaAcikGorev)
            return IslemSonucu.Ret($"{uye.AdSoyad} üyesinin {acik} açık görevi var. Yeni görev verilemez.");

        try
        {
            var gorev = new Gorev(0, baslik, uye, etkinlik, sonTarih);
            gorevler.Ekle(gorev);
            return IslemSonucu.Tamam($"Görev {uye.AdSoyad} üyesine atandı. Açık görev: {acik + 1}/{EnFazlaAcikGorev}");
        }
        catch (ArgumentException hata)
        {
            return IslemSonucu.Ret(hata.Message);
        }
    }

    public IslemSonucu Guncelle(int gorevId, string baslik, DateTime sonTarih)
    {
        Gorev? gorev = gorevler.Bul(gorevId);
        if (gorev == null) return IslemSonucu.Ret("Önce listeden bir görev seçin.");
        if (!gorev.Acik) return IslemSonucu.Ret("Tamamlanmış görev değiştirilemez.");
        if (sonTarih.Date != gorev.SonTarih && sonTarih.Date < DateTime.Today)
            return IslemSonucu.Ret("Son tarih geçmiş bir gün olamaz.");

        try
        {
            gorev.BilgileriGuncelle(baslik, sonTarih);
            gorevler.Guncelle(gorev);
            return IslemSonucu.Tamam("Görev güncellendi.");
        }
        catch (ArgumentException hata)
        {
            return IslemSonucu.Ret(hata.Message);
        }
    }

    public IslemSonucu Baslat(int gorevId)
    {
        Gorev? gorev = gorevler.Bul(gorevId);
        if (gorev == null) return IslemSonucu.Ret("Önce listeden bir görev seçin.");
        if (!gorev.Baslat())
            return IslemSonucu.Ret($"Görev başlatılamaz, şu anki durumu: {gorev.DurumMetni()}.");

        gorevler.Guncelle(gorev);
        return IslemSonucu.Tamam("Görev başladı.");
    }

    public IslemSonucu Tamamla(int gorevId)
    {
        Gorev? gorev = gorevler.Bul(gorevId);
        if (gorev == null) return IslemSonucu.Ret("Önce listeden bir görev seçin.");

        // KURAL 2'yi Gorev sınıfı uygular; servis sonucu anlaşılır mesaja çevirir.
        if (!gorev.Tamamla())
        {
            return gorev.Durum == GorevDurumu.Atandi
                ? IslemSonucu.Ret("Görev önce başlatılmalıdır.")
                : IslemSonucu.Ret("Görev zaten tamamlanmış.");
        }

        gorevler.Guncelle(gorev);
        return IslemSonucu.Tamam("Görev tamamlandı.");
    }

    public IslemSonucu Sil(int gorevId)
    {
        Gorev? gorev = gorevler.Bul(gorevId);
        if (gorev == null) return IslemSonucu.Ret("Önce listeden bir görev seçin.");
        if (gorev.Durum != GorevDurumu.Atandi)
            return IslemSonucu.Ret("Sadece başlamamış görev silinebilir.");

        gorevler.Sil(gorevId);
        return IslemSonucu.Tamam("Görev silindi.");
    }

    /// <summary>0 veya null verilen ölçüt uygulanmaz.</summary>
    public List<Gorev> Filtrele(int komiteId, int uyeId, GorevDurumu? durum, bool sadeceGecikenler)
    {
        var sonuc = new List<Gorev>();
        foreach (Gorev gorev in gorevler.Listele())
        {
            if (komiteId != 0 && gorev.AtananUye.Komite.Id != komiteId) continue;
            if (uyeId != 0 && gorev.AtananUye.Id != uyeId) continue;
            if (durum != null && gorev.Durum != durum) continue;
            if (sadeceGecikenler && !gorev.GeciktiMi(DateTime.Today)) continue;
            sonuc.Add(gorev);
        }
        return sonuc;
    }

    public int AcikGorevSayisi(int uyeId)
    {
        int sayi = 0;
        foreach (Gorev gorev in gorevler.Listele())
        {
            if (gorev.Acik && gorev.AtananUye.Id == uyeId) sayi++;
        }
        return sayi;
    }

    /// <summary>Kime kaç iş verilmiş? Aktif üyeleri açık görev sayısıyla listeler.</summary>
    public List<UyeYuku> IsYuku()
    {
        List<Gorev> tumGorevler = gorevler.Listele();
        var sonuc = new List<UyeYuku>();
        foreach (Uye uye in uyeler.Listele())
        {
            if (!uye.Aktif) continue;

            int sayi = 0;
            foreach (Gorev gorev in tumGorevler)
            {
                if (gorev.Acik && gorev.AtananUye.Id == uye.Id) sayi++;
            }
            sonuc.Add(new UyeYuku(uye, sayi));
        }
        return sonuc;
    }
}
