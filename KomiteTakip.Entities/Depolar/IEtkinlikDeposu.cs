using System.Collections.Generic;

namespace KomiteTakip.Entities.Depolar;

public interface IEtkinlikDeposu
{
    List<Etkinlik> Listele();
    Etkinlik? Bul(int id);
    void Ekle(Etkinlik etkinlik);
    void Guncelle(Etkinlik etkinlik);
}
