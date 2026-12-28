using System;

namespace KomiteTakip.Entities;

/// <summary>Bir üyenin tamamlanmış bir etkinliğe verdiği puan.</summary>
public class Geribildirim
{
    public int Id { get; private set; }
    public int EtkinlikId { get; }
    public Uye Uye { get; }
    public int Puan { get; }
    public bool TekrarEdilsin { get; }

    public Geribildirim(int id, int etkinlikId, Uye uye, int puan, bool tekrarEdilsin)
    {
        // KURAL 3: Puan 1 ile 5 arasındadır.
        if (puan < 1 || puan > 5)
            throw new ArgumentException("Puan 1 ile 5 arasında olmalıdır.");

        Id = id;
        EtkinlikId = etkinlikId;
        Uye = uye ?? throw new ArgumentException("Puanı veren üye seçilmelidir.");
        Puan = puan;
        TekrarEdilsin = tekrarEdilsin;
    }

    public void IdAta(int id)
    {
        if (Id != 0)
            throw new InvalidOperationException("Kaydın numarası zaten var.");
        Id = id;
    }
}
