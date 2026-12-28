using System;
using System.Collections.Generic;
using KomiteTakip.Entities;
using KomiteTakip.Entities.Depolar;

namespace KomiteTakip.BLL;

public class UyeServisi
{
    private readonly IUyeDeposu uyeler;
    private readonly IKomiteDeposu komiteler;
    private readonly IGorevDeposu gorevler;

    public UyeServisi(IUyeDeposu uyeler, IKomiteDeposu komiteler, IGorevDeposu gorevler)
    {
        this.uyeler = uyeler;
        this.komiteler = komiteler;
        this.gorevler = gorevler;
    }

    public List<Komite> KomiteleriListele() => komiteler.Listele();

    public IslemSonucu KomiteEkle(string ad)
    {
        try
        {
            var yeni = new Komite(0, ad);
            foreach (Komite komite in komiteler.Listele())
            {
                if (Metin.Ayni(komite.Ad, yeni.Ad))
                    return IslemSonucu.Ret("Bu adda bir komite zaten var.");
            }

            komiteler.Ekle(yeni);
            return IslemSonucu.Tamam($"{yeni.Ad} komitesi eklendi.");
        }
        catch (ArgumentException hata)
        {
            return IslemSonucu.Ret(hata.Message);
        }
    }

    /// <summary>Ada veya numaraya göre arar. komiteId 0 ise bütün komiteler gelir.</summary>
    public List<Uye> Ara(string aranan, int komiteId, bool pasiflerDahil)
    {
        var sonuc = new List<Uye>();
        foreach (Uye uye in uyeler.Listele())
        {
            if (!pasiflerDahil && !uye.Aktif) continue;
            if (komiteId != 0 && uye.Komite.Id != komiteId) continue;
            if (!Metin.Iceriyor(uye.AdSoyad, aranan) && !Metin.Iceriyor(uye.OgrenciNo, aranan)) continue;
            sonuc.Add(uye);
        }
        return sonuc;
    }

    public List<Uye> AktifleriListele() => Ara("", 0, false);

    public IslemSonucu Ekle(string adSoyad, string ogrenciNo, Komite? komite)
    {
        try
        {
            var yeni = new Uye(0, adSoyad, ogrenciNo, komite!);
            foreach (Uye uye in uyeler.Listele())
            {
                if (uye.OgrenciNo == yeni.OgrenciNo)
                    return IslemSonucu.Ret("Bu öğrenci numarasıyla kayıtlı bir üye var.");
            }

            uyeler.Ekle(yeni);
            return IslemSonucu.Tamam($"{yeni.AdSoyad} eklendi.");
        }
        catch (ArgumentException hata)
        {
            return IslemSonucu.Ret(hata.Message);
        }
    }

    public IslemSonucu Guncelle(int uyeId, string adSoyad, Komite? komite)
    {
        Uye? uye = uyeler.Bul(uyeId);
        if (uye == null) return IslemSonucu.Ret("Önce listeden bir üye seçin.");

        try
        {
            uye.BilgileriGuncelle(adSoyad, komite!);
            uyeler.Guncelle(uye);
            return IslemSonucu.Tamam("Üye bilgileri güncellendi.");
        }
        catch (ArgumentException hata)
        {
            return IslemSonucu.Ret(hata.Message);
        }
    }

    public IslemSonucu PasifeAl(int uyeId)
    {
        Uye? uye = uyeler.Bul(uyeId);
        if (uye == null) return IslemSonucu.Ret("Önce listeden bir üye seçin.");

        // Açık görevi olan üye pasife alınırsa o görevler sahipsiz kalır.
        foreach (Gorev gorev in gorevler.Listele())
        {
            if (gorev.Acik && gorev.AtananUye.Id == uyeId)
                return IslemSonucu.Ret("Açık görevi olan üye pasife alınamaz.");
        }

        if (!uye.PasifeAl()) return IslemSonucu.Ret("Üye zaten pasif.");
        uyeler.Guncelle(uye);
        return IslemSonucu.Tamam($"{uye.AdSoyad} pasife alındı.");
    }

    public IslemSonucu AktifEt(int uyeId)
    {
        Uye? uye = uyeler.Bul(uyeId);
        if (uye == null) return IslemSonucu.Ret("Önce listeden bir üye seçin.");
        if (!uye.AktifEt()) return IslemSonucu.Ret("Üye zaten aktif.");

        uyeler.Guncelle(uye);
        return IslemSonucu.Tamam($"{uye.AdSoyad} yeniden aktif.");
    }
}
