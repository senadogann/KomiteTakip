using System.Collections.Generic;
using KomiteTakip.Entities;
using KomiteTakip.Entities.Depolar;

namespace KomiteTakip.DAL.Bellek;

// Üyeleri listede tutar. MySQL olmadan denemek için kullanılır.
public class BellekUyeDeposu : IUyeDeposu
{
    private readonly List<Uye> _uyeler = new();
    private int _sonId = 0;

    public BellekUyeDeposu(IKomiteDeposu komiteDeposu)
    {
        Komite[] komiteler = komiteDeposu.Listele();
        Ekle(new Uye(0, "Ayşe Örnek", "900000001", komiteler[0], true));
        Ekle(new Uye(0, "Mehmet Deneme", "900000002", komiteler[0], true));
        Ekle(new Uye(0, "Zeynep Kurgu", "900000003", komiteler[1], true));
        Ekle(new Uye(0, "Can Test", "900000004", komiteler[2], true));
        Ekle(new Uye(0, "Elif Taslak", "900000005", komiteler[3], true));
        Ekle(new Uye(0, "Burak Eski", "900000006", komiteler[1], false));
    }

    public Uye[] Listele()
    {
        return _uyeler.ToArray();
    }

    public void Ekle(Uye uye)
    {
        _sonId++;
        _uyeler.Add(new Uye(_sonId, uye.AdSoyad, uye.OgrenciNo, uye.Komite, uye.Aktif));
    }

    // Listedeki nesnenin kendisi değiştiği için ayrıca kaydetmek gerekmez.
    public void Guncelle(Uye uye) { }
}
