using System;
using System.Collections.Generic;
using KomiteTakip.Entities;
using KomiteTakip.Entities.Depolar;

namespace KomiteTakip.DAL.Bellek;

// Görevleri listede tutar. MySQL olmadan denemek için kullanılır.
public class BellekGorevDeposu : IGorevDeposu
{
    private readonly List<Gorev> _gorevler = new();
    private int _sonId = 0;

    public BellekGorevDeposu(IUyeDeposu uyeDeposu, IEtkinlikDeposu etkinlikDeposu)
    {
        Uye[] uyeler = uyeDeposu.Listele();
        Etkinlik karaoke = etkinlikDeposu.Listele()[0];
        Etkinlik oyun = etkinlikDeposu.Listele()[2];

        Ekle(new Gorev(0, "Mekânla görüş", uyeler[0], oyun, new DateTime(2027, 1, 8), GorevDurumu.DevamEdiyor));
        Ekle(new Gorev(0, "Oyun listesini hazırla", uyeler[0], oyun, new DateTime(2027, 1, 10), GorevDurumu.Atandi));
        Ekle(new Gorev(0, "Malzeme listesi çıkar", uyeler[0], oyun, new DateTime(2027, 1, 12), GorevDurumu.Atandi));
        Ekle(new Gorev(0, "Masa düzenini planla", uyeler[1], oyun, new DateTime(2027, 1, 15), GorevDurumu.Atandi));
        Ekle(new Gorev(0, "Duyuru afişini hazırla", uyeler[2], oyun, new DateTime(2026, 12, 27), GorevDurumu.DevamEdiyor));
        Ekle(new Gorev(0, "Karaoke afişini hazırla", uyeler[2], karaoke, new DateTime(2026, 12, 9), GorevDurumu.Tamamlandi));
        Ekle(new Gorev(0, "Sponsorlarla görüş", uyeler[3], oyun, new DateTime(2027, 1, 9), GorevDurumu.Atandi));
    }

    public Gorev[] Listele()
    {
        return _gorevler.ToArray();
    }

    public void Ekle(Gorev gorev)
    {
        _sonId++;
        _gorevler.Add(new Gorev(_sonId, gorev.Baslik, gorev.AtananUye, gorev.Etkinlik, gorev.SonTarih, gorev.Durum));
    }

    // Listedeki nesnenin kendisi değiştiği için ayrıca kaydetmek gerekmez.
    public void Guncelle(Gorev gorev) { }

    public void Sil(Gorev gorev)
    {
        _gorevler.Remove(gorev);
    }
}
