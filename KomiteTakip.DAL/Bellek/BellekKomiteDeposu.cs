using System.Collections.Generic;
using KomiteTakip.Entities;
using KomiteTakip.Entities.Depolar;

namespace KomiteTakip.DAL.Bellek;

// Komiteleri listede tutar. MySQL olmadan denemek için kullanılır.
public class BellekKomiteDeposu : IKomiteDeposu
{
    private readonly List<Komite> _komiteler = new();
    private int _sonId = 0;

    public BellekKomiteDeposu()
    {
        Ekle(new Komite(0, "Organizasyon"));
        Ekle(new Komite(0, "Sosyal Medya"));
        Ekle(new Komite(0, "Sponsorluk"));
        Ekle(new Komite(0, "AR-GE"));
        Ekle(new Komite(0, "Sosyal Sorumluluk"));
    }

    public Komite[] Listele()
    {
        return _komiteler.ToArray();
    }

    // MySQL'deki AUTO_INCREMENT gibi sıradaki numarayı verir.
    public void Ekle(Komite komite)
    {
        _sonId++;
        _komiteler.Add(new Komite(_sonId, komite.Ad));
    }
}
