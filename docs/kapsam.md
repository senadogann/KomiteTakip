# Proje kapsamı

## Ana iş akışı

Etkinlik planlanır → hazırlık görevleri üyelere atanır → görevler başlatılıp tamamlanır → etkinlik tamamlanır → üyeler puan verir → sistem tekrar önerisini gösterir.

## Ekranlar

| Ekran | İşlemler |
|---|---|
| Ana ekran | Geciken görevler, üye başına açık görev sayısı |
| Üyeler ve komiteler | Ekle, güncelle, pasife al, aktif et; ada ve komiteye göre ara |
| Görevler | Ata, güncelle, başlat, tamamla, sil; komiteye, duruma ve gecikmeye göre filtrele |
| Etkinlikler ve puanlar | Planla, güncelle, tamamla, puan ver; ada ve duruma göre ara; memnuniyet raporu |

## Temel iş kuralları

| No | Kural | Yeri |
|---|---|---|
| 1 | Bir üyenin en fazla 3 açık görevi olabilir | `GorevServisi.Ata` |
| 2 | Görev Atandı → Devam ediyor → Tamamlandı sırasıyla ilerler | `Gorev.Baslat`, `Gorev.Tamamla` |
| 3 | Sadece tamamlanmış etkinliğe, 1-5 arası, üye başına bir kez puan verilir | `EtkinlikServisi.PuanVer`, `Geribildirim` |
| 4 | Görevin son tarihi etkinlik tarihinden sonra olamaz | `Gorev`, `EtkinlikServisi.Guncelle` |

**Bunları destekleyen kontroller:** Her görev bir etkinliğin hazırlığıdır. Pasif üyeye görev verilmez. Açık görevi olan üye pasife alınmaz. Öğrenci numarası ve komite adı tekrar etmez. Sadece başlamamış görev silinir. Tarihi gelmemiş etkinlik tamamlanmaz.

## Benzer konulardan farkı

Uygulama etkinliğe başvuru almaz ve kontenjan tutmaz. Odağı, topluluk içindeki iş yükünün dağılımı ve etkinlik sonrası değerlendirmedir.

## Kapsam dışı

Kullanıcı girişi ve yetkilendirme, bildirim gönderme, topluluk dışından katılımcı kaydı.
