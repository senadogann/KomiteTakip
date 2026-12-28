using System;
using System.Collections.Generic;

namespace KomiteTakip.Entities;

/// <summary>
/// Etkinliklerin ortak sınıfı. "Tekrar yapılsın mı?" kararının ölçütü türe göre
/// değiştiği için TekrarOnerilirMi soyuttur; her tür kendi kararını yazar.
/// </summary>
public abstract class Etkinlik
{
    public int Id { get; private set; }
    public string Ad { get; private set; }
    public DateTime Tarih { get; private set; }
    public Komite SorumluKomite { get; private set; }
    public bool Tamamlandi { get; private set; }

    public abstract string TurAdi { get; }

    protected Etkinlik(int id, string ad, DateTime tarih, Komite sorumluKomite, bool tamamlandi)
    {
        AdKontrol(ad);

        Id = id;
        Ad = ad.Trim();
        Tarih = tarih.Date;
        SorumluKomite = sorumluKomite ?? throw new ArgumentException("Sorumlu komite seçilmelidir.");
        Tamamlandi = tamamlandi;
    }

    /// <summary>Verilen puanlara göre etkinliğin tekrar yapılması önerilir mi?</summary>
    public abstract bool TekrarOnerilirMi(List<Geribildirim> geribildirimler);

    public void IdAta(int id)
    {
        if (Id != 0)
            throw new InvalidOperationException("Kaydın numarası zaten var.");
        Id = id;
    }

    public void BilgileriGuncelle(string ad, DateTime tarih, Komite sorumluKomite)
    {
        AdKontrol(ad);
        SorumluKomite = sorumluKomite ?? throw new ArgumentException("Sorumlu komite seçilmelidir.");
        Ad = ad.Trim();
        Tarih = tarih.Date;
    }

    public bool Tamamla()
    {
        if (Tamamlandi) return false;
        Tamamlandi = true;
        return true;
    }

    public static double OrtalamaPuan(List<Geribildirim> geribildirimler)
    {
        if (geribildirimler.Count == 0) return 0;

        int toplam = 0;
        foreach (Geribildirim g in geribildirimler)
            toplam += g.Puan;

        return (double)toplam / geribildirimler.Count;
    }

    /// <summary>"Tekrar edilsin" diyenlerin oranı (0 ile 1 arası).</summary>
    public static double TekrarOrani(List<Geribildirim> geribildirimler)
    {
        if (geribildirimler.Count == 0) return 0;

        int isteyen = 0;
        foreach (Geribildirim g in geribildirimler)
        {
            if (g.TekrarEdilsin) isteyen++;
        }

        return (double)isteyen / geribildirimler.Count;
    }

    private static void AdKontrol(string ad)
    {
        if (string.IsNullOrWhiteSpace(ad))
            throw new ArgumentException("Etkinlik adı boş olamaz.");
    }

    public override string ToString() => $"{Ad} ({Tarih:dd.MM.yyyy})";
}
