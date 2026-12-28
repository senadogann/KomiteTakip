using System;
using System.Collections.Generic;

namespace KomiteTakip.Entities;

/// <summary>
/// Atölye, seminer gibi eğitim etkinlikleri. Ölçüt: makul bir puan ve
/// katılımcıların yarısından fazlasının tekrar istemesi.
/// </summary>
public class EgitimEtkinligi : Etkinlik
{
    private const double EnAzOrtalama = 3.5;

    public override string TurAdi => "Eğitim";

    public EgitimEtkinligi(int id, string ad, DateTime tarih, Komite sorumluKomite, bool tamamlandi = false)
        : base(id, ad, tarih, sorumluKomite, tamamlandi)
    {
    }

    public override bool TekrarOnerilirMi(List<Geribildirim> geribildirimler)
    {
        return OrtalamaPuan(geribildirimler) >= EnAzOrtalama
            && TekrarOrani(geribildirimler) > 0.5;
    }
}
