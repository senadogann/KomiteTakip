using System.Collections.Generic;
using KomiteTakip.Entities;
using KomiteTakip.Entities.Depolar;
using MySqlConnector;

namespace KomiteTakip.DAL.MySql;

public class MySqlUyeDeposu : IUyeDeposu
{
    private readonly string _baglantiDizesi;
    private readonly IKomiteDeposu _komiteDeposu;

    public MySqlUyeDeposu(string baglantiDizesi, IKomiteDeposu komiteDeposu)
    {
        _baglantiDizesi = baglantiDizesi;
        _komiteDeposu = komiteDeposu;
    }

    public Uye[] Listele()
    {
        Komite[] komiteler = _komiteDeposu.Listele();
        var uyeler = new List<Uye>();
        using var baglanti = new MySqlConnection(_baglantiDizesi);
        baglanti.Open();

        const string sql = "SELECT UyeId, AdSoyad, OgrenciNo, KomiteId, Aktif FROM Uye ORDER BY UyeId;";
        using var komut = new MySqlCommand(sql, baglanti);
        using var okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            // Tabloda komitenin numarası var; numaradan Komite nesnesini buluruz.
            Komite? komite = KomiteBul(komiteler, okuyucu.GetInt32(3));
            if (komite != null)
                uyeler.Add(new Uye(okuyucu.GetInt32(0), okuyucu.GetString(1), okuyucu.GetString(2),
                                   komite, okuyucu.GetBoolean(4)));
        }
        return uyeler.ToArray();
    }

    public void Ekle(Uye uye)
    {
        using var baglanti = new MySqlConnection(_baglantiDizesi);
        baglanti.Open();

        const string sql = "INSERT INTO Uye (AdSoyad, OgrenciNo, KomiteId, Aktif) " +
                           "VALUES (@ad, @no, @komite, @aktif);";
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@ad", uye.AdSoyad);
        komut.Parameters.AddWithValue("@no", uye.OgrenciNo);
        komut.Parameters.AddWithValue("@komite", uye.Komite.Id);
        komut.Parameters.AddWithValue("@aktif", uye.Aktif);
        komut.ExecuteNonQuery();
    }

    public void Guncelle(Uye uye)
    {
        using var baglanti = new MySqlConnection(_baglantiDizesi);
        baglanti.Open();

        const string sql = "UPDATE Uye SET AdSoyad = @ad, KomiteId = @komite, Aktif = @aktif " +
                           "WHERE UyeId = @id;";
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@ad", uye.AdSoyad);
        komut.Parameters.AddWithValue("@komite", uye.Komite.Id);
        komut.Parameters.AddWithValue("@aktif", uye.Aktif);
        komut.Parameters.AddWithValue("@id", uye.Id);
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
