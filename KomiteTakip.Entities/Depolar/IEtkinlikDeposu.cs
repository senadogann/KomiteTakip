namespace KomiteTakip.Entities.Depolar;

public interface IEtkinlikDeposu
{
    Etkinlik[] Listele();
    void Ekle(Etkinlik etkinlik);
    void Guncelle(Etkinlik etkinlik);
}
