-- Topluluk Komite Görev ve Etkinlik Takip Sistemi: tablolar
-- Boş bir MySQL 8 veritabanı seçiliyken çalıştırın.

CREATE TABLE Komite (
    KomiteId INT AUTO_INCREMENT PRIMARY KEY,
    Ad       VARCHAR(100) NOT NULL,
    CONSTRAINT UQ_Komite_Ad UNIQUE (Ad)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4 COLLATE = utf8mb4_unicode_ci;

CREATE TABLE Uye (
    UyeId     INT AUTO_INCREMENT PRIMARY KEY,
    AdSoyad   VARCHAR(150) NOT NULL,
    OgrenciNo VARCHAR(20)  NOT NULL,
    KomiteId  INT          NOT NULL,
    Aktif     TINYINT(1)   NOT NULL DEFAULT 1,
    CONSTRAINT UQ_Uye_OgrenciNo UNIQUE (OgrenciNo),
    CONSTRAINT FK_Uye_Komite FOREIGN KEY (KomiteId) REFERENCES Komite (KomiteId)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4 COLLATE = utf8mb4_unicode_ci;

CREATE TABLE Etkinlik (
    EtkinlikId INT AUTO_INCREMENT PRIMARY KEY,
    Ad         VARCHAR(150) NOT NULL,
    Tarih      DATE         NOT NULL,
    KomiteId   INT          NOT NULL,
    Tur        VARCHAR(10)  NOT NULL,
    Tamamlandi TINYINT(1)   NOT NULL DEFAULT 0,
    CONSTRAINT FK_Etkinlik_Komite FOREIGN KEY (KomiteId) REFERENCES Komite (KomiteId),
    CONSTRAINT CK_Etkinlik_Tur CHECK (Tur IN ('Sosyal', 'Egitim'))
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4 COLLATE = utf8mb4_unicode_ci;

CREATE TABLE Gorev (
    GorevId    INT AUTO_INCREMENT PRIMARY KEY,
    Baslik     VARCHAR(200) NOT NULL,
    UyeId      INT          NOT NULL,
    EtkinlikId INT          NULL,              -- etkinliğe bağlı olmayan görev olabilir
    SonTarih   DATE         NOT NULL,
    Durum      VARCHAR(20)  NOT NULL DEFAULT 'Atandi',
    CONSTRAINT FK_Gorev_Uye FOREIGN KEY (UyeId) REFERENCES Uye (UyeId),
    CONSTRAINT FK_Gorev_Etkinlik FOREIGN KEY (EtkinlikId) REFERENCES Etkinlik (EtkinlikId),
    CONSTRAINT CK_Gorev_Durum CHECK (Durum IN ('Atandi', 'DevamEdiyor', 'Tamamlandi'))
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4 COLLATE = utf8mb4_unicode_ci;

CREATE TABLE Geribildirim (
    GeribildirimId INT AUTO_INCREMENT PRIMARY KEY,
    EtkinlikId     INT        NOT NULL,
    UyeId          INT        NOT NULL,
    Puan           INT        NOT NULL,
    TekrarEdilsin  TINYINT(1) NOT NULL,
    CONSTRAINT FK_Geribildirim_Etkinlik FOREIGN KEY (EtkinlikId) REFERENCES Etkinlik (EtkinlikId),
    CONSTRAINT FK_Geribildirim_Uye FOREIGN KEY (UyeId) REFERENCES Uye (UyeId),
    CONSTRAINT UQ_Geribildirim UNIQUE (EtkinlikId, UyeId),   -- kural 3: üye başına bir puan
    CONSTRAINT CK_Geribildirim_Puan CHECK (Puan BETWEEN 1 AND 5)
) ENGINE = InnoDB DEFAULT CHARSET = utf8mb4 COLLATE = utf8mb4_unicode_ci;
