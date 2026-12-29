using System;
using System.IO;
using KomiteTakip.DAL;
using KomiteTakip.DAL.Bellek;
using KomiteTakip.DAL.MySql;
using KomiteTakip.Entities.Depolar;

namespace KomiteTakip.BLL;

// Depoları ve üç servisi bir kez oluşturur. Bütün formlar aynı nesneyi kullanır.
public class Servisler
{
    public UyeServisi Uye { get; }
    public GorevServisi Gorev { get; }
    public EtkinlikServisi Etkinlik { get; }
    public string KayitYeri { get; }

    public Servisler()
    {
        IKomiteDeposu komiteler;
        IUyeDeposu uyeler;
        IEtkinlikDeposu etkinlikler;
        IGorevDeposu gorevler;
        IGeribildirimDeposu puanlar;

        if (File.Exists("ayarlar.txt"))
        {
            string baglantiDizesi = BaglantiAyari.Oku("ayarlar.txt");
            komiteler = new MySqlKomiteDeposu(baglantiDizesi);
            uyeler = new MySqlUyeDeposu(baglantiDizesi, komiteler);
            etkinlikler = new MySqlEtkinlikDeposu(baglantiDizesi, komiteler);
            gorevler = new MySqlGorevDeposu(baglantiDizesi, uyeler, etkinlikler);
            puanlar = new MySqlGeribildirimDeposu(baglantiDizesi, uyeler);
            KayitYeri = "MySQL";
        }
        else
        {
            // Ayar dosyası yoksa örnek kayıtlarla bellekte çalışır.
            komiteler = new BellekKomiteDeposu();
            uyeler = new BellekUyeDeposu(komiteler);
            etkinlikler = new BellekEtkinlikDeposu(komiteler);
            gorevler = new BellekGorevDeposu(uyeler, etkinlikler);
            puanlar = new BellekGeribildirimDeposu(uyeler);
            KayitYeri = "Bellek (deneme, program kapanınca silinir)";
        }

        Uye = new UyeServisi(uyeler, komiteler, gorevler);
        Gorev = new GorevServisi(gorevler);
        Etkinlik = new EtkinlikServisi(etkinlikler, puanlar, gorevler);
    }

    public static string HataAciklamasi(Exception hata)
    {
        return BaglantiAyari.HataAciklamasi(hata);
    }
}
