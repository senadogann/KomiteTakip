using System;
using System.IO;
using System.Text.Json;
using MySqlConnector;

namespace KomiteTakip.DAL;

/// <summary>Bağlantı bilgilerini koddan değil, yerel ayarlar.json dosyasından okur.</summary>
public static class BaglantiAyari
{
    public static string Oku(string dosyaYolu)
    {
        Ayar? ayar;
        try
        {
            ayar = JsonSerializer.Deserialize<Ayar>(File.ReadAllText(dosyaYolu));
        }
        catch (JsonException)
        {
            throw new InvalidOperationException("ayarlar.json okunamadı. Dosyanın biçimini örnekle karşılaştırın.");
        }

        if (ayar == null || ayar.Sunucu == "" || ayar.VeriTabani == "" || ayar.Kullanici == "")
            throw new InvalidOperationException("ayarlar.json içinde Sunucu, VeriTabani ve Kullanici doldurulmalıdır.");

        var metin = new MySqlConnectionStringBuilder
        {
            Server = ayar.Sunucu,
            Port = ayar.Port,
            Database = ayar.VeriTabani,
            UserID = ayar.Kullanici,
            Password = ayar.Parola,
            ConnectionTimeout = 8
        };
        return metin.ConnectionString;
    }

    private class Ayar
    {
        public string Sunucu { get; set; } = "";
        public uint Port { get; set; } = 3306;
        public string VeriTabani { get; set; } = "";
        public string Kullanici { get; set; } = "";
        public string Parola { get; set; } = "";
    }
}
