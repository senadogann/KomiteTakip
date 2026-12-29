namespace KomiteTakip.Entities.Depolar;

// Depo arayüzleri hangi işlemlerin yapılacağını söyler.
// Nasıl saklanacağını (bellek veya MySQL) DAL projesi yazar.
public interface IKomiteDeposu
{
    Komite[] Listele();
    void Ekle(Komite komite);
}
