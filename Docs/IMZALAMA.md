# Upload key (yükleme anahtarı) ve imzalama

## Neden önemli? (Play App Signing)
Google Play, uygulamanın asıl imza anahtarını kendi sunucularında saklar (**Play App Signing**). Sizin elinizdeki anahtar sadece **upload key**'dir: Play'e yüklediğiniz AAB'nin sizden geldiğini kanıtlar. Upload key kaybolursa Play Console'dan sıfırlatabilirsiniz (birkaç gün sürer), ama keystore'u ve şifresini kaybetmemek en güvenlisidir. Bu yüzden keystore dosyasını ve şifreleri **repo dışında**, en az iki yerde yedekleyin (ör. şifreli bir USB bellek + bir parola yöneticisi). Keystore'u asla git'e, e-postaya veya herkese açık bir bulut klasörüne koymayın.

## 1. Keystore oluşturma (bir kez, siz yapacaksınız)
PowerShell'de çalıştırın. `keytool` şifreyi **sizden ister**; şifre hiçbir yere yazılmaz.

```powershell
New-Item -ItemType Directory -Force "$env:USERPROFILE\.tuncgames-keys\tiltmaze" | Out-Null
& "C:\Program Files\Unity\Hub\Editor\6000.3.28f1\Editor\Data\PlaybackEngines\AndroidPlayer\OpenJDK\bin\keytool.exe" `
  -genkeypair -v -storetype PKCS12 `
  -keystore "$env:USERPROFILE\.tuncgames-keys\tiltmaze\upload-keystore.jks" `
  -alias upload -keyalg RSA -keysize 2048 -validity 10000 `
  -dname "CN=TuncGames, O=TuncGames, C=TR"
```

- En az 12 karakterli güçlü bir şifre seçin. PKCS12 formatında keystore şifresi ile anahtar şifresi aynıdır.
- Her oyun için ayrı bir keystore önerilir (ör. `...\.tuncgames-keys\<oyun>\`).

## 2. key.properties dosyası (repo dışında)
`%USERPROFILE%\.tuncgames-keys\tiltmaze\key.properties` dosyasını oluşturun:

```properties
storeFile=C:/Users/<KULLANICI>/.tuncgames-keys/tiltmaze/upload-keystore.jks
storePassword=<ŞİFRENİZ>
keyAlias=upload
keyPassword=<ŞİFRENİZ>
```

Ters bölü yerine `/` kullanın. Dosyayı başka bir yere koymak isterseniz `TILTMAZE_KEY_PROPERTIES` ortam değişkenine tam yolunu yazın.

## 3. Gradle bu dosyayı nasıl kullanıyor?
`Assets/Plugins/Android/launcherTemplate.gradle` release build sırasında:
1. `TILTMAZE_KEY_PROPERTIES` ortam değişkenine, yoksa `%USERPROFILE%\.tuncgames-keys\tiltmaze\key.properties` yoluna bakar.
2. Dosya varsa release AAB/APK'yı bu upload key ile imzalar.
3. Dosya yoksa build yine çalışır, ama **debug anahtarıyla** imzalanır ve konsola `WARNING: ... debug key` yazılır. Böyle bir AAB'yi Play kabul etmez; yalnızca emülatör testi içindir.

Şifreler Unity'nin Player Settings'ine **girilmez** ve ProjectSettings dosyalarına yazılmaz.

## 4. İmzayı doğrulama
```powershell
& "<...>\OpenJDK\bin\jarsigner.exe" -verify -verbose -certs Builds\Android\TiltMaze-1.0.0.aab | Select-String "CN="
```
Çıktıda `CN=TuncGames` görmelisiniz (`CN=Android Debug` görürseniz key.properties bulunamamıştır).

## 5. Play Console'a ilk yüklemede
Play App Signing varsayılan olarak açıktır: "Google tarafından oluşturulan anahtarı kullan" seçeneğini bırakın. İlk AAB'yi yüklediğinizde upload key otomatik kaydedilir.
