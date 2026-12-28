using System.Collections.Generic;

namespace KomiteTakip.Entities.Depolar;

/// <summary>
/// Görevlerin nasıl saklandığını değil, hangi işlemlerin yapılabildiğini söyler.
/// Bellekte ve MySQL'de saklayan iki ayrı sınıf bu sözleşmeyi uygular.
/// </summary>
public interface IGorevDeposu
{
    List<Gorev> Listele();
    Gorev? Bul(int id);
    void Ekle(Gorev gorev);
    void Guncelle(Gorev gorev);
    void Sil(int id);
}
