-- Kurgusal örnek kayıtlar. 01_tablolar.sql dosyasından sonra bir kez çalıştırın.
-- Numaralar AUTO_INCREMENT ile 1'den başlar; aşağıdaki sıra bu yüzden önemlidir.

INSERT INTO Komite (Ad) VALUES
    ('Organizasyon'),
    ('Sosyal Medya'),
    ('Sponsorluk'),
    ('AR-GE'),
    ('Sosyal Sorumluluk');

INSERT INTO Uye (AdSoyad, OgrenciNo, KomiteId, Aktif) VALUES
    ('Ayşe D.', '900000001', 1, TRUE),
    ('Mehmet A.', '900000002', 1, TRUE),
    ('Zeynep K.', '900000003', 2, TRUE),
    ('Can E.', '900000004', 3, TRUE),
    ('Elif Y.', '900000005', 4, TRUE),
    ('Burak T.', '900000006', 2, FALSE),
    ('Derya P.', '900000007', 1, TRUE),
    ('Emre Ş.', '900000008', 1, TRUE),
    ('Gizem A.', '900000009', 1, TRUE),
    ('Kerem U.', '900000010', 2, TRUE),
    ('Melis G.', '900000011', 2, TRUE),
    ('Onur Ç.', '900000012', 2, TRUE),
    ('Pelin K.', '900000013', 2, TRUE),
    ('Barış Ö.', '900000014', 3, TRUE),
    ('Ceren A.', '900000015', 3, TRUE),
    ('Deniz K.', '900000016', 3, TRUE),
    ('Furkan Y.', '900000017', 3, TRUE),
    ('Hande B.', '900000018', 4, TRUE),
    ('Kaan D.', '900000019', 4, TRUE),
    ('Merve T.', '900000020', 4, TRUE),
    ('Tolga A.', '900000021', 4, TRUE),
    ('Buse K.', '900000022', 5, TRUE),
    ('Cem A.', '900000023', 5, TRUE),
    ('İrem S.', '900000024', 5, TRUE),
    ('Selin D.', '900000025', 5, TRUE),
    ('Yiğit K.', '900000026', 5, TRUE);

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
    ('Sponsorlarla görüş', 4, 3, '2027-01-09', 'Atandı'),
    ('Hikâye paylaşımlarını planla', 11, 3, '2027-01-13', 'Devam ediyor'),
    ('İkramlık için teklif al', 14, 3, '2027-01-11', 'Devam ediyor'),
    ('Katılım formunu hazırla', 18, 3, '2027-01-06', 'Devam ediyor'),
    ('Anket sorularını yaz', 21, 3, '2026-12-28', 'Atandı'),
    ('Davetli listesini çıkar', 25, 3, '2027-01-07', 'Atandı'),
    ('Sandalye sayısını belirle', 7, 3, '2027-01-16', 'Atandı'),
    ('Ses sistemini ayarla', 8, 1, '2026-12-12', 'Tamamlandı'),
    ('Karaoke duyurusunu paylaş', 12, 1, '2026-12-10', 'Tamamlandı'),
    ('Atölye sunumunu hazırla', 19, 2, '2026-12-20', 'Tamamlandı');

INSERT INTO Geribildirim (EtkinlikId, UyeId, Puan, TekrarEdilsin) VALUES
    (1, 1, 5, TRUE),
    (1, 3, 4, TRUE),
    (1, 4, 4, FALSE),
    (1, 7, 5, TRUE),
    (1, 10, 5, TRUE),
    (1, 13, 3, FALSE),
    (1, 15, 4, TRUE),
    (1, 18, 5, TRUE),
    (1, 22, 4, TRUE),
    (1, 24, 4, TRUE),
    (2, 2, 5, TRUE),
    (2, 5, 4, FALSE),
    (2, 9, 5, TRUE),
    (2, 12, 4, FALSE),
    (2, 16, 5, TRUE),
    (2, 19, 5, TRUE),
    (2, 20, 4, FALSE),
    (2, 26, 4, FALSE);
