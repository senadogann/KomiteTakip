using System.Collections.Generic;
using KomiteTakip.Entities;
using KomiteTakip.Entities.Depolar;

namespace KomiteTakip.DAL.Bellek;

public class BellekKomiteDeposu : IKomiteDeposu
{
    private readonly List<Komite> kayitlar = new List<Komite>();

    public List<Komite> Listele() => new List<Komite>(kayitlar);

    public void Ekle(Komite komite)
    {
        komite.IdAta(kayitlar.Count + 1);
        kayitlar.Add(komite);
    }
}
