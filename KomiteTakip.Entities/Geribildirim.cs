using System;

namespace KomiteTakip.Entities;

// Bir üyenin tamamlanmış bir etkinliğe verdiği puan.
public class Geribildirim
{
    public int Id { get; }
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
        Uye = uye;
        Puan = puan;
        TekrarEdilsin = tekrarEdilsin;
    }
}
