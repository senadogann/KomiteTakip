using System.Collections.Generic;
using KomiteTakip.Entities;
using KomiteTakip.Entities.Depolar;

namespace KomiteTakip.DAL.Bellek;

/// <summary>Görevleri listede tutar. MySQL olmadan denemek için kullanılır.</summary>
public class BellekGorevDeposu : IGorevDeposu
{
    private readonly List<Gorev> kayitlar = new List<Gorev>();
    private int sonId;

    public List<Gorev> Listele() => new List<Gorev>(kayitlar);

    public Gorev? Bul(int id)
    {
        foreach (Gorev gorev in kayitlar)
        {
            if (gorev.Id == id) return gorev;
        }
        return null;
    }

    public void Ekle(Gorev gorev)
    {
        sonId++;
        gorev.IdAta(sonId);
        kayitlar.Add(gorev);
    }

    // Listedeki nesnenin kendisi değiştiği için ayrıca kaydetmek gerekmez.
    public void Guncelle(Gorev gorev) { }

    public void Sil(int id)
    {
        Gorev? gorev = Bul(id);
        if (gorev != null) kayitlar.Remove(gorev);
    }
}
