using KomiteTakip.Entities;

namespace KomiteTakip.BLL;

/// <summary>İş yükü tablosunun bir satırı: üye ve üzerindeki açık görev sayısı.</summary>
public class UyeYuku
{
    public Uye Uye { get; }
    public int AcikGorev { get; }

    public UyeYuku(Uye uye, int acikGorev)
    {
        Uye = uye;
        AcikGorev = acikGorev;
    }
}
