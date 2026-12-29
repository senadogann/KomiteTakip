using System;

namespace KomiteTakip.Entities;

// Bir etkinliğin hazırlığı için bir üyeye verilen iş.
public class Gorev
{
    public int Id { get; }
    public string Baslik { get; private set; }
    public Uye AtananUye { get; }
    public Etkinlik Etkinlik { get; }
    public DateTime SonTarih { get; private set; }

    // KURAL 2: Durum dışarıdan atanamaz, sadece Baslat ve Tamamla ile ilerler.
    public GorevDurumu Durum { get; private set; }

    public bool Acik => Durum != GorevDurumu.Tamamlandi;

    // Tablodaki sütunlarda gösterilir.
    public string UyeAdi => AtananUye.AdSoyad;
    public string KomiteAdi => AtananUye.Komite.Ad;
    public string EtkinlikAdi => Etkinlik.Ad;

    public string DurumMetni
    {
        get
        {
            if (Durum == GorevDurumu.Atandi) return "Atandı";
            if (Durum == GorevDurumu.DevamEdiyor) return "Devam ediyor";
            return "Tamamlandı";
        }
    }

    public Gorev(int id, string baslik, Uye atananUye, Etkinlik etkinlik,
                 DateTime sonTarih, GorevDurumu durum)
    {
        if (string.IsNullOrWhiteSpace(baslik))
            throw new ArgumentException("Görev başlığı boş olamaz.");
        // KURAL 4: Hazırlık görevi etkinlikten sonraya bırakılamaz.
        if (sonTarih.Date > etkinlik.Tarih)
            throw new ArgumentException("Son tarih, etkinlik tarihinden sonra olamaz.");

        Id = id;
        Baslik = baslik.Trim();
        AtananUye = atananUye;
        Etkinlik = etkinlik;
        SonTarih = sonTarih.Date;
        Durum = durum;
    }

    public void BilgileriGuncelle(string baslik, DateTime sonTarih)
    {
        if (string.IsNullOrWhiteSpace(baslik))
            throw new ArgumentException("Görev başlığı boş olamaz.");
        // KURAL 4, görev güncellenirken de geçerlidir.
        if (sonTarih.Date > Etkinlik.Tarih)
            throw new ArgumentException("Son tarih, etkinlik tarihinden sonra olamaz.");

        Baslik = baslik.Trim();
        SonTarih = sonTarih.Date;
    }

    // Atandı → Devam ediyor. Başka durumdaysa hiçbir şeyi değiştirmez.
    public bool Baslat()
    {
        if (Durum != GorevDurumu.Atandi) return false;

        Durum = GorevDurumu.DevamEdiyor;
        return true;
    }

    // Devam ediyor → Tamamlandı. Başka durumdaysa hiçbir şeyi değiştirmez.
    public bool Tamamla()
    {
        if (Durum != GorevDurumu.DevamEdiyor) return false;

        Durum = GorevDurumu.Tamamlandi;
        return true;
    }

    public bool GeciktiMi(DateTime bugun)
    {
        return Acik && bugun.Date > SonTarih;
    }
}
