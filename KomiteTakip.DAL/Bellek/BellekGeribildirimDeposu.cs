using System.Collections.Generic;
using KomiteTakip.Entities;
using KomiteTakip.Entities.Depolar;

namespace KomiteTakip.DAL.Bellek;

// Puanları listede tutar. MySQL olmadan denemek için kullanılır.
public class BellekGeribildirimDeposu : IGeribildirimDeposu
{
    private readonly List<Geribildirim> _puanlar = new();
    private int _sonId = 0;

    public BellekGeribildirimDeposu(IUyeDeposu uyeDeposu)
    {
        // 1 numaralı etkinlik Karaoke Gecesi, 2 numaralı etkinlik Yapay Zekâ Atölyesi.
        Uye[] uyeler = uyeDeposu.Listele();
        Ekle(new Geribildirim(0, 1, uyeler[0], 5, true));
        Ekle(new Geribildirim(0, 1, uyeler[2], 4, true));
        Ekle(new Geribildirim(0, 1, uyeler[3], 4, false));
        Ekle(new Geribildirim(0, 1, uyeler[6], 5, true));
        Ekle(new Geribildirim(0, 1, uyeler[9], 5, true));
        Ekle(new Geribildirim(0, 1, uyeler[12], 3, false));
        Ekle(new Geribildirim(0, 1, uyeler[14], 4, true));
        Ekle(new Geribildirim(0, 1, uyeler[17], 5, true));
        Ekle(new Geribildirim(0, 1, uyeler[21], 4, true));
        Ekle(new Geribildirim(0, 1, uyeler[23], 4, true));
        Ekle(new Geribildirim(0, 2, uyeler[1], 5, true));
        Ekle(new Geribildirim(0, 2, uyeler[4], 4, false));
        Ekle(new Geribildirim(0, 2, uyeler[8], 5, true));
        Ekle(new Geribildirim(0, 2, uyeler[11], 4, false));
        Ekle(new Geribildirim(0, 2, uyeler[15], 5, true));
        Ekle(new Geribildirim(0, 2, uyeler[18], 5, true));
        Ekle(new Geribildirim(0, 2, uyeler[19], 4, false));
        Ekle(new Geribildirim(0, 2, uyeler[25], 4, false));
    }

    public Geribildirim[] Listele(Etkinlik etkinlik)
    {
        List<Geribildirim> sonuc = new();
        foreach (Geribildirim puan in _puanlar)
        {
            if (puan.EtkinlikId == etkinlik.Id)
                sonuc.Add(puan);
        }
        return sonuc.ToArray();
    }

    public void Ekle(Geribildirim puan)
    {
        _sonId++;
        _puanlar.Add(new Geribildirim(_sonId, puan.EtkinlikId, puan.Uye, puan.Puan, puan.TekrarEdilsin));
    }
}
