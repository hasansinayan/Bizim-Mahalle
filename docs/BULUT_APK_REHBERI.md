# Bizim Mahalle — Bilgisayarsız Bulutta APK / AAB Derleme Rehberi

Bu proje PC olmadan doğrudan bulutta derlenip telefonuna `.apk` (test kurulumu) veya `.aab` (Google Play) olarak indirilecek şekilde tamamen hazırlandı:
- `ProjectSettings/ProjectVersion.txt` (Unity 6 LTS — `6000.0.31f1`)
- `Packages/manifest.json` (URP + Input System + uGUI/TMP)
- `Assets/_Project/Scripts/Editor/CloudBuild.cs` (derleme öncesi URP, sahne, prefab, font, aile sesleri ve Android ARM64 ayarlarını otomatik kurar)
- `.github/workflows/android-build.yml` (GitHub Actions otomatik APK/AAB derleyici)

---

## Adım 1: Projeyi GitHub'a Gönder (Bu Telefondan Yapabiliriz!)
1. Telefon tarayıcından [github.com](https://github.com) hesabına gir → **New repository** → adı `bizim-mahalle` (Private seçebilirsin) → **Create repository**.
2. Eğer istersen bana repo adresini ve geçici bir GitHub Personal Access Token verdiğinde bu klasörü doğrudan buradan `git push` ile yükleyebilirim; ya da kendin GitHub'a gönderebilirsin.

---

## Adım 2: Bulut Derleyiciyi Seç (2 Yol)

### Yol A — En Kolay ve %100 Bilgisayarsız: Unity Cloud Build (`cloud.unity.com`)
*(Hiç `.ulf` lisans dosyası gerektirmez, doğrudan telefon tarayıcısından çalışır!)*
1. [cloud.unity.com](https://cloud.unity.com) adresinde ücretsiz Unity hesabınla oturum aç → **DevOps → Build Automation** sekmesine gir.
2. GitHub hesabını bağla ve `bizim-mahalle` reposunu seç.
3. **New Build Target → Android** oluştur:
   - **Unity Version:** `6000.0.x` (en güncel 6000.0 LTS)
   - **Advanced Options → Pre-Export Method Name:**
     `Kornaaa.EditorTools.CloudBuild.PrepareProjectForCloudBuild`
   - **Build App Bundle (.aab):** İlk test için **kapalı** (`.apk` verir), Google Play'e yüklerken **açık** (`.aab` verir).
4. **Build Now** butonuna bas → ~10–15 dakika sonra sayfadaki **Download APK** tuşundan doğrudan telefonuna indirip kur!

---

### Yol B — GitHub Actions (`.github/workflows/android-build.yml`)
*(Eğer elinde tek seferlik alınmış Unity Personal `.ulf` lisans dosyan varsa sınırsız/aylık 2.000 dk ücretsiz çalışır.)*
1. GitHub reposunda **Settings → Secrets and variables → Actions → New repository secret** kısmına 3 sır ekle:
   - `UNITY_LICENSE` (`.ulf` dosyasının metni)
   - `UNITY_EMAIL` (Unity hesap e-postası)
   - `UNITY_PASSWORD` (Unity hesap şifresi)
2. Repoda **Actions → Build Bizim Mahalle Android (APK / AAB) → Run workflow** butonuna dokun → `apk` veya `aab` seç → çalıştır.
3. Yeşil tik çıkınca en alttaki **Artifacts → BizimMahalle-Android-apk** paketini telefonuna indir, ZIP'ten çıkar ve `.apk` dosyasını kur!

---

## Yarın Aile Seslerini Eklediğinde Ne Olacak?
Ses dosyalarını `Assets/_Project/Audio/VoiceOvers/` klasörüne ekleyip GitHub'a gönderdiğin anda `CloudBuild.cs` otomatik olarak **`AutoBindFamilyVoiceOvers()`** çalıştırır ve yeni derlenen `.apk` içinde ailenin sesleri otomatik olarak çalmaya başlar!
