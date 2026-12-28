# Sınıf ve veri modeli

## Katmanlar

```mermaid
flowchart LR
    UI[UI: Formlar] --> BLL[BLL: Servisler]
    BLL --> DAL[DAL: Depolar]
    UI --> E[Entities: Modeller ve arayüzler]
    BLL --> E
    DAL --> E
    DAL --> DB[(MySQL)]
```

**Örnek akış:** Görevi ata düğmesi → `GorevServisi.Ata` → üye, tarih ve kural 1 kontrolü → `Gorev` nesnesi (kural 4 burada) → `IGorevDeposu.Ekle` → `IslemSonucu` forma döner → form mesajı yazar ve listeyi yeniler.

## Sınıflar

```mermaid
classDiagram
    class Komite {
        +int Id
        +string Ad
    }
    class Uye {
        +string AdSoyad
        +string OgrenciNo
        +bool Aktif
        +PasifeAl() bool
        +AktifEt() bool
    }
    class Gorev {
        +string Baslik
        +DateTime SonTarih
        +GorevDurumu Durum
        +Baslat() bool
        +Tamamla() bool
        +GeciktiMi(bugun) bool
    }
    class Etkinlik {
        <<abstract>>
        +string Ad
        +DateTime Tarih
        +bool Tamamlandi
        +Tamamla() bool
        +TekrarOnerilirMi(liste)* bool
    }
    class SosyalEtkinlik
    class EgitimEtkinligi
    class Geribildirim {
        +int Puan
        +bool TekrarEdilsin
    }
    Komite "1" --> "0..*" Uye
    Komite "1" --> "0..*" Etkinlik
    Uye "1" --> "0..*" Gorev
    Etkinlik "0..1" --> "0..*" Gorev
    Etkinlik "1" --> "0..*" Geribildirim
    Uye "1" --> "0..*" Geribildirim
    Etkinlik <|-- SosyalEtkinlik
    Etkinlik <|-- EgitimEtkinligi
```

```mermaid
classDiagram
    class IGorevDeposu {
        <<interface>>
        +Listele()
        +Bul(id)
        +Ekle(gorev)
        +Guncelle(gorev)
        +Sil(id)
    }
    class MySqlDepo {
        <<abstract>>
        #Sorgula()
        #Calistir()
    }
    IGorevDeposu <|.. BellekGorevDeposu
    IGorevDeposu <|.. MySqlGorevDeposu
    MySqlDepo <|-- MySqlGorevDeposu
    GorevServisi --> IGorevDeposu
```

Üye, komite, etkinlik ve geri bildirim depoları da aynı düzendedir.

## Tablolar

```mermaid
erDiagram
    Komite ||--o{ Uye : "üyeleri"
    Komite ||--o{ Etkinlik : "sorumlu"
    Uye ||--o{ Gorev : "üstlenir"
    Etkinlik |o--o{ Gorev : "hazırlığı"
    Etkinlik ||--o{ Geribildirim : "alır"
    Uye ||--o{ Geribildirim : "verir"
    Komite {
        int KomiteId PK
        varchar Ad UK
    }
    Uye {
        int UyeId PK
        varchar AdSoyad
        varchar OgrenciNo UK
        int KomiteId FK
        tinyint Aktif
    }
    Etkinlik {
        int EtkinlikId PK
        varchar Ad
        date Tarih
        int KomiteId FK
        varchar Tur
        tinyint Tamamlandi
    }
    Gorev {
        int GorevId PK
        varchar Baslik
        int UyeId FK
        int EtkinlikId FK
        date SonTarih
        varchar Durum
    }
    Geribildirim {
        int GeribildirimId PK
        int EtkinlikId FK
        int UyeId FK
        int Puan
        tinyint TekrarEdilsin
    }
```

## Tasarım kararları

| Karar | Gerekçe |
|---|---|
| `Durum`, `Aktif` ve `Tamamlandi` alanlarında `private set` | Bu değerler sadece kuralı uygulayan metotlarla değişsin |
| `Etkinlik` soyut, iki alt sınıfı var | "Tekrar yapılsın mı?" ölçütü türe göre değişiyor: Sosyal için ortalama en az 4; Eğitim için ortalama en az 3,5 ve tekrar isteyenler yarıdan fazla |
| Depo arayüzleri | Servis, kaydın bellekte mi MySQL'de mi tutulduğunu bilmiyor; ikisi de aynı kurallarla çalışıyor |
| `MySqlDepo` taban sınıfı | Bağlantı açma ve sorgu çalıştırma kodu beş depoda tekrar etmesin |
| `IslemSonucu` | Kuralın reddettiği işlem bir program hatası değil; form sonucu ve açıklamayı birlikte alıyor |
