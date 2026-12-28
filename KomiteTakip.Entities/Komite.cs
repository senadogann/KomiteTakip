using System;

namespace KomiteTakip.Entities;

/// <summary>Topluluktaki bir komite (Organizasyon, Sosyal Medya...).</summary>
public class Komite
{
    public int Id { get; private set; }
    public string Ad { get; }

    public Komite(int id, string ad)
    {
        if (string.IsNullOrWhiteSpace(ad))
            throw new ArgumentException("Komite adı boş olamaz.");

        Id = id;
        Ad = ad.Trim();
    }

    /// <summary>Kayıt eklenince deponun verdiği numarayı bir kez atar.</summary>
    public void IdAta(int id)
    {
        if (Id != 0)
            throw new InvalidOperationException("Kaydın numarası zaten var.");
        Id = id;
    }

    // Açılır listelerde (ComboBox) komitenin adı görünsün.
    public override string ToString() => Ad;
}
