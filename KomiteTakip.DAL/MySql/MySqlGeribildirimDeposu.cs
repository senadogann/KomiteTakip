using System.Collections.Generic;
using KomiteTakip.Entities;
using KomiteTakip.Entities.Depolar;
using MySqlConnector;

namespace KomiteTakip.DAL.MySql;

public class MySqlGeribildirimDeposu : IGeribildirimDeposu
{
    private readonly string _baglantiDizesi;
    private readonly IUyeDeposu _uyeDeposu;

    public MySqlGeribildirimDeposu(string baglantiDizesi, IUyeDeposu uyeDeposu)
    {
        _baglantiDizesi = baglantiDizesi;
        _uyeDeposu = uyeDeposu;
    }

    public Geribildirim[] Listele(Etkinlik etkinlik)
    {
        Uye[] uyeler = _uyeDeposu.Listele();
        var puanlar = new List<Geribildirim>();
        using var baglanti = new MySqlConnection(_baglantiDizesi);
        baglanti.Open();

        const string sql = "SELECT GeribildirimId, EtkinlikId, UyeId, Puan, TekrarEdilsin " +
                           "FROM Geribildirim WHERE EtkinlikId = @etkinlik ORDER BY GeribildirimId;";
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@etkinlik", etkinlik.Id);
        using var okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            Uye? uye = UyeBul(uyeler, okuyucu.GetInt32(2));
            if (uye != null)
                puanlar.Add(new Geribildirim(okuyucu.GetInt32(0), okuyucu.GetInt32(1), uye,
                                             okuyucu.GetInt32(3), okuyucu.GetBoolean(4)));
        }
        return puanlar.ToArray();
    }

    public void Ekle(Geribildirim puan)
    {
        using var baglanti = new MySqlConnection(_baglantiDizesi);
        baglanti.Open();

        const string sql = "INSERT INTO Geribildirim (EtkinlikId, UyeId, Puan, TekrarEdilsin) " +
                           "VALUES (@etkinlik, @uye, @puan, @tekrar);";
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@etkinlik", puan.EtkinlikId);
        komut.Parameters.AddWithValue("@uye", puan.Uye.Id);
        komut.Parameters.AddWithValue("@puan", puan.Puan);
        komut.Parameters.AddWithValue("@tekrar", puan.TekrarEdilsin);
        komut.ExecuteNonQuery();
    }

    private static Uye? UyeBul(Uye[] uyeler, int id)
    {
        foreach (Uye uye in uyeler)
        {
            if (uye.Id == id) return uye;
        }
        return null;
    }
}
