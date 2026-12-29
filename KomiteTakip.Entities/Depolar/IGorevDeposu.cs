namespace KomiteTakip.Entities.Depolar;

public interface IGorevDeposu
{
    Gorev[] Listele();
    void Ekle(Gorev gorev);
    void Guncelle(Gorev gorev);
    void Sil(Gorev gorev);
}
