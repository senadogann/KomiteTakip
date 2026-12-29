using System;

namespace KomiteTakip.Entities;

// Topluluktaki bir komite (Organizasyon, Sosyal Medya...).
public class Komite
{
    public int Id { get; }
    public string Ad { get; }

    public Komite(int id, string ad)
    {
        if (string.IsNullOrWhiteSpace(ad))
            throw new ArgumentException("Komite adı boş olamaz.");

        Id = id;
        Ad = ad.Trim();
    }
}
