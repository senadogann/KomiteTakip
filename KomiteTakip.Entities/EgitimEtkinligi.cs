using System;

namespace KomiteTakip.Entities;

// Atölye, seminer gibi etkinlikler. Ölçüt: makul bir puan ve
// puan verenlerin yarısından fazlasının tekrar istemesi.
public class EgitimEtkinligi : Etkinlik
{
    public override string TurAdi => "Eğitim";

    public EgitimEtkinligi(int id, string ad, DateTime tarih, Komite komite, bool tamamlandi)
        : base(id, ad, tarih, komite, tamamlandi) { }

    public override bool TekrarOnerilirMi(Geribildirim[] puanlar)
    {
        return OrtalamaPuan(puanlar) >= 3.5
            && TekrarIsteyenSayisi(puanlar) * 2 > puanlar.Length;
    }
}
