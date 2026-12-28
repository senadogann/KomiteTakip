using System;
using System.Collections.Generic;

namespace KomiteTakip.Entities;

/// <summary>Karaoke, piknik gibi eğlence etkinlikleri. Ölçüt: beğeni puanı.</summary>
public class SosyalEtkinlik : Etkinlik
{
    private const double EnAzOrtalama = 4.0;

    public override string TurAdi => "Sosyal";

    public SosyalEtkinlik(int id, string ad, DateTime tarih, Komite sorumluKomite, bool tamamlandi = false)
        : base(id, ad, tarih, sorumluKomite, tamamlandi)
    {
    }

    public override bool TekrarOnerilirMi(List<Geribildirim> geribildirimler)
    {
        return OrtalamaPuan(geribildirimler) >= EnAzOrtalama;
    }
}
