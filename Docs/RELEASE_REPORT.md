# Tilt Maze — Google Play hazırlık raporu (v1.0.0)

Tarih: 11 Kasım 2026 · Dal: `release/play-prep` · Test cihazı: Pixel 6 AVD (Android 16 / API 36, x86_64, ARM çevirisi var)

## 1. Yapılan değişiklikler
| Alan | Değişiklik |
|---|---|
| Motor | Unity 2021.3.16f1 → **Unity 6000.3.28f1 (6.3 LTS)**. Eski sürüm targetSdk 36 hedefleyemiyordu, 16 KB sayfa boyutunu desteklemiyordu ve CVE-2025-59489 güvenlik açığından etkileniyordu. API güncelleyici `Rigidbody.velocity` çağrılarını `linearVelocity` olarak değiştirdi. |
| Kimlik | applicationId `com.tuncgames.tiltmaze`, şirket `TuncGames`, simge altındaki ad `Tilt Maze`, versionName `1.0.0`, versionCode `1` |
| SDK | minSdk **25** (Android 7.1, Unity 6.3'ün desteklediği en düşük seviye), targetSdk/compileSdk **36** (31 Ağustos 2026'dan beri Play'de zorunlu) |
| Derleme | IL2CPP; ARMv7 + ARM64 + x86_64 (Chromebook'lar için). R8 kod küçültme ve `shrinkResources` açık, mapping dosyası üretiliyor. Managed stripping: Low. |
| İmzalama | `launcherTemplate.gradle`, repo dışındaki `key.properties` dosyasını okuyor. Dosya yoksa build debug anahtarıyla imzalanır ve uyarı yazılır (bkz. `Docs/IMZALAMA.md`). |
| Manifest | İzin **yok**. İvmeölçer `required="true"`: sensörsüz cihazlar oyunu Play'de görmez. Yön yalnızca yatay (landscapeLeft). |
| İçerik | 8 → **20 bölüm** (12 yeni bölüm, bunların 4'ü zamanlı coin bölümü). Statik ve zamanlı bölümlerde en kısa yol uzunluğu her bölümde artıyor. Build, bölüm sayısı 20 değilse hata veriyor. |
| Oynanış hatası | Duvar dibinden geçen top koridorun ortasındaki coin'i toplayamıyordu. Coin'in toplanma alanı 0,5 birime büyütüldü; görünümü değişmedi. |
| Geri tuşu | Ana menüde uygulamadan çıkar, oyunda duraklat/devam ettirir, sonuç ve hata ekranında ana menüye döner. |
| Log | Release build yalnızca uyarı ve hata logluyor. Eski "Goal reached" logu kaldırıldı. |
| Görseller | Adaptive ikon (ön ve arka katman), logolu splash ekranı (Unity logosu kapalı), 512 px store ikonu, 1024×500 öne çıkan görsel (`Tools/Make-StoreArt.py`) |
| Diğer | `runInBackground` kapalı, eski Gradle 4 şablonları silindi, keystore ve `key.properties` `.gitignore`'da |

## 2. Doğrulamalar
- **Manifest** (`bundletool dump manifest`): `uses-permission` yok · minSdk 25 · targetSdk 36 · versionCode 1 · versionName 1.0.0
- **16 KB:** Tüm 64-bit `.so` dosyalarının LOAD hizalaması `0x4000` (16 KB). ARMv7'deki `libc++_shared.so` 4 KB hizalı, ancak 16 KB şartı yalnızca 64-bit için geçerli.
- **Üçüncü taraf SDK:** Yok. DOTween projede duruyor ama kullanılmıyor; native kodu yok. Unity Analytics ve Cloud Diagnostics kapalı.
- **İnternet:** Kullanılmıyor, izin de yok. Çevrimdışı çalışıyor.
- **İndirme boyutu** (bundletool, ABI başına): arm64 ≈ 19,7 MB · armv7 ≈ 18,4 MB · x86_64 ≈ 20,6 MB
- **Soğuk açılış** (emülatör, `am start -W`): ~2,6–5,7 sn (splash dahil)
- **Veri testleri:** `Tools/Test-GameplayData.ps1` → 30 + 254.452 + 29.107 kontrol geçti (20 bölümün erişilebilirliği, zorluk sırası, zamanlı coin döngüleri)

## 3. Pixel 6 emülatör test sonuçları
Debug = development APK · Release = AAB → bundletool → APK (son build)

| # | Senaryo | Debug | Release | Not |
|---|---|---|---|---|
| 1 | İlk açılış (temiz kurulum) | ✅ | ✅ | Splash → ana menü. Yalnızca 1. bölüm açık. Release'de "Development Build" yazısı yok. |
| 2 | Tam bir oyun turu (Bölüm 1) | ✅ | ✅ | Eğimle hedefe ulaşıldı, sonuç ekranı, skor ve en iyi skor doğru. |
| 3 | Coin toplama | ⚠️ → ✅ | ✅ | Debug'da duvar dibinden geçerken coin kaçırma hatası bulundu; düzeltme release'de doğrulandı (3/5). |
| 4 | Duraklat / devam (buton ve geri tuşu) | ✅ | ✅ | Duraklatmada top duruyor, zamanlı coin sayacı donuyor. |
| 5 | Arka plana alıp geri dönme | ✅ | ✅ | Geri dönünce oyun duraklatılmış halde, bölüm durumu korunuyor. |
| 6 | Ekran kilidi | ✅ | — | Kilit açılınca oyun duraklatılmış halde. |
| 7 | Gelen arama | ⚠️ | — | Android 16 aramayı üstte bildirim olarak gösteriyor ve oyun sürüyor; bu normal davranış. Emülatör tam ekran arama arayüzünü açamıyor. Odak kaybında duraklatma (5 ve 6) çalışıyor. **Gerçek telefonda tekrar test edin.** |
| 8 | Kapatıp açınca kayıt | ✅ | ✅ | Açılan bölümler ve en iyi skor korunuyor, uygulama güncellemesinden sonra da. |
| 9 | Geri tuşu: ana menüde çıkış, sonuç ekranında menü | ✅ | ✅ | |
| 10 | 20 bölüm listesi ve kaydırma | — | ✅ | 20 bölüm listeleniyor, kaydırma çalışıyor, Türkçe karakterler doğru. |
| 11 | En büyük bölüm (20, 25×19, zamanlı) | — | ✅ | Labirent ekrana sığıyor, HUD güvenli alanın içinde. |
| 12 | Zamanlı coin süresinin dolması | — | ✅ | "Kaçan" sayacı artıyor. |
| 13 | Ses açık/kapalı | N/A | N/A | Oyunda ses yok. Arka planda çalan ses de olmadığı için risk yok. |
| 14 | Edge-to-edge / çentik | ✅ | ✅ | Arayüz `Screen.safeArea` içinde. Sol taraftaki çentik bölgesinde içerik kesilmiyor. |
| 15 | Logcat | ✅ | ✅ | Uygulamaya ait crash, ANR veya Unity hatası yok. Görülen EGL mesajları emülatörün GPU yoklaması. |

## 4. Build komutları
```powershell
$unity = "C:\Program Files\Unity\Hub\Editor\6000.3.28f1\Editor\Unity.exe"
# Release AAB  -> Builds\Android\TiltMaze-1.0.0.aab (+ _mapping.txt)
& $unity -batchmode -quit -projectPath . -buildTarget Android -executeMethod RunnerGame.EditorTools.AndroidRelease.BuildReleaseBundle -logFile Logs\build-release.log
# Debug APK
& $unity -batchmode -quit -projectPath . -buildTarget Android -executeMethod RunnerGame.EditorTools.AndroidRelease.BuildDebugApk -logFile Logs\build-debug.log
```
Editörden: **Tools → Android → Build Release AAB**.

AAB'yi emülatörde denemek için:
```powershell
$at = "C:\Program Files\Unity\Hub\Editor\6000.3.28f1\Editor\Data\PlaybackEngines\AndroidPlayer"
& "$at\OpenJDK\bin\java" -jar "$at\Tools\bundletool-all-1.17.2.jar" build-apks --bundle=Builds\Android\TiltMaze-1.0.0.aab --output=Builds\Android\tiltmaze.apks --connected-device --overwrite
& "$at\OpenJDK\bin\java" -jar "$at\Tools\bundletool-all-1.17.2.jar" install-apks --apks=Builds\Android\tiltmaze.apks
```
Emülatörde eğim: `adb emu sensor set acceleration <x>:<y>:<z>` (+x aşağı, +y sağ, düz zemin `0:0:9.81`).

## 5. Bilinen sınırlar ve öneriler
- **Gerçek cihaz testi şart:** Eğim hassasiyeti ve kalibrasyon yalnızca emülatörün sanal sensörüyle denendi.
- **Dil:** Oyun içi metinler yalnızca Türkçe. İngilizce mağaza kaydından önce oyuna İngilizce dil desteği eklenmesi önerilir.
- **Ses yok:** Yayına engel değil, ama ses efektleri oyun hissini belirgin şekilde iyileştirir.
- **Büyük bölümler:** 25×19 bölümlerde top küçük görünüyor. Gerçek telefonda okunabilirliği kontrol edin.
- **Görseller:** İkon ve öne çıkan görsel kodla üretilmiş sade tasarımlar; istenirse bir tasarımcıya yeniletilebilir.

## Kaynaklar
- [Play target API şartı](https://developer.android.com/google/play/requirements/target-sdk) · [Play Console yardım](https://support.google.com/googleplay/android-developer/answer/11926878?hl=en)
- [16 KB sayfa boyutu](https://developer.android.com/guide/practices/page-sizes)
- [Unity 6 Android gereksinimleri](https://docs.unity3d.com/6000.0/Documentation/Manual/android-requirements-and-compatibility.html) · [Unity güvenlik bülteni CVE-2025-59489](https://unity.com/security/sept-2025-01)
- [Yeni kişisel hesaplarda test şartı](https://support.google.com/googleplay/android-developer/answer/14151465?hl=en) · [Hesap için gereken bilgiler](https://support.google.com/googleplay/android-developer/answer/13628312?hl=en)
