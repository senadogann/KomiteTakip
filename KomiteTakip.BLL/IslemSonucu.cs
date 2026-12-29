namespace KomiteTakip.BLL;

// Servisin forma verdiği cevap: işlem oldu mu ve kullanıcıya ne yazılacak?
public class IslemSonucu
{
    public bool Basarili { get; }
    public string Mesaj { get; }

    public IslemSonucu(bool basarili, string mesaj)
    {
        Basarili = basarili;
        Mesaj = mesaj;
    }
}
