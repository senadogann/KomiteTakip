# Sınıf ve veri modeli

## Katmanlar

```mermaid
flowchart LR
    UI["KomiteTakip.UI<br>Windows Forms"] -.-> BLL["KomiteTakip.BLL<br>İş kuralları"]
    BLL -.-> DAL["KomiteTakip.DAL<br>Veri erişimi"]
    UI -.-> E["KomiteTakip.Entities<br>Ortak sınıflar"]
    BLL -.-> E
    DAL -.-> E
    DAL -.-> DB[(MySQL)]
```

**Örnek akış:** Görevi ata düğmesi → `GorevServisi.Ata` → üye, tarih ve kural 1 kontrolü → `Gorev` nesnesi (kural 4 burada) → `IGorevDeposu.Ekle` → `IslemSonucu` forma döner → form mesajı yazar ve listeyi yeniler.

## Sınıflar

```mermaid
classDiagram
    class Komite {
        +Id: int [readOnly]
        +Ad: string [readOnly]
    }
    class Uye {
        +AdSoyad: string
        +OgrenciNo: string [readOnly]
        +Aktif: bool
        +PasifeAl() bool
        +AktifEt() bool
    }
    class Gorev {
        +Baslik: string
        +SonTarih: DateTime
        +Durum: GorevDurumu
        +Baslat() bool
        +Tamamla() bool
        +GeciktiMi(bugun) bool
    }
    class Etkinlik {
        <<abstract>>
        +Ad: string
        +Tarih: DateTime
        +Tamamlandi: bool
        +Tamamla() bool
        +OrtalamaPuan(puanlar) double
        +TekrarOnerilirMi(puanlar)* bool
    }
    class SosyalEtkinlik {
        +TekrarOnerilirMi(puanlar) bool
    }
    class EgitimEtkinligi {
        +TekrarOnerilirMi(puanlar) bool
    }
    class Geribildirim {
        +Puan: int [readOnly]
        +TekrarEdilsin: bool [readOnly]
    }
    Komite "1" o-- "0..*" Uye
    Komite "1" -- "0..*" Etkinlik
    Uye "1" -- "0..*" Gorev
    Etkinlik "1" -- "0..*" Gorev
    Etkinlik "1" -- "0..*" Geribildirim
    Uye "1" -- "0..*" Geribildirim
    Etkinlik <|-- SosyalEtkinlik
    Etkinlik <|-- EgitimEtkinligi
```

```mermaid
classDiagram
    class IGorevDeposu {
        <<interface>>
        +Listele()
        +Ekle(gorev)
        +Guncelle(gorev)
        +Sil(gorev)
    }
    IGorevDeposu <|.. BellekGorevDeposu
    IGorevDeposu <|.. MySqlGorevDeposu
    GorevServisi ..> IGorevDeposu
```

Üye, komite, etkinlik ve geri bildirim depoları da aynı düzendedir.

## Tablolar

```mermaid
erDiagram
    Komite ||--o{ Uye : "üyeleri"
    Komite ||--o{ Etkinlik : "sorumlu"
    Uye ||--o{ Gorev : "üstlenir"
    Etkinlik ||--o{ Gorev : "hazırlığı"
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
| `IslemSonucu` | Kuralın reddettiği işlem bir program hatası değil; form sonucu ve açıklamayı birlikte alıyor |
