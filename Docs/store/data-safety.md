# Data Safety formu — cevap önerileri

Dayanak: release AAB'nin manifest'i (`bundletool dump manifest`) ve kod incelemesi (bkz. `Docs/RELEASE_REPORT.md`).
- İzinler: **hiç yok**. Manifest'te tek bir `uses-permission` satırı bile bulunmuyor; internet izni de yok.
- Üçüncü taraf SDK: **yok** (reklam, analitik, Firebase, crash reporting yok; Unity Analytics/Cloud Diagnostics kapalı).
- Kayıt: PlayerPrefs, yalnızca cihaz üzerinde.

| Soru | Cevap |
|---|---|
| Uygulamanız gerekli kullanıcı verisi türlerinden herhangi birini topluyor veya paylaşıyor mu? | **Hayır** |
| (Hayır dendiğinde form burada biter) | — |
| Gizlilik politikası URL'si | https://tunc-gamze.github.io/tungame-privacy/tilt-maze/ |

Neden "Hayır": Google'ın tanımına göre "toplama", verinin cihazdan dışarı aktarılmasıdır. Oyun ilerlemesi yalnızca cihazda kalır ve uygulamanın internet izni bile yoktur. Sensör verisi cihazda anlık işlenip atılır.

Hesap silme bölümü: Oyunda hesap oluşturma olmadığı için geçerli değil.

**Dikkat:** İleride reklam (ör. AdMob), analitik, Unity Gaming Services veya bulut kaydı eklenirse bu cevaplar değişir (cihaz kimliği, uygulama etkileşimleri, çökme kayıtları vb. beyan edilmelidir).
