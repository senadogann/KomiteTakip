using System;
using System.Collections.Generic;
using KomiteTakip.Entities;
using KomiteTakip.Entities.Depolar;

namespace KomiteTakip.BLL;

public class GorevServisi
{
    // KURAL 1: Bir üyenin aynı anda en fazla bu kadar açık görevi olabilir.
    public const int EnFazlaAcikGorev = 3;

    private readonly IGorevDeposu _gorevler;

    public GorevServisi(IGorevDeposu gorevler)
    {
        _gorevler = gorevler;
    }

    public IslemSonucu Ata(string baslik, Uye uye, Etkinlik etkinlik, DateTime sonTarih)
    {
        if (!uye.Aktif)
            return new IslemSonucu(false, "Pasif üyeye görev verilemez.");
        if (etkinlik.Tamamlandi)
            return new IslemSonucu(false, "Tamamlanmış etkinliğe görev eklenemez.");
        if (sonTarih.Date < DateTime.Today)
            return new IslemSonucu(false, "Son tarih geçmiş bir gün olamaz.");

        // KURAL 1
        int acik = AcikGorevSayisi(uye);
        if (acik >= EnFazlaAcikGorev)
            return new IslemSonucu(false, $"{uye.AdSoyad} üyesinin {acik} açık görevi var. Yeni görev verilemez.");

        try
        {
            _gorevler.Ekle(new Gorev(0, baslik, uye, etkinlik, sonTarih, GorevDurumu.Atandi));
            return new IslemSonucu(true, $"Görev {uye.AdSoyad} üyesine atandı. Açık görev: {acik + 1}/{EnFazlaAcikGorev}");
        }
        catch (ArgumentException hata)
        {
            return new IslemSonucu(false, hata.Message);
        }
    }

    public IslemSonucu Guncelle(Gorev gorev, string baslik, DateTime sonTarih)
    {
        if (!gorev.Acik)
            return new IslemSonucu(false, "Tamamlanmış görev değiştirilemez.");

        try
        {
            gorev.BilgileriGuncelle(baslik, sonTarih);
            _gorevler.Guncelle(gorev);
            return new IslemSonucu(true, "Görev güncellendi.");
        }
        catch (ArgumentException hata)
        {
            return new IslemSonucu(false, hata.Message);
        }
    }

    public IslemSonucu Baslat(Gorev gorev)
    {
        if (!gorev.Baslat())
            return new IslemSonucu(false, "Sadece Atandı durumundaki görev başlatılabilir.");

        _gorevler.Guncelle(gorev);
        return new IslemSonucu(true, "Görev başladı.");
    }

    public IslemSonucu Tamamla(Gorev gorev)
    {
        // KURAL 2'yi Gorev sınıfı uygular. Servis sonucu mesaja çevirir.
        if (!gorev.Tamamla())
            return new IslemSonucu(false, "Sadece Devam ediyor durumundaki görev tamamlanabilir.");

        _gorevler.Guncelle(gorev);
        return new IslemSonucu(true, "Görev tamamlandı.");
    }

    public IslemSonucu Sil(Gorev gorev)
    {
        if (gorev.Durum != GorevDurumu.Atandi)
            return new IslemSonucu(false, "Sadece başlamamış görev silinebilir.");

        _gorevler.Sil(gorev);
        return new IslemSonucu(true, "Görev silindi.");
    }

    // komiteId 0 ise bütün komiteler, durum "" ise bütün durumlar gelir.
    public Gorev[] Filtrele(int komiteId, string durum, bool sadeceGecikenler)
    {
        var sonuc = new List<Gorev>();
        foreach (Gorev gorev in _gorevler.Listele())
        {
            bool komiteUygun = komiteId == 0 || gorev.AtananUye.Komite.Id == komiteId;
            bool durumUygun = durum == "" || gorev.DurumMetni == durum;
            bool gecikmeUygun = !sadeceGecikenler || gorev.GeciktiMi(DateTime.Today);

            if (komiteUygun && durumUygun && gecikmeUygun)
                sonuc.Add(gorev);
        }
        return sonuc.ToArray();
    }

    public int AcikGorevSayisi(Uye uye)
    {
        return ListedenSay(_gorevler.Listele(), uye);
    }

    // Ekranda bütün üyeler gösterilirken görevler bir kez okunur, sonra bu listeden sayılır.
    public int ListedenSay(Gorev[] gorevler, Uye uye)
    {
        int sayi = 0;
        foreach (Gorev gorev in gorevler)
        {
            if (gorev.Acik && gorev.AtananUye.Id == uye.Id)
                sayi++;
        }
        return sayi;
    }
}
