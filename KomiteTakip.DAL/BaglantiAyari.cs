using System;
using System.IO;
using MySqlConnector;

namespace KomiteTakip.DAL;

public static class BaglantiAyari
{
    // Bağlantı bilgileri koda yazılmaz, yerel ayarlar.txt dosyasından okunur.
    // Dosyada bir satır başlık, altındaki satır değerdir.
    public static string Oku(string dosyaAdi)
    {
        string[] satirlar = File.ReadAllLines(dosyaAdi);
        if (satirlar.Length < 10 || !uint.TryParse(satirlar[3], out uint port))
            throw new ArgumentException("ayarlar.txt dosyasındaki bilgileri doldurun.");

        var ayar = new MySqlConnectionStringBuilder
        {
            Server = satirlar[1].Trim(),
            Port = port,
            Database = satirlar[5].Trim(),
            UserID = satirlar[7].Trim(),
            Password = satirlar[9],
            SslMode = MySqlSslMode.None,
            ConnectionTimeout = 5,
            DefaultCommandTimeout = 5
        };
        return ayar.ConnectionString;
    }

    // Sunucudan gelen ham hata metnini ekranda göstermeyiz.
    public static string HataAciklamasi(Exception hata)
    {
        if (hata is ArgumentException)
            return hata.Message;

        if (hata is MySqlException mysql)
        {
            if (mysql.Number == 1045)
                return "Oturum açılamadı. Kullanıcı adını ve parolayı kontrol edin.";
            if (mysql.Number == 1042)
                return "Bağlantı kurulamadı. Sunucuyu, portu ve ağı kontrol edin.";
            return $"MySQL hatası ({mysql.Number}). İşlem yapılamadı.";
        }

        return "İşlem tamamlanamadı.";
    }
}
