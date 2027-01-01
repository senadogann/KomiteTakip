# Kullanım senaryoları ve sonuçları

Senaryolar program açılıp ekranlardan elle denendi. **Gerçekleşen** sütununda ekranda görülen mesaj yazar.

**Başlangıç verisi:** Örnek kayıtlar. 16 görev var. Ayşe D.'nin 3, Mehmet A.'nın 1 açık görevi bulunuyor. Masa Oyunu Gecesi 20.01.2027'de.

| No | Adım | Beklenen | Gerçekleşen | İşlemden sonra kayıtların durumu |
|---|---|---|---|---|
| 1 | Ayşe D.'ye Masa Oyunu Gecesi için son tarihi 15.01.2027 olan görev ata | Ret (kural 1) | "Ayşe D. üyesinin 3 açık görevi var. Yeni görev verilemez." | Yeni görev yok, Ayşe D. 3 açık görevde kaldı |
| 2 | Mehmet A.'ya son tarihi 25.01.2027 olan görev ata | Ret (kural 4) | "Son tarih, etkinlik tarihinden sonra olamaz." | Yeni görev yok, Mehmet A. 1 açık görevde kaldı |
| 3 | Mehmet A.'ya son tarihi 15.01.2027 olan "Deneme" görevini ata | Kabul | "Görev Mehmet A. üyesine atandı. Açık görev: 2/3" | Görev listede, durumu Atandı |
| 4 | Atandı durumundaki "Deneme" görevine Tamamla de | Ret (kural 2) | "Sadece Devam ediyor durumundaki görev tamamlanabilir." | Durum Atandı kaldı |
| 5 | "Deneme" görevine önce Başlat, sonra Tamamla de | Kabul | "Görev tamamlandı." | Durum Tamamlandı, Mehmet A. 1 açık göreve döndü |
| 6 | Karaoke Gecesi'ne Ayşe D. adına ikinci kez puan gir | Ret (kural 3) | "Ayşe D. bu etkinliğe zaten puan vermiş." | 10 puan kaydı kaldı, tekrar isteyen 8/10 |
| 7 | MySQL bağlıyken üye ekle, programı kapatıp yeniden aç | Üye listede kalır | Program yeniden açılınca eklenen üye listede görüldü | Kayıt MySQL'de kaldı |
| 8 | Etkinlik listesinde sırayla Sosyal, Eğitim ve Tüm türler seç | Sosyal 2, Eğitim 1, Tüm türler 3 etkinlik | Üç seçenekte de doğru etkinlikler listelendi | Kayıtlar değişmedi |

**1-6. denemeler:** Sena Doğan, 30.12.2026, kayıt yeri Bellek (deneme kayıtları).

**7. deneme:** Sude Şenol, 30.12.2026, kayıt yeri MySQL (bölüm sunucusu).

**8. deneme:** Sude Şenol, 01.01.2027, kayıt yeri Bellek (deneme kayıtları).
