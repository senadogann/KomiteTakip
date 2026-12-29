namespace KomiteTakip.Entities.Depolar;

public interface IGeribildirimDeposu
{
    Geribildirim[] Listele(Etkinlik etkinlik);
    void Ekle(Geribildirim geribildirim);
}
