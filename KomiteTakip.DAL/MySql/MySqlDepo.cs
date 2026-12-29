using System;
using System.Collections.Generic;
using KomiteTakip.Entities;
using MySqlConnector;

namespace KomiteTakip.DAL.MySql;

/// <summary>
/// MySQL depolarının ortak işleri: bağlantıyı açmak, sorguyu çalıştırmak ve
/// satırdan nesne üretmek. Alt sınıflar sadece kendi SQL'ini yazar.
/// </summary>
public abstract class MySqlDepo
{
    // Üye ve etkinlik birden çok sorguda okunduğu için sütun adları ortaktır.
    protected const string UyeSutunlari =
        "u.UyeId, u.AdSoyad, u.OgrenciNo, u.Aktif, uk.KomiteId AS UyeKomiteId, uk.Ad AS UyeKomiteAdi";

    protected const string EtkinlikSutunlari =
        "e.EtkinlikId, e.Ad AS EtkinlikAdi, e.Tarih, e.Tur, e.Tamamlandi, " +
        "ek.KomiteId AS EtkinlikKomiteId, ek.Ad AS EtkinlikKomiteAdi";

    private readonly string baglantiMetni;

    protected MySqlDepo(string baglantiMetni)
    {
        this.baglantiMetni = baglantiMetni;
    }

    /// <summary>SELECT çalıştırır, her satırı verilen metotla nesneye çevirir.</summary>
    protected List<T> Sorgula<T>(string sql, Func<MySqlDataReader, T> satirOku,
                                 params MySqlParameter[] parametreler)
    {
        var sonuc = new List<T>();
        using var baglanti = new MySqlConnection(baglantiMetni);
        baglanti.Open();
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddRange(parametreler);
        using MySqlDataReader okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
            sonuc.Add(satirOku(okuyucu));
        return sonuc;
    }

    /// <summary>INSERT, UPDATE veya DELETE çalıştırır; eklenen kaydın numarasını döndürür.</summary>
    protected int Calistir(string sql, params MySqlParameter[] parametreler)
    {
        using var baglanti = new MySqlConnection(baglantiMetni);
        baglanti.Open();
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddRange(parametreler);
        komut.ExecuteNonQuery();
        return (int)komut.LastInsertedId;
    }

    protected static MySqlParameter P(string ad, object? deger)
    {
        return new MySqlParameter(ad, deger ?? DBNull.Value);
    }

    protected static Uye UyeOku(MySqlDataReader r)
    {
        var komite = new Komite(r.GetInt32("UyeKomiteId"), r.GetString("UyeKomiteAdi"));
        return new Uye(r.GetInt32("UyeId"), r.GetString("AdSoyad"), r.GetString("OgrenciNo"),
                       komite, r.GetBoolean("Aktif"));
    }

    protected static Etkinlik EtkinlikOku(MySqlDataReader r)
    {
        int id = r.GetInt32("EtkinlikId");
        string ad = r.GetString("EtkinlikAdi");
        DateTime tarih = r.GetDateTime("Tarih");
        bool tamamlandi = r.GetBoolean("Tamamlandi");
        var komite = new Komite(r.GetInt32("EtkinlikKomiteId"), r.GetString("EtkinlikKomiteAdi"));

        // Tablodaki Tur sütunu hangi alt sınıfın üretileceğini belirler.
        if (r.GetString("Tur") == "Sosyal")
            return new SosyalEtkinlik(id, ad, tarih, komite, tamamlandi);
        return new EgitimEtkinligi(id, ad, tarih, komite, tamamlandi);
    }
}
