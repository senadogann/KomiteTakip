using System.Collections.Generic;
using KomiteTakip.Entities;
using KomiteTakip.Entities.Depolar;
using MySqlConnector;

namespace KomiteTakip.DAL.MySql;

public class MySqlGorevDeposu : IGorevDeposu
{
    private readonly string _baglantiDizesi;
    private readonly IUyeDeposu _uyeDeposu;
    private readonly IEtkinlikDeposu _etkinlikDeposu;

    public MySqlGorevDeposu(string baglantiDizesi, IUyeDeposu uyeDeposu, IEtkinlikDeposu etkinlikDeposu)
    {
        _baglantiDizesi = baglantiDizesi;
        _uyeDeposu = uyeDeposu;
        _etkinlikDeposu = etkinlikDeposu;
    }

    public Gorev[] Listele()
    {
        Uye[] uyeler = _uyeDeposu.Listele();
        Etkinlik[] etkinlikler = _etkinlikDeposu.Listele();
        var gorevler = new List<Gorev>();
        using var baglanti = new MySqlConnection(_baglantiDizesi);
        baglanti.Open();

        const string sql = "SELECT GorevId, Baslik, UyeId, EtkinlikId, SonTarih, Durum " +
                           "FROM Gorev ORDER BY GorevId;";
        using var komut = new MySqlCommand(sql, baglanti);
        using var okuyucu = komut.ExecuteReader();
        while (okuyucu.Read())
        {
            // Tabloda numaralar var; numaralardan Uye ve Etkinlik nesnelerini buluruz.
            Uye? uye = UyeBul(uyeler, okuyucu.GetInt32(2));
            Etkinlik? etkinlik = EtkinlikBul(etkinlikler, okuyucu.GetInt32(3));
            if (uye != null && etkinlik != null)
                gorevler.Add(new Gorev(okuyucu.GetInt32(0), okuyucu.GetString(1), uye, etkinlik,
                                       okuyucu.GetDateTime(4), DurumBul(okuyucu.GetString(5))));
        }
        return gorevler.ToArray();
    }

    public void Ekle(Gorev gorev)
    {
        using var baglanti = new MySqlConnection(_baglantiDizesi);
        baglanti.Open();

        const string sql = "INSERT INTO Gorev (Baslik, UyeId, EtkinlikId, SonTarih, Durum) " +
                           "VALUES (@baslik, @uye, @etkinlik, @tarih, @durum);";
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@baslik", gorev.Baslik);
        komut.Parameters.AddWithValue("@uye", gorev.AtananUye.Id);
        komut.Parameters.AddWithValue("@etkinlik", gorev.Etkinlik.Id);
        komut.Parameters.AddWithValue("@tarih", gorev.SonTarih);
        komut.Parameters.AddWithValue("@durum", gorev.DurumMetni);
        komut.ExecuteNonQuery();
    }

    public void Guncelle(Gorev gorev)
    {
        using var baglanti = new MySqlConnection(_baglantiDizesi);
        baglanti.Open();

        const string sql = "UPDATE Gorev SET Baslik = @baslik, SonTarih = @tarih, Durum = @durum " +
                           "WHERE GorevId = @id;";
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@baslik", gorev.Baslik);
        komut.Parameters.AddWithValue("@tarih", gorev.SonTarih);
        komut.Parameters.AddWithValue("@durum", gorev.DurumMetni);
        komut.Parameters.AddWithValue("@id", gorev.Id);
        komut.ExecuteNonQuery();
    }

    public void Sil(Gorev gorev)
    {
        using var baglanti = new MySqlConnection(_baglantiDizesi);
        baglanti.Open();

        const string sql = "DELETE FROM Gorev WHERE GorevId = @id;";
        using var komut = new MySqlCommand(sql, baglanti);
        komut.Parameters.AddWithValue("@id", gorev.Id);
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

    private static Etkinlik? EtkinlikBul(Etkinlik[] etkinlikler, int id)
    {
        foreach (Etkinlik etkinlik in etkinlikler)
        {
            if (etkinlik.Id == id) return etkinlik;
        }
        return null;
    }

    private static GorevDurumu DurumBul(string metin)
    {
        if (metin == "Atandı") return GorevDurumu.Atandi;
        if (metin == "Devam ediyor") return GorevDurumu.DevamEdiyor;
        return GorevDurumu.Tamamlandi;
    }
}
