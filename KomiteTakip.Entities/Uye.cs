using System;

namespace KomiteTakip.Entities;

// Bir komitede görev alan topluluk üyesi.
public class Uye
{
    public int Id { get; }
    public string AdSoyad { get; private set; }
    public string OgrenciNo { get; }
    public Komite Komite { get; private set; }

    // Dışarıdan değiştirilemez; sadece PasifeAl ve AktifEt değiştirir.
    public bool Aktif { get; private set; }

    // Tablodaki sütunlarda gösterilir.
    public string KomiteAdi => Komite.Ad;
    public string DurumMetni => Aktif ? "Aktif" : "Pasif";

    public Uye(int id, string adSoyad, string ogrenciNo, Komite komite, bool aktif)
    {
        if (string.IsNullOrWhiteSpace(adSoyad))
            throw new ArgumentException("Ad soyad boş olamaz.");
        if (!int.TryParse(ogrenciNo, out int sayi) || sayi <= 0)
            throw new ArgumentException("Öğrenci numarası sadece rakamlardan oluşmalıdır.");

        Id = id;
        AdSoyad = adSoyad.Trim();
        OgrenciNo = ogrenciNo.Trim();
        Komite = komite;
        Aktif = aktif;
    }

    public void BilgileriGuncelle(string adSoyad, Komite komite)
    {
        if (string.IsNullOrWhiteSpace(adSoyad))
            throw new ArgumentException("Ad soyad boş olamaz.");

        AdSoyad = adSoyad.Trim();
        Komite = komite;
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
}
