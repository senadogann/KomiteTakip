-- Kurgusal örnek kayıtlar. 01_tablolar.sql dosyasından sonra bir kez çalıştırın.
-- Numaralar AUTO_INCREMENT ile 1'den başlar; aşağıdaki sıra bu yüzden önemlidir.

INSERT INTO Komite (Ad) VALUES
    ('Organizasyon'), ('Sosyal Medya'), ('Sponsorluk'), ('AR-GE');

INSERT INTO Uye (AdSoyad, OgrenciNo, KomiteId, Aktif) VALUES
    ('Ayşe Örnek', '900000001', 1, TRUE),
    ('Mehmet Deneme', '900000002', 1, TRUE),
    ('Zeynep Kurgu', '900000003', 2, TRUE),
    ('Can Test', '900000004', 3, TRUE),
    ('Elif Taslak', '900000005', 4, TRUE),
    ('Burak Eski', '900000006', 2, FALSE);

INSERT INTO Etkinlik (Ad, Tarih, KomiteId, Tur, Tamamlandi) VALUES
    ('Karaoke Gecesi', '2026-12-15', 1, 'Sosyal', TRUE),
    ('Yapay Zekâ Atölyesi', '2026-12-22', 4, 'Eğitim', TRUE),
    ('Masa Oyunu Gecesi', '2027-01-20', 1, 'Sosyal', FALSE);

INSERT INTO Gorev (Baslik, UyeId, EtkinlikId, SonTarih, Durum) VALUES
    ('Mekânla görüş', 1, 3, '2027-01-08', 'Devam ediyor'),
    ('Oyun listesini hazırla', 1, 3, '2027-01-10', 'Atandı'),
    ('Malzeme listesi çıkar', 1, 3, '2027-01-12', 'Atandı'),
    ('Masa düzenini planla', 2, 3, '2027-01-15', 'Atandı'),
    ('Duyuru afişini hazırla', 3, 3, '2026-12-27', 'Devam ediyor'),
    ('Karaoke afişini hazırla', 3, 1, '2026-12-09', 'Tamamlandı'),
    ('Sponsorlarla görüş', 4, 3, '2027-01-09', 'Atandı');

INSERT INTO Geribildirim (EtkinlikId, UyeId, Puan, TekrarEdilsin) VALUES
    (1, 1, 5, TRUE),
    (1, 3, 4, TRUE),
    (1, 4, 4, FALSE),
    (2, 2, 5, TRUE),
    (2, 5, 4, FALSE);
