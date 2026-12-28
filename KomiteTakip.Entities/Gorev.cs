using System;

namespace KomiteTakip.Entities;

/// <summary>Bir üyeye verilen iş. İsteğe bağlı olarak bir etkinliğe bağlanır.</summary>
public class Gorev
{
    public int Id { get; private set; }
    public string Baslik { get; private set; }
    public Uye AtananUye { get; }
    public Etkinlik? Etkinlik { get; }
    public DateTime SonTarih { get; private set; }

    // KURAL 2: Durum dışarıdan atanamaz, sadece Baslat ve Tamamla ile ilerler.
    public GorevDurumu Durum { get; private set; }

    public bool Acik => Durum != GorevDurumu.Tamamlandi;

    public Gorev(int id, string baslik, Uye atananUye, Etkinlik? etkinlik,
                 DateTime sonTarih, GorevDurumu durum = GorevDurumu.Atandi)
    {
        BilgiKontrol(baslik, etkinlik, sonTarih);

        Id = id;
        Baslik = baslik.Trim();
        AtananUye = atananUye ?? throw new ArgumentException("Görev bir üyeye atanmalıdır.");
        Etkinlik = etkinlik;
        SonTarih = sonTarih.Date;
        Durum = durum;
    }

    public void IdAta(int id)
    {
        if (Id != 0)
            throw new InvalidOperationException("Kaydın numarası zaten var.");
        Id = id;
    }

    public void BilgileriGuncelle(string baslik, DateTime sonTarih)
    {
        BilgiKontrol(baslik, Etkinlik, sonTarih);
        Baslik = baslik.Trim();
        SonTarih = sonTarih.Date;
    }

    /// <summary>Atandı → Devam ediyor. Başka durumdaysa hiçbir şeyi değiştirmez.</summary>
    public bool Baslat()
    {
        if (Durum != GorevDurumu.Atandi) return false;
        Durum = GorevDurumu.DevamEdiyor;
        return true;
    }

    /// <summary>Devam ediyor → Tamamlandı. Başka durumdaysa hiçbir şeyi değiştirmez.</summary>
    public bool Tamamla()
    {
        if (Durum != GorevDurumu.DevamEdiyor) return false;
        Durum = GorevDurumu.Tamamlandi;
        return true;
    }

    public bool GeciktiMi(DateTime bugun) => Acik && SonTarih < bugun.Date;

    public string DurumMetni()
    {
        switch (Durum)
        {
            case GorevDurumu.Atandi: return "Atandı";
            case GorevDurumu.DevamEdiyor: return "Devam ediyor";
            default: return "Tamamlandı";
        }
    }

    private static void BilgiKontrol(string baslik, Etkinlik? etkinlik, DateTime sonTarih)
    {
        if (string.IsNullOrWhiteSpace(baslik))
            throw new ArgumentException("Görev başlığı boş olamaz.");

        // KURAL 4: Hazırlık görevi etkinlikten sonraya bırakılamaz.
        if (etkinlik != null && sonTarih.Date > etkinlik.Tarih)
            throw new ArgumentException(
                $"Son tarih, etkinlik tarihinden ({etkinlik.Tarih:dd.MM.yyyy}) sonra olamaz.");
    }
}
