# Tilt Maze upload key: bir kez çalıştırılır. Şifreleri siz girersiniz; hiçbir şifre repoya yazılmaz.
# Çalıştırma (PowerShell, proje klasöründe):
#   powershell -ExecutionPolicy Bypass -File scripts\create-upload-key.ps1
#   powershell -ExecutionPolicy Bypass -File scripts\create-upload-key.ps1 -PropertiesOnly
#   (-PropertiesOnly: keystore zaten varsa yalnızca key.properties'i şifreyi doğrulayıp yeniden yazar)
param([switch]$PropertiesOnly)
$ErrorActionPreference = 'Stop'
$keyDir = Join-Path $env:USERPROFILE '.android-keys\tilt-maze'
$keystore = Join-Path $keyDir 'tilt-maze-upload.jks'
$props = Join-Path $keyDir 'key.properties'
$alias = 'upload'

# keytool: JAVA_HOME, yoksa kurulu JDK 21, yoksa Unity'nin OpenJDK'sı
$candidates = @()
if ($env:JAVA_HOME) { $candidates += (Join-Path $env:JAVA_HOME 'bin\keytool.exe') }
$jdk = Get-ChildItem -LiteralPath 'C:\Program Files\Microsoft' -Directory -Filter 'jdk-21*' -ErrorAction SilentlyContinue | Select-Object -First 1
if ($jdk) { $candidates += (Join-Path $jdk.FullName 'bin\keytool.exe') }
$candidates += 'C:\Program Files\Unity\Hub\Editor\6000.3.28f1\Editor\Data\PlaybackEngines\AndroidPlayer\OpenJDK\bin\keytool.exe'
$keytool = $candidates | Where-Object { Test-Path -LiteralPath $_ } | Select-Object -First 1
if (-not $keytool) { throw 'keytool bulunamadı. JAVA_HOME değişkenini bir JDK klasörüne ayarlayın.' }

if ($PropertiesOnly) {
    if (-not (Test-Path -LiteralPath $keystore)) { throw "Keystore bulunamadı: $keystore" }
} else {
    if (Test-Path -LiteralPath $keystore) { throw "Anahtar zaten var: $keystore (üzerine yazılmadı). Yalnızca key.properties için -PropertiesOnly kullanın." }
    New-Item -ItemType Directory -Force -Path $keyDir | Out-Null
    Write-Host 'keytool şimdi keystore şifresini (iki kez) ve sertifika bilgilerini soracak.' -ForegroundColor Cyan
    Write-Host 'Ad-soyad sorusuna "TunHub" yazabilirsiniz; diğer alanlar boş geçilebilir.' -ForegroundColor Cyan
    Write-Host 'Şifrede yalnızca İngilizce harf, rakam ve sembol kullanın (ı, ş, ğ gibi harfler olmasın).' -ForegroundColor Cyan
    & $keytool -genkeypair -v -storetype PKCS12 -keystore $keystore -alias $alias -keyalg RSA -keysize 2048 -validity 10000
    if ($LASTEXITCODE -ne 0) { throw 'keytool başarısız oldu, key.properties yazılmadı.' }
}

# PKCS12'de keystore ve anahtar şifresi aynıdır. Şifre, keystore'u açabildiği doğrulanınca yazılır.
$ok = $false
for ($try = 1; $try -le 3; $try++) {
    $secure = Read-Host 'key.properties için keystore şifresini bir kez daha girin' -AsSecureString
    $plain = [Runtime.InteropServices.Marshal]::PtrToStringBSTR([Runtime.InteropServices.Marshal]::SecureStringToBSTR($secure))
    $env:TILTMAZE_KS_CHECK = $plain
    & $keytool -list -keystore $keystore -alias $alias -storepass:env TILTMAZE_KS_CHECK *> $null
    $ok = $LASTEXITCODE -eq 0
    Remove-Item Env:TILTMAZE_KS_CHECK
    if ($ok) { break }
    Write-Host 'Bu şifre keystore''u açmıyor. Tekrar deneyin.' -ForegroundColor Yellow
}
if (-not $ok) { throw 'Şifre 3 kez doğrulanamadı; key.properties yazılmadı.' }
if ($plain -match '[^\x20-\x7E]' -or $plain.Contains('\')) {
    throw 'Şifrede İngilizce olmayan karakter veya ters bölü var; key.properties bunu güvenle saklayamaz.'
}

@(
  "storeFile=$($keystore.Replace([char]92, [char]47))"
  "storePassword=$plain"
  "keyAlias=$alias"
  "keyPassword=$plain"
) | Set-Content -LiteralPath $props -Encoding ascii
$plain = $null
Write-Host 'Şifre doğrulandı.' -ForegroundColor Green
if (-not $PropertiesOnly) { Write-Host "Oluşturuldu: $keystore" -ForegroundColor Green }
Write-Host "Yazıldı:     $props" -ForegroundColor Green
Write-Host 'Bu iki dosyayı ve şifreyi en az iki ayrı yere yedekleyin (ör. şifreli USB + parola yöneticisi).' -ForegroundColor Yellow
