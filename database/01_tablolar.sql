-- Topluluk Komite Görev ve Etkinlik Takip Sistemi: tablolar
-- Boş bir MySQL 8 veritabanı seçiliyken bir kez çalıştırın.

CREATE TABLE Komite (
    KomiteId INT NOT NULL AUTO_INCREMENT,
    Ad VARCHAR(100) NOT NULL,
    PRIMARY KEY (KomiteId),
    CONSTRAINT uq_komite_ad UNIQUE (Ad)
) ENGINE=InnoDB
  DEFAULT CHARACTER SET utf8mb4
  COLLATE utf8mb4_0900_ai_ci;

-- FOREIGN KEY: Uye.KomiteId, Komite tablosunda gerçekten olan bir numara olmalıdır.
CREATE TABLE Uye (
    UyeId INT NOT NULL AUTO_INCREMENT,
    AdSoyad VARCHAR(100) NOT NULL,
    OgrenciNo VARCHAR(20) NOT NULL,
    KomiteId INT NOT NULL,
    Aktif BOOLEAN NOT NULL,
    PRIMARY KEY (UyeId),
    CONSTRAINT uq_uye_ogrencino UNIQUE (OgrenciNo),
    FOREIGN KEY (KomiteId) REFERENCES Komite (KomiteId)
) ENGINE=InnoDB
  DEFAULT CHARACTER SET utf8mb4
  COLLATE utf8mb4_0900_ai_ci;

CREATE TABLE Etkinlik (
    EtkinlikId INT NOT NULL AUTO_INCREMENT,
    Ad VARCHAR(100) NOT NULL,
    Tarih DATE NOT NULL,
    KomiteId INT NOT NULL,
    Tur VARCHAR(20) NOT NULL,
    Tamamlandi BOOLEAN NOT NULL,
    PRIMARY KEY (EtkinlikId),
    FOREIGN KEY (KomiteId) REFERENCES Komite (KomiteId)
) ENGINE=InnoDB
  DEFAULT CHARACTER SET utf8mb4
  COLLATE utf8mb4_0900_ai_ci;

CREATE TABLE Gorev (
    GorevId INT NOT NULL AUTO_INCREMENT,
    Baslik VARCHAR(100) NOT NULL,
    UyeId INT NOT NULL,
    EtkinlikId INT NOT NULL,
    SonTarih DATE NOT NULL,
    Durum VARCHAR(20) NOT NULL,
    PRIMARY KEY (GorevId),
    FOREIGN KEY (UyeId) REFERENCES Uye (UyeId),
    FOREIGN KEY (EtkinlikId) REFERENCES Etkinlik (EtkinlikId)
) ENGINE=InnoDB
  DEFAULT CHARACTER SET utf8mb4
  COLLATE utf8mb4_0900_ai_ci;

-- KURAL 3: Bir üye bir etkinliğe tek puan verebilir (UNIQUE).
CREATE TABLE Geribildirim (
    GeribildirimId INT NOT NULL AUTO_INCREMENT,
    EtkinlikId INT NOT NULL,
    UyeId INT NOT NULL,
    Puan INT NOT NULL,
    TekrarEdilsin BOOLEAN NOT NULL,
    PRIMARY KEY (GeribildirimId),
    CONSTRAINT uq_geribildirim UNIQUE (EtkinlikId, UyeId),
    FOREIGN KEY (EtkinlikId) REFERENCES Etkinlik (EtkinlikId),
    FOREIGN KEY (UyeId) REFERENCES Uye (UyeId)
) ENGINE=InnoDB
  DEFAULT CHARACTER SET utf8mb4
  COLLATE utf8mb4_0900_ai_ci;
