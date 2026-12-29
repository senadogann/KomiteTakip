using System.Collections.Generic;
using KomiteTakip.Entities;
using KomiteTakip.Entities.Depolar;
using MySqlConnector;

namespace KomiteTakip.DAL.MySql;

public class MySqlKomiteDeposu : IKomiteDeposu
{
    private readonly string _baglantiDizesi;

    public MySqlKomiteDeposu(string baglantiDizesi)
    {
        _baglantiDizesi = baglantiDizesi;
    }

    public Komite[] Listele()
    {
        var komiteler = new List<Komite>();
        using var baglanti = new MySqlConnection(_baglantiDizesi);
        baglanti.Open();

        const string sql = "SELECT KomiteId, Ad FROM Komite ORDER BY KomiteId;";
        using var komut = new MySqlCommand(sql, baglanti);
        using var okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            komiteler.Add(new Komite(okuyucu.GetInt32(0), okuyucu.GetString(1)));
        }
        return komiteler.ToArray();
    }

    public void Ekle(Komite komite)
    {
        using var baglanti = new MySqlConnection(_baglantiDizesi);
        baglanti.Open();

        const string sql = "INSERT INTO Komite (Ad) VALUES (@ad);";
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@ad", komite.Ad);
        komut.ExecuteNonQuery();
    }
}
