-- Kurgusal örnek kayıtlar. 01_tablolar.sql çalıştıktan sonra, boş tablolara bir kez çalıştırın.
-- Tarihler bugüne göre hesaplanır; böylece örnekler her zaman anlamlı kalır.
SET NAMES utf8mb4;

INSERT INTO Komite (KomiteId, Ad) VALUES
    (1, 'Organizasyon'), (2, 'Sosyal Medya'), (3, 'Sponsorluk'), (4, 'AR-GE');

INSERT INTO Uye (UyeId, AdSoyad, OgrenciNo, KomiteId, Aktif) VALUES
    (1, 'Ayşe Örnek',    '900000001', 1, 1),
    (2, 'Mehmet Deneme', '900000002', 1, 1),
    (3, 'Zeynep Kurgu',  '900000003', 2, 1),
    (4, 'Can Test',      '900000004', 3, 1),
    (5, 'Elif Taslak',   '900000005', 4, 1),
    (6, 'Burak Eski',    '900000006', 2, 0);

INSERT INTO Etkinlik (EtkinlikId, Ad, Tarih, KomiteId, Tur, Tamamlandi) VALUES
    (1, 'Karaoke Gecesi',      DATE_SUB(CURDATE(), INTERVAL 14 DAY), 1, 'Sosyal', 1),
    (2, 'Yapay Zekâ Atölyesi', DATE_SUB(CURDATE(), INTERVAL 7 DAY),  4, 'Egitim', 1),
    (3, 'Masa Oyunu Gecesi',   DATE_ADD(CURDATE(), INTERVAL 10 DAY), 1, 'Sosyal', 0);

INSERT INTO Gorev (Baslik, UyeId, EtkinlikId, SonTarih, Durum) VALUES
    ('Mekânla görüş',              1, 3,    DATE_ADD(CURDATE(), INTERVAL 3 DAY),  'DevamEdiyor'),
    ('Oyun listesini hazırla',     1, 3,    DATE_ADD(CURDATE(), INTERVAL 5 DAY),  'Atandi'),
    ('Malzeme listesi çıkar',      1, 3,    DATE_ADD(CURDATE(), INTERVAL 6 DAY),  'Atandi'),
    ('Masa düzenini planla',       2, 3,    DATE_ADD(CURDATE(), INTERVAL 8 DAY),  'Atandi'),
    ('Karaoke videosunu düzenle',  3, NULL, DATE_SUB(CURDATE(), INTERVAL 2 DAY),  'DevamEdiyor'),
    ('Karaoke afişini hazırla',    3, 1,    DATE_SUB(CURDATE(), INTERVAL 20 DAY), 'Tamamlandi'),
    ('Sponsor dosyasını güncelle', 4, NULL, DATE_ADD(CURDATE(), INTERVAL 4 DAY),  'Atandi');

INSERT INTO Geribildirim (EtkinlikId, UyeId, Puan, TekrarEdilsin) VALUES
    (1, 1, 5, 1), (1, 3, 4, 1), (1, 4, 4, 0),
    (2, 2, 5, 1), (2, 5, 4, 0);
