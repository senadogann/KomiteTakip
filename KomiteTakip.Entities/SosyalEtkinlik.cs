using System;

namespace KomiteTakip.Entities;

// Karaoke, piknik gibi eğlence etkinlikleri. Ölçüt: beğeni puanı.
public class SosyalEtkinlik : Etkinlik
{
    public override string TurAdi => "Sosyal";

    public SosyalEtkinlik(int id, string ad, DateTime tarih, Komite komite, bool tamamlandi)
        : base(id, ad, tarih, komite, tamamlandi) { }

    public override bool TekrarOnerilirMi(Geribildirim[] puanlar)
    {
        return OrtalamaPuan(puanlar) >= 4;
    }
}
