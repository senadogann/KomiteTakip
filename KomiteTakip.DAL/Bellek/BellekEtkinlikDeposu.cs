using System;
using System.Collections.Generic;
using KomiteTakip.Entities;
using KomiteTakip.Entities.Depolar;

namespace KomiteTakip.DAL.Bellek;

// Etkinlikleri listede tutar. MySQL olmadan denemek için kullanılır.
public class BellekEtkinlikDeposu : IEtkinlikDeposu
{
    private readonly List<Etkinlik> _etkinlikler = new();
    private int _sonId = 0;

    public BellekEtkinlikDeposu(IKomiteDeposu komiteDeposu)
    {
        Komite[] komiteler = komiteDeposu.Listele();
        Ekle(new SosyalEtkinlik(0, "Karaoke Gecesi", new DateTime(2026, 12, 15), komiteler[0], true));
        Ekle(new EgitimEtkinligi(0, "Yapay Zekâ Atölyesi", new DateTime(2026, 12, 22), komiteler[3], true));
        Ekle(new SosyalEtkinlik(0, "Masa Oyunu Gecesi", new DateTime(2027, 1, 20), komiteler[0], false));
    }

    public Etkinlik[] Listele()
    {
        return _etkinlikler.ToArray();
    }

    public void Ekle(Etkinlik etkinlik)
    {
        _sonId++;
        if (etkinlik is SosyalEtkinlik)
            _etkinlikler.Add(new SosyalEtkinlik(_sonId, etkinlik.Ad, etkinlik.Tarih, etkinlik.Komite, etkinlik.Tamamlandi));
        else
            _etkinlikler.Add(new EgitimEtkinligi(_sonId, etkinlik.Ad, etkinlik.Tarih, etkinlik.Komite, etkinlik.Tamamlandi));
    }

    // Listedeki nesnenin kendisi değiştiği için ayrıca kaydetmek gerekmez.
    public void Guncelle(Etkinlik etkinlik) { }
}
