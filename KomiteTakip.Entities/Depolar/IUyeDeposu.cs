namespace KomiteTakip.Entities.Depolar;

public interface IUyeDeposu
{
    Uye[] Listele();
    void Ekle(Uye uye);
    void Guncelle(Uye uye);
}
