# Topluluk Komite Görev ve Etkinlik Takip Sistemi

IYZ2209 Nesne Yönelimli Programlama dönem projesi, Grup G19, 2026-2027 Güz

## Amaç

Öğrenci topluluklarında görevler genelde mesaj gruplarından dağıtılıyor. Kimin üzerinde kaç iş olduğu, hangi işin geciktiği ve bir etkinliğin tekrar yapılmaya değip değmediği görülemiyor. Bu uygulama görevleri üyelere dengeli dağıtır, durumlarını izler ve etkinliklere verilen puanlardan "tekrar yapılsın mı?" önerisi çıkarır.

**Kullanıcılar:** topluluk başkanı, başkan yardımcıları ve komite başkanları.

**Üyeler:** Sena Doğan, Sude Şenol

**Proje panosu:** https://github.com/users/senadogann/projects/1

## Kullanılan sürümler

- .NET 8, C# ve Windows Forms (Windows gerekir)
- MySQL 8.0
- MySqlConnector 3.1.0 (NuGet, ilk derlemede kendiliğinden iner)

## Kurulum

1. Depoyu klonlayın ve `KomiteTakip.sln` dosyasını Visual Studio 2022 ile açın.
2. MySQL'de boş bir veritabanı oluşturup seçin:
   ```sql
   CREATE DATABASE komitetakip CHARACTER SET utf8mb4 COLLATE utf8mb4_0900_ai_ci;
   USE komitetakip;
   ```
   Bölüm sunucusunu kullanıyorsanız size verilen veritabanını seçin.
3. Sırasıyla `database/01_tablolar.sql` ve `database/02_ornek_veri.sql` betiklerini çalıştırın.
4. `KomiteTakip.UI/ayarlar.ornek.txt` dosyasını aynı klasöre `ayarlar.txt` adıyla kopyalayın. Her başlığın **altındaki** satıra değerini yazın:

   | Başlık | Altına ne yazılır |
   |---|---|
   | Sunucu | Sunucu adresi, kendi bilgisayarınızda `localhost` |
   | Port | Genelde `3306` |
   | Veritabanı | Örneğin `komitetakip` |
   | Kullanıcı, Parola | MySQL kullanıcı bilgileriniz |

   `ayarlar.txt` `.gitignore` içindedir, depoya gönderilmez.
5. `KomiteTakip.UI` projesini başlangıç projesi yapıp F5 ile çalıştırın. Ana ekranın altında **Kayıt yeri: MySQL** yazmalıdır.

`ayarlar.txt` yoksa program örnek kayıtlarla **bellekte** açılır ve bunu ana ekranda yazar. Bu mod sadece deneme içindir, kayıtlar program kapanınca silinir.

## Kısa kullanım

1. **Üyeler ve komiteler:** Komite ve üye ekleyin. Ayrılan üyeyi silmek yerine pasife alın.
2. **Etkinlikler ve puanlar:** Etkinliği planlayın.
3. **Görevler:** Hazırlık işlerini üyelere atayın, sonra Başlat ve Tamamla ile ilerletin.
4. Etkinlik günü gelince **Etkinliği tamamla** düğmesine basın, üyelerin puanlarını girin ve öneriyi okuyun.

## Klasörler

| Yer | İçerik |
|---|---|
| `KomiteTakip.UI` | Formlar: girdiyi alır, servisi çağırır, sonucu gösterir |
| `KomiteTakip.BLL` | Servisler: iş kuralları |
| `KomiteTakip.DAL` | Bellek ve MySQL depoları |
| `KomiteTakip.Entities` | Model sınıfları ve depo arayüzleri |
| `database` | Tablo ve örnek veri betikleri |
| `docs` | Proje raporu, tanıtım videosu, kapsam, şemalar, senaryo sonuçları, eksikler ve kaynaklar |
