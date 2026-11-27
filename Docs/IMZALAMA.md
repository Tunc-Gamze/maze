# Upload key (yükleme anahtarı) ve imzalama

## Neden önemli? (Play App Signing)
Google Play, uygulamanın asıl imza anahtarını kendi sunucularında saklar (**Play App Signing**). Sizin elinizdeki anahtar sadece **upload key**'dir: Play'e yüklediğiniz AAB'nin sizden geldiğini kanıtlar. Upload key kaybolursa Play Console'dan sıfırlatabilirsiniz (birkaç gün sürer), ama keystore'u ve şifresini kaybetmemek en güvenlisidir. Bu yüzden keystore dosyasını ve şifreleri **repo dışında**, en az iki yerde yedekleyin (ör. şifreli bir USB bellek + bir parola yöneticisi). Keystore'u asla git'e, e-postaya veya herkese açık bir bulut klasörüne koymayın.

## 1. Keystore ve key.properties oluşturma (bir kez, siz yapacaksınız)
Diğer oyunlarınızdaki scriptin aynısı bu projede de var. Proje klasöründe (`Runner Game`) PowerShell'de:

```powershell
powershell -ExecutionPolicy Bypass -File scripts\create-upload-key.ps1
```

- `keytool` şifreyi iki kez sorar, ardından sertifika bilgilerini ister (ad-soyad için "TunHub" yeterli).
- Script şifreyi bir kez daha ister, keystore'u açabildiğini doğrular ve `key.properties` dosyasını yazar.
- Oluşan dosyalar repo **dışında** olur:
  - `%USERPROFILE%\.android-keys\tilt-maze\tilt-maze-upload.jks`
  - `%USERPROFILE%\.android-keys\tilt-maze\key.properties`
- Keystore zaten varsa script üzerine yazmaz. Yalnızca `key.properties` dosyasını yeniden üretmek için `-PropertiesOnly` ekleyin.
- Şifrede yalnızca İngilizce harf, rakam ve sembol kullanın (ı, ş, ğ olmasın). PKCS12'de keystore ve anahtar şifresi aynıdır.

`key.properties` dosyasını başka bir yere koymak isterseniz `TILTMAZE_KEY_PROPERTIES` ortam değişkenine tam yolunu yazın.

## 3. Gradle bu dosyayı nasıl kullanıyor?
`Assets/Plugins/Android/launcherTemplate.gradle` release build sırasında:
1. `TILTMAZE_KEY_PROPERTIES` ortam değişkenine, yoksa `%USERPROFILE%\.android-keys\tilt-maze\key.properties` yoluna bakar.
2. Dosya varsa release AAB/APK'yı bu upload key ile imzalar.
3. Dosya yoksa build yine çalışır, ama **debug anahtarıyla** imzalanır ve konsola `WARNING: ... debug key` yazılır. Böyle bir AAB'yi Play kabul etmez; yalnızca emülatör testi içindir.

Şifreler Unity'nin Player Settings'ine **girilmez** ve ProjectSettings dosyalarına yazılmaz.

## 4. İmzayı doğrulama
```powershell
& "<...>\OpenJDK\bin\jarsigner.exe" -verify -verbose -certs Builds\Android\TiltMaze-1.0.0.aab | Select-String "CN="
```
Çıktıda `CN=TunHub` görmelisiniz (`CN=Android Debug` görürseniz key.properties bulunamamıştır).

## 5. Play Console'a ilk yüklemede
Play App Signing varsayılan olarak açıktır: "Google tarafından oluşturulan anahtarı kullan" seçeneğini bırakın. İlk AAB'yi yüklediğinizde upload key otomatik kaydedilir.
