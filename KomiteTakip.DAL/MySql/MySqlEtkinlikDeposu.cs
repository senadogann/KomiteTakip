using System;
using System.Collections.Generic;
using KomiteTakip.Entities;
using KomiteTakip.Entities.Depolar;
using MySqlConnector;

namespace KomiteTakip.DAL.MySql;

public class MySqlEtkinlikDeposu : IEtkinlikDeposu
{
    private readonly string _baglantiDizesi;
    private readonly IKomiteDeposu _komiteDeposu;

    public MySqlEtkinlikDeposu(string baglantiDizesi, IKomiteDeposu komiteDeposu)
    {
        _baglantiDizesi = baglantiDizesi;
        _komiteDeposu = komiteDeposu;
    }

    public Etkinlik[] Listele()
    {
        Komite[] komiteler = _komiteDeposu.Listele();
        var etkinlikler = new List<Etkinlik>();
        using var baglanti = new MySqlConnection(_baglantiDizesi);
        baglanti.Open();

        const string sql = "SELECT EtkinlikId, Ad, Tarih, KomiteId, Tur, Tamamlandi " +
                           "FROM Etkinlik ORDER BY EtkinlikId;";
        using var komut = new MySqlCommand(sql, baglanti);
        using var okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            int id = okuyucu.GetInt32(0);
            string ad = okuyucu.GetString(1);
            DateTime tarih = okuyucu.GetDateTime(2);
            Komite? komite = KomiteBul(komiteler, okuyucu.GetInt32(3));
            string tur = okuyucu.GetString(4);
            bool tamamlandi = okuyucu.GetBoolean(5);

            // Hangi alt sınıfın oluşturulacağını Tur sütunu söyler.
            if (komite != null && tur == "Sosyal")
                etkinlikler.Add(new SosyalEtkinlik(id, ad, tarih, komite, tamamlandi));
            else if (komite != null)
                etkinlikler.Add(new EgitimEtkinligi(id, ad, tarih, komite, tamamlandi));
        }
        return etkinlikler.ToArray();
    }

    public void Ekle(Etkinlik etkinlik)
    {
        using var baglanti = new MySqlConnection(_baglantiDizesi);
        baglanti.Open();

        const string sql = "INSERT INTO Etkinlik (Ad, Tarih, KomiteId, Tur, Tamamlandi) " +
                           "VALUES (@ad, @tarih, @komite, @tur, @tamamlandi);";
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@ad", etkinlik.Ad);
        komut.Parameters.AddWithValue("@tarih", etkinlik.Tarih);
        komut.Parameters.AddWithValue("@komite", etkinlik.Komite.Id);
        komut.Parameters.AddWithValue("@tur", etkinlik.TurAdi);
        komut.Parameters.AddWithValue("@tamamlandi", etkinlik.Tamamlandi);
        komut.ExecuteNonQuery();
    }

    public void Guncelle(Etkinlik etkinlik)
    {
        using var baglanti = new MySqlConnection(_baglantiDizesi);
        baglanti.Open();

        const string sql = "UPDATE Etkinlik SET Ad = @ad, Tarih = @tarih, KomiteId = @komite, " +
                           "Tamamlandi = @tamamlandi WHERE EtkinlikId = @id;";
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@ad", etkinlik.Ad);
        komut.Parameters.AddWithValue("@tarih", etkinlik.Tarih);
        komut.Parameters.AddWithValue("@komite", etkinlik.Komite.Id);
        komut.Parameters.AddWithValue("@tamamlandi", etkinlik.Tamamlandi);
        komut.Parameters.AddWithValue("@id", etkinlik.Id);
        komut.ExecuteNonQuery();
    }

    private static Komite? KomiteBul(Komite[] komiteler, int id)
    {
        foreach (Komite komite in komiteler)
        {
            if (komite.Id == id) return komite;
        }
        return null;
    }
}
