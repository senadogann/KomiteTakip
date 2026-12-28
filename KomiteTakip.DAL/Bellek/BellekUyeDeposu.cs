using System.Collections.Generic;
using KomiteTakip.Entities;
using KomiteTakip.Entities.Depolar;

namespace KomiteTakip.DAL.Bellek;

public class BellekUyeDeposu : IUyeDeposu
{
    private readonly List<Uye> kayitlar = new List<Uye>();

    public List<Uye> Listele() => new List<Uye>(kayitlar);

    public Uye? Bul(int id)
    {
        foreach (Uye uye in kayitlar)
        {
            if (uye.Id == id) return uye;
        }
        return null;
    }

    public void Ekle(Uye uye)
    {
        uye.IdAta(kayitlar.Count + 1);
        kayitlar.Add(uye);
    }

    // Listedeki nesnenin kendisi değiştiği için ayrıca kaydetmek gerekmez.
    public void Guncelle(Uye uye) { }
}
