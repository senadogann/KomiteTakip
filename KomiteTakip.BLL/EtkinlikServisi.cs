using System;
using System.Collections.Generic;
using KomiteTakip.Entities;
using KomiteTakip.Entities.Depolar;

namespace KomiteTakip.BLL;

public class EtkinlikServisi
{
    private readonly IEtkinlikDeposu _etkinlikler;
    private readonly IGeribildirimDeposu _puanlar;
    private readonly IGorevDeposu _gorevler;

    public EtkinlikServisi(IEtkinlikDeposu etkinlikler, IGeribildirimDeposu puanlar, IGorevDeposu gorevler)
    {
        _etkinlikler = etkinlikler;
        _puanlar = puanlar;
        _gorevler = gorevler;
    }

    // durum "" ise planlanan ve tamamlanan etkinlikler birlikte gelir.
    public Etkinlik[] Ara(string aranan, string durum)
    {
        var sonuc = new List<Etkinlik>();
        foreach (Etkinlik etkinlik in _etkinlikler.Listele())
        {
            bool adUygun = etkinlik.Ad.ToLower().Contains(aranan.Trim().ToLower());
            bool durumUygun = durum == "" || etkinlik.DurumMetni == durum;

            if (adUygun && durumUygun)
                sonuc.Add(etkinlik);
        }
        return sonuc.ToArray();
    }
    // tur "" ise bütün türler gelir.
    public Etkinlik[] TureGoreFiltrele(Etkinlik[] etkinlikler, string tur)
    {
        var sonuc = new List<Etkinlik>();
        foreach (Etkinlik etkinlik in etkinlikler)
        {
            if (tur == "" || etkinlik.TurAdi == tur)
                sonuc.Add(etkinlik);
        }
        return sonuc.ToArray();
    }
    public IslemSonucu Ekle(string tur, string ad, DateTime tarih, Komite komite)
    {
        if (tarih.Date < DateTime.Today)
            return new IslemSonucu(false, "Etkinlik geçmiş bir güne planlanamaz.");

        try
        {
            Etkinlik yeni;
            if (tur == "Sosyal")
                yeni = new SosyalEtkinlik(0, ad, tarih, komite, false);
            else
                yeni = new EgitimEtkinligi(0, ad, tarih, komite, false);

            _etkinlikler.Ekle(yeni);
            return new IslemSonucu(true, "Etkinlik planlandı.");
        }
        catch (ArgumentException hata)
        {
            return new IslemSonucu(false, hata.Message);
        }
    }

    public IslemSonucu Guncelle(Etkinlik etkinlik, string ad, DateTime tarih, Komite komite)
    {
        if (etkinlik.Tamamlandi)
            return new IslemSonucu(false, "Tamamlanmış etkinlik değiştirilemez.");

        // KURAL 4, etkinlik öne çekilirken de korunur.
        foreach (Gorev gorev in _gorevler.Listele())
        {
            if (gorev.Etkinlik.Id == etkinlik.Id && gorev.SonTarih > tarih.Date)
                return new IslemSonucu(false, $"{gorev.Baslik} görevinin son tarihi etkinlikten sonra kalıyor.");
        }

        try
        {
            etkinlik.BilgileriGuncelle(ad, tarih, komite);
            _etkinlikler.Guncelle(etkinlik);
            return new IslemSonucu(true, "Etkinlik güncellendi.");
        }
        catch (ArgumentException hata)
        {
            return new IslemSonucu(false, hata.Message);
        }
    }

    public IslemSonucu Tamamla(Etkinlik etkinlik)
    {
        if (etkinlik.Tarih > DateTime.Today)
            return new IslemSonucu(false, "Tarihi gelmemiş etkinlik tamamlanamaz.");
        if (!etkinlik.Tamamla())
            return new IslemSonucu(false, "Etkinlik zaten tamamlanmış.");

        _etkinlikler.Guncelle(etkinlik);
        return new IslemSonucu(true, "Etkinlik tamamlandı. Artık puan verilebilir.");
    }

    public Geribildirim[] PuanlariListele(Etkinlik etkinlik)
    {
        return _puanlar.Listele(etkinlik);
    }

    public IslemSonucu PuanVer(Etkinlik etkinlik, Uye uye, int puan, bool tekrarEdilsin)
    {
        // KURAL 3: Sadece tamamlanmış etkinliğe, üye başına bir kez puan verilir.
        if (!etkinlik.Tamamlandi)
            return new IslemSonucu(false, "Sadece tamamlanmış etkinliğe puan verilebilir.");

        foreach (Geribildirim eski in _puanlar.Listele(etkinlik))
        {
            if (eski.Uye.Id == uye.Id)
                return new IslemSonucu(false, $"{uye.AdSoyad} bu etkinliğe zaten puan vermiş.");
        }

        try
        {
            // Puanın 1-5 aralığını Geribildirim sınıfı kontrol eder.
            _puanlar.Ekle(new Geribildirim(0, etkinlik.Id, uye, puan, tekrarEdilsin));
            return new IslemSonucu(true, "Puan kaydedildi.");
        }
        catch (ArgumentException hata)
        {
            return new IslemSonucu(false, hata.Message);
        }
    }

    public string OneriMetni(Etkinlik etkinlik)
    {
        Geribildirim[] puanlar = _puanlar.Listele(etkinlik);
        if (puanlar.Length == 0)
            return $"{etkinlik.Ad}: Henüz puan yok.";

        // Çok biçimlilik: aynı çağrı, Sosyal ve Eğitim için farklı karar verir.
        string oneri = etkinlik.TekrarOnerilirMi(puanlar)
            ? "Tekrar yapılması önerilir."
            : "Tekrar yapılması önerilmez.";

        double ortalama = Math.Round(etkinlik.OrtalamaPuan(puanlar), 1);
        int isteyen = etkinlik.TekrarIsteyenSayisi(puanlar);
        return $"{etkinlik.Ad}: Ortalama {ortalama}, tekrar isteyen {isteyen}/{puanlar.Length}. {oneri}";
    }
}
