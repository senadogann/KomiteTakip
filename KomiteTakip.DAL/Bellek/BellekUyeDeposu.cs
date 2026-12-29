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
        Ekle(new Uye(0, "Ayşe D.", "900000001", komiteler[0], true));
        Ekle(new Uye(0, "Mehmet A.", "900000002", komiteler[0], true));
        Ekle(new Uye(0, "Zeynep K.", "900000003", komiteler[1], true));
        Ekle(new Uye(0, "Can E.", "900000004", komiteler[2], true));
        Ekle(new Uye(0, "Elif Y.", "900000005", komiteler[3], true));
        Ekle(new Uye(0, "Burak T.", "900000006", komiteler[1], false));
        Ekle(new Uye(0, "Derya P.", "900000007", komiteler[0], true));
        Ekle(new Uye(0, "Emre Ş.", "900000008", komiteler[0], true));
        Ekle(new Uye(0, "Gizem A.", "900000009", komiteler[0], true));
        Ekle(new Uye(0, "Kerem U.", "900000010", komiteler[1], true));
        Ekle(new Uye(0, "Melis G.", "900000011", komiteler[1], true));
        Ekle(new Uye(0, "Onur Ç.", "900000012", komiteler[1], true));
        Ekle(new Uye(0, "Pelin K.", "900000013", komiteler[1], true));
        Ekle(new Uye(0, "Barış Ö.", "900000014", komiteler[2], true));
        Ekle(new Uye(0, "Ceren A.", "900000015", komiteler[2], true));
        Ekle(new Uye(0, "Deniz K.", "900000016", komiteler[2], true));
        Ekle(new Uye(0, "Furkan Y.", "900000017", komiteler[2], true));
        Ekle(new Uye(0, "Hande B.", "900000018", komiteler[3], true));
        Ekle(new Uye(0, "Kaan D.", "900000019", komiteler[3], true));
        Ekle(new Uye(0, "Merve T.", "900000020", komiteler[3], true));
        Ekle(new Uye(0, "Tolga A.", "900000021", komiteler[3], true));
        Ekle(new Uye(0, "Buse K.", "900000022", komiteler[4], true));
        Ekle(new Uye(0, "Cem A.", "900000023", komiteler[4], true));
        Ekle(new Uye(0, "İrem S.", "900000024", komiteler[4], true));
        Ekle(new Uye(0, "Selin D.", "900000025", komiteler[4], true));
        Ekle(new Uye(0, "Yiğit K.", "900000026", komiteler[4], true));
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
