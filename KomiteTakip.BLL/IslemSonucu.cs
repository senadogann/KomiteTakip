namespace KomiteTakip.BLL;

/// <summary>Servisin forma verdiği cevap: işlem oldu mu ve kullanıcıya ne yazılacak?</summary>
public class IslemSonucu
{
    public bool Basarili { get; }
    public string Mesaj { get; }

    private IslemSonucu(bool basarili, string mesaj)
    {
        Basarili = basarili;
        Mesaj = mesaj;
    }

    public static IslemSonucu Tamam(string mesaj) => new IslemSonucu(true, mesaj);
    public static IslemSonucu Ret(string mesaj) => new IslemSonucu(false, mesaj);
}
