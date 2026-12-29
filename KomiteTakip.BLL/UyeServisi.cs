using System;
using System.Collections.Generic;
using KomiteTakip.Entities;
using KomiteTakip.Entities.Depolar;

namespace KomiteTakip.BLL;

public class UyeServisi
{
    private readonly IUyeDeposu _uyeler;
    private readonly IKomiteDeposu _komiteler;
    private readonly IGorevDeposu _gorevler;

    public UyeServisi(IUyeDeposu uyeler, IKomiteDeposu komiteler, IGorevDeposu gorevler)
    {
        _uyeler = uyeler;
        _komiteler = komiteler;
        _gorevler = gorevler;
    }

    public Komite[] KomiteleriListele()
    {
        return _komiteler.Listele();
    }

    public IslemSonucu KomiteEkle(string ad)
    {
        foreach (Komite komite in _komiteler.Listele())
        {
            if (string.Equals(komite.Ad, ad.Trim(), StringComparison.OrdinalIgnoreCase))
                return new IslemSonucu(false, "Bu adda bir komite zaten var.");
        }

        try
        {
            _komiteler.Ekle(new Komite(0, ad));
            return new IslemSonucu(true, "Komite eklendi.");
        }
        catch (ArgumentException hata)
        {
            return new IslemSonucu(false, hata.Message);
        }
    }

    // Ada göre arar. komiteId 0 ise bütün komiteler gelir.
    public Uye[] Ara(string aranan, int komiteId, bool pasiflerDahil)
    {
        var sonuc = new List<Uye>();
        foreach (Uye uye in _uyeler.Listele())
        {
            bool adUygun = uye.AdSoyad.ToLower().Contains(aranan.Trim().ToLower());
            bool komiteUygun = komiteId == 0 || uye.Komite.Id == komiteId;
            bool durumUygun = pasiflerDahil || uye.Aktif;

            if (adUygun && komiteUygun && durumUygun)
                sonuc.Add(uye);
        }
        return sonuc.ToArray();
    }

    public Uye[] AktifleriListele()
    {
        return Ara("", 0, false);
    }

    public IslemSonucu Ekle(string adSoyad, string ogrenciNo, Komite komite)
    {
        foreach (Uye uye in _uyeler.Listele())
        {
            if (uye.OgrenciNo == ogrenciNo.Trim())
                return new IslemSonucu(false, "Bu öğrenci numarasıyla kayıtlı bir üye var.");
        }

        try
        {
            _uyeler.Ekle(new Uye(0, adSoyad, ogrenciNo, komite, true));
            return new IslemSonucu(true, "Üye eklendi.");
        }
        catch (ArgumentException hata)
        {
            return new IslemSonucu(false, hata.Message);
        }
    }

    public IslemSonucu Guncelle(Uye uye, string adSoyad, Komite komite)
    {
        try
        {
            uye.BilgileriGuncelle(adSoyad, komite);
            _uyeler.Guncelle(uye);
            return new IslemSonucu(true, "Üye bilgileri güncellendi.");
        }
        catch (ArgumentException hata)
        {
            return new IslemSonucu(false, hata.Message);
        }
    }

    public IslemSonucu PasifeAl(Uye uye)
    {
        // Açık görevi olan üye pasife alınırsa o görevler sahipsiz kalır.
        foreach (Gorev gorev in _gorevler.Listele())
        {
            if (gorev.Acik && gorev.AtananUye.Id == uye.Id)
                return new IslemSonucu(false, "Açık görevi olan üye pasife alınamaz.");
        }

        if (!uye.PasifeAl())
            return new IslemSonucu(false, "Üye zaten pasif.");

        _uyeler.Guncelle(uye);
        return new IslemSonucu(true, $"{uye.AdSoyad} pasife alındı.");
    }

    public IslemSonucu AktifEt(Uye uye)
    {
        if (!uye.AktifEt())
            return new IslemSonucu(false, "Üye zaten aktif.");

        _uyeler.Guncelle(uye);
        return new IslemSonucu(true, $"{uye.AdSoyad} yeniden aktif.");
    }
}
