using System.Collections.Generic;

namespace KomiteTakip.Entities.Depolar;

public interface IKomiteDeposu
{
    List<Komite> Listele();
    void Ekle(Komite komite);
}
