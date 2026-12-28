using System.Globalization;

namespace KomiteTakip.BLL;

/// <summary>Büyük-küçük harf ayırmadan, Türkçe kurallarıyla metin karşılaştırır (İ-i, I-ı).</summary>
internal static class Metin
{
    private static readonly CultureInfo Turkce = new CultureInfo("tr-TR");

    public static bool Ayni(string a, string b)
    {
        return a.Trim().ToLower(Turkce) == b.Trim().ToLower(Turkce);
    }

    public static bool Iceriyor(string metin, string aranan)
    {
        return metin.ToLower(Turkce).Contains(aranan.Trim().ToLower(Turkce));
    }
}
