using System;

namespace KomiteTakip.Entities;

// Etkinliklerin ortak sınıfı. "Tekrar yapılsın mı?" kararı türe göre değiştiği
// için TekrarOnerilirMi soyuttur; her tür kendi kararını yazar.
public abstract class Etkinlik
{
    public int Id { get; }
    public string Ad { get; private set; }
    public DateTime Tarih { get; private set; }
    public Komite Komite { get; private set; }
    public bool Tamamlandi { get; private set; }

    public abstract string TurAdi { get; }

    // Tablodaki sütunlarda gösterilir.
    public string KomiteAdi => Komite.Ad;
    public string DurumMetni => Tamamlandi ? "Tamamlandı" : "Planlandı";

    protected Etkinlik(int id, string ad, DateTime tarih, Komite komite, bool tamamlandi)
    {
        if (string.IsNullOrWhiteSpace(ad))
            throw new ArgumentException("Etkinlik adı boş olamaz.");

        Id = id;
        Ad = ad.Trim();
        Tarih = tarih.Date;
        Komite = komite;
        Tamamlandi = tamamlandi;
    }

    public abstract bool TekrarOnerilirMi(Geribildirim[] puanlar);

    public void BilgileriGuncelle(string ad, DateTime tarih, Komite komite)
    {
        if (string.IsNullOrWhiteSpace(ad))
            throw new ArgumentException("Etkinlik adı boş olamaz.");

        Ad = ad.Trim();
        Tarih = tarih.Date;
        Komite = komite;
    }

    public bool Tamamla()
    {
        if (Tamamlandi) return false;

        Tamamlandi = true;
        return true;
    }

    public double OrtalamaPuan(Geribildirim[] puanlar)
    {
        if (puanlar.Length == 0) return 0;

        int toplam = 0;
        foreach (Geribildirim puan in puanlar)
            toplam = toplam + puan.Puan;

        return (double)toplam / puanlar.Length;
    }

    public int TekrarIsteyenSayisi(Geribildirim[] puanlar)
    {
        int sayi = 0;
        foreach (Geribildirim puan in puanlar)
        {
            if (puan.TekrarEdilsin) sayi++;
        }
        return sayi;
    }
}
