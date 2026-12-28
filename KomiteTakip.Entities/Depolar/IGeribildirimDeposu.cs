using System.Collections.Generic;

namespace KomiteTakip.Entities.Depolar;

public interface IGeribildirimDeposu
{
    List<Geribildirim> EtkinligeGoreListele(int etkinlikId);
    void Ekle(Geribildirim geribildirim);
}
