# Play Console adım adım yayın rehberi

Bu rehber, 4 oyunun tamamı hazır olduğunda hesabı açıp yayınlamak için yazıldı. Kurallar 11 Kasım 2026 itibarıyla resmi Play Console Yardım sayfalarından kontrol edildi; hesap açmadan önce bağlantılardan tekrar bakın.

## 0. Yayın öncesi (hesap açmadan önce)
- [ ] 4 oyunun hepsinde emülatör testleri tamam
- [ ] Gerçek bir Android telefonda her oyunun testi (özellikle Tilt Maze'in eğim kontrolü)
- [ ] Her oyun için upload keystore oluşturuldu ve yedeklendi (`Docs/IMZALAMA.md`)
- [ ] Gizlilik politikaları herkese açık bir URL'de (ör. GitHub Pages)
- [ ] Geliştirici iletişim e-postası (Play'de herkese görünür) hazır
- [ ] **12 kapalı test kullanıcısı** listesi hazır (aile, arkadaş; Gmail adresleri ve Android telefonları olmalı)

## 1. Geliştirici hesabı
1. https://play.google.com/console/signup adresine gidin. Bunun için ayrı bir Google hesabı kullanmanız önerilir.
2. Hesap türü: **Kişisel** (şirketiniz ve D-U-N-S numaranız varsa **Kuruluş** seçin; kuruluş hesapları aşağıdaki 12 test kullanıcısı şartından muaftır).
3. Tek seferlik **25 USD** kayıt ücretini ödeyin. 18 yaşından büyük olmanız gerekir.
4. Kimlik doğrulama: yasal ad ve adres (Google Payments profili), resmi kimlik. İletişim e-postası ve telefon tek kullanımlık kodla doğrulanır.
5. **Android cihaz doğrulaması:** Kişisel hesaplar, yayınlamadan önce Play Console mobil uygulamasıyla bir Android cihaza erişimlerini doğrulamalıdır.
6. **Android geliştirici doğrulaması (2026):** 30 Eylül 2026'dan itibaren tüm paket adlarının hesaba kayıtlı olması gerekiyor. Play Console sizi yönlendirir; `com.tuncgames.tiltmaze` ve diğer oyunların paket adlarını kaydedin.

Kaynaklar: [Hesap için gereken bilgiler](https://support.google.com/googleplay/android-developer/answer/13628312?hl=en) · [Paket adı kaydı](https://support.google.com/googleplay/android-developer/answer/16984799?hl=en)

## 2. Uygulama oluşturma
Play Console → **Uygulama oluştur**:
- Uygulama adı: `Tilt Maze: Eğ ve Bul` · Varsayılan dil: Türkçe (tr-TR)
- Uygulama veya oyun: **Oyun** · Ücretsiz / ücretli: **Ücretsiz** (sonradan ücretliye çevrilemez)
- Geliştirici Programı Politikaları ve ABD ihracat yasaları beyanlarını onaylayın.

## 3. Uygulama içeriği (Kontrol paneli → "Uygulamanızı ayarlayın")
| Bölüm | Kaynak dosya |
|---|---|
| Gizlilik politikası | `Docs/store/privacy-policy.md` (yayınladığınız URL) |
| Uygulama erişimi | Tüm işlevler kısıtlamasız |
| Reklamlar | Hayır, reklam içermiyor |
| İçerik derecelendirmesi | `Docs/store/content-rating-iarc.md` |
| Hedef kitle | `Docs/store/content-rating-iarc.md` → "Hedef kitle" |
| Veri güvenliği | `Docs/store/data-safety.md` |
| Devlet / finans / sağlık uygulaması | Hayır |

## 4. Mağaza kaydı
Mağazada görünme → Ana mağaza kaydı: metinler `Docs/store/store-listing.md`, ikon `icon-512.png`, öne çıkan görsel `feature-graphic.png`, telefon ekran görüntüleri `Docs/store/screenshots/`. İngilizce çeviri: "Çeviri ekle" → en-US.
Mağaza ayarları: Kategori **Bulmaca**, iletişim e-postası.

## 5. Release AAB'yi hazırlama
1. `key.properties` hazır olsun (`Docs/IMZALAMA.md`).
2. Unity'de **Tools → Android → Build Release AAB**, ya da `Docs/RELEASE_REPORT.md` içindeki komut satırı.
3. Çıktı: `Builds/Android/TiltMaze-1.0.0.aab`. İmzanın `CN=TuncGames` olduğunu doğrulayın.
4. Sonraki her yüklemede `AndroidRelease.cs` içindeki `VersionCode` değerini 1 artırın (2, 3, …) ve `VersionName`'i güncelleyin.

## 6. Dahili test (internal testing): hızlı kontrol
Test → Dahili test → Yeni sürüm oluştur → AAB'yi yükleyin. Play App Signing'i onaylayın (Google'ın oluşturduğu anahtar). Test kullanıcısı olarak kendi e-postanızı ekleyin, katılım bağlantısıyla telefonunuza kurun. İnceleme genelde dakikalar sürer. Pre-launch report (yayın öncesi rapor) sonuçlarını inceleyin.

## 7. Kapalı test: kişisel hesaplar için zorunlu
13 Kasım 2023'ten sonra açılmış **kişisel** hesaplarda üretime geçmeden önce:
- En az **12 test kullanıcısı** kapalı teste katılmış olmalı (opt-in),
- bu kullanıcılar **son 14 gün boyunca kesintisiz** katılımda kalmalı.
- Sonra Kontrol paneli → **Üretim erişimi için başvur**. Uygulama ve test hakkındaki soruları cevaplayın. İnceleme genelde 7 gün veya daha kısa sürer.

Adımlar: Test → Kapalı test → yeni kanal (ör. "alpha") → test kullanıcılarını e-posta listesiyle ekleyin → AAB yükleyin → incelemeye gönderin → katılım bağlantısını test kullanıcılarına gönderin. Kullanıcıların bağlantıdan "Test kullanıcısı ol" demesi ve oyunu Play'den kurması gerekir.

İpucu: 4 oyunu aynı anda kapalı teste alıp aynı 12+ kişilik ekibi tüm oyunlarda kullanabilirsiniz. Testçilerin oyunları gerçekten oynaması ve geri bildirim vermesi başvurunun onaylanma şansını artırır. Testçi sayısını 15–20 tutmak, bırakanlara karşı güvenlik payı sağlar.

Kaynak: [Yeni kişisel hesaplar için test şartları](https://support.google.com/googleplay/android-developer/answer/14151465?hl=en)

## 8. Üretim (production) yayını
Üretim erişimi verildikten sonra: Üretim → Ülkeler/bölgeler seçin → Yeni sürüm → aynı ya da daha yeni AAB (versionCode daha büyük olmalı) → sürüm notları (tr-TR, en-US) → **Kademeli yayın** ile %20 gibi küçük bir oranla başlamanız önerilir → İncelemeye gönder. İlk inceleme birkaç gün sürebilir.

## 9. Yayından sonra
- Android vitals: çökme ve ANR oranlarını takip edin.
- Her yıl Ağustos sonunda yeni targetSdk şartı gelir; yılda en az bir güncelleme planlayın.
- 16 KB sayfa boyutu: Unity 6.3 ile karşılanıyor. Yeni bir native eklenti eklerseniz yeniden kontrol edin.
