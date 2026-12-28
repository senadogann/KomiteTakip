using System.Collections.Generic;

namespace KomiteTakip.Entities.Depolar;

public interface IUyeDeposu
{
    List<Uye> Listele();
    Uye? Bul(int id);
    void Ekle(Uye uye);
    void Guncelle(Uye uye);
}
