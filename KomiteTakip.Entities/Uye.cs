using System;

namespace KomiteTakip.Entities;

/// <summary>Bir komitede görev alan topluluk üyesi.</summary>
public class Uye
{
    public int Id { get; private set; }
    public string AdSoyad { get; private set; }
    public string OgrenciNo { get; }
    public Komite Komite { get; private set; }

    // Dışarıdan değiştirilemez; sadece PasifeAl ve AktifEt değiştirir.
    public bool Aktif { get; private set; }

    public Uye(int id, string adSoyad, string ogrenciNo, Komite komite, bool aktif = true)
    {
        AdKontrol(adSoyad);
        NumaraKontrol(ogrenciNo);

        Id = id;
        AdSoyad = adSoyad.Trim();
        OgrenciNo = ogrenciNo.Trim();
        Komite = komite ?? throw new ArgumentException("Komite seçilmelidir.");
        Aktif = aktif;
    }

    public void IdAta(int id)
    {
        if (Id != 0)
            throw new InvalidOperationException("Kaydın numarası zaten var.");
        Id = id;
    }

    public void BilgileriGuncelle(string adSoyad, Komite komite)
    {
        AdKontrol(adSoyad);
        Komite = komite ?? throw new ArgumentException("Komite seçilmelidir.");
        AdSoyad = adSoyad.Trim();
    }

    public bool PasifeAl()
    {
        if (!Aktif) return false;
        Aktif = false;
        return true;
    }

    public bool AktifEt()
    {
        if (Aktif) return false;
        Aktif = true;
        return true;
    }

    private static void AdKontrol(string adSoyad)
    {
        if (string.IsNullOrWhiteSpace(adSoyad))
            throw new ArgumentException("Ad soyad boş olamaz.");
    }

    private static void NumaraKontrol(string ogrenciNo)
    {
        if (string.IsNullOrWhiteSpace(ogrenciNo))
            throw new ArgumentException("Öğrenci numarası boş olamaz.");

        foreach (char karakter in ogrenciNo.Trim())
        {
            if (karakter < '0' || karakter > '9')
                throw new ArgumentException("Öğrenci numarası sadece rakamlardan oluşmalıdır.");
        }
    }

    public override string ToString() => $"{AdSoyad} ({Komite.Ad})";
}
