# Bizim Mahalle — Google Play Yayın, Optimizasyon ve Uyumluluk Rehberi (Aşama 5)

## 1. Unity 6 Android Build Ayarları (Google Play Zorunlulukları)
1. **File → Build Profiles → Android:**
   - **Build App Bundle (Google Play):** İşaretli (`.aab` üretir).
   - **Create symbols.zip:** `Debugging` veya `Public` (Play Console ANR/Crash sembolleri için).
2. **Edit → Project Settings → Player → Android:**
   - **Package Name:** `com.seninstudyon.bizimmahalle` (benzersiz ters alan adı).
   - **Version / Bundle Version Code:** `1.0.0` / `1` (her yüklemede version code +1 artar).
   - **Minimum API Level:** Android 7.0 (API 24) veya Android 8.0 (API 26).
   - **Target API Level:** Google Play'in güncel zorunlu seviyesi (**API 35 / Android 15** veya üstü — `Automatic (highest installed)` seçip SDK 35+ kurulu olduğundan emin ol).
   - **Scripting Backend:** `IL2CPP`
   - **Target Architectures:** `ARM64` mutlaka işaretli (isteğe bağlı `ARMv7`).
   - **Publishing Settings → Keystore Manager:** Yeni bir release Keystore oluştur, şifrelerini güvenli yedekle (Play App Signing etkinleştir).

## 2. Düşük-Orta Android Telefonlarda 60 FPS Optimizasyon Kontrol Listesi
- [ ] **SRP Batcher:** URP Asset üzerinde `SRP Batcher = Enabled`.
- [ ] **Texture Atlas & Ortak Materyal:** Tüm çevre, araç ve binalar tek bir renk paleti/atlas materyalini paylaşır (`SetPass Calls < 25`).
- [ ] **Gölge & Işık:** Sahne ışığı yalnızca 1 Directional Light (`Real-time Shadows` düşük RAM'li cihazlarda `PerformanceBootstrap` ile kapanır; araç/karakter altında basit koyu blob gölge quad'ı kullanılır).
- [ ] **Ses Sıkıştırma:**
  - Kısa SFX & Aile Replikleri: `Load Type = Decompress On Load`, `Compression Format = Vorbis` (Quality 70), `Force To Mono = true`.
  - Uzun BGM Müziği: `Load Type = Streaming`, `Compression Format = Vorbis`.
- [ ] **Profiler Testi:** USB ile düşük/orta Android telefona Development Build atıp **Window → Analysis → Profiler** aç:
  - Frame time `< 16.6 ms` (60 FPS)
  - Koşu sırasında `GC.Alloc = 0 B` (sürekli artış yok).

## 3. SDK Aktivasyonu (Yayın Öncesi)
Tüm 3. parti SDK'lar `#if` sembolleriyle korunduğu için proje SDK'lar kurulmadan da derlenir. Yayına geçerken:
1. **Google Mobile Ads (AdMob + UMP):** Resmi Unity paketini kur → `Project Settings → Player → Scripting Define Symbols` içine `GOOGLE_MOBILE_ADS` ekle → `AdsAndConsentManager` üzerindeki test reklam kimliklerini gerçek AdMob kimliklerinle değiştir.
2. **Google Play Games Services:** Resmi Unity eklentisini kur → `GOOGLE_PLAY_GAMES` sembolünü ekle → Play Console'daki Liderlik Tablosu ID'sini `LeaderboardManager` içine gir (App Signing SHA-1 anahtarını Google Cloud/Play Console'a bağla).
3. **Unity IAP (Google Play Billing):** Package Manager'dan `In-App Purchasing` kur → Play Console'da `com.bizimmahalle.noads` ve 4 kozmetik kostüm ürününü **Non-Consumable** olarak tanımla.

## 4. Google Play Console Politika & Veri Güvenliği Kontrolü
- **Veri Güvenliği (Data Safety):**
  - Oyun sunucuya kişisel bilgi toplamaz (tüm kayıt yerel cihazda).
  - AdMob & Play Games SDK'ları kullanıldığı için veri güvenliği formunda: *Cihaz veya diğer kimlikler (Reklam Kimliği)*, *Uygulama etkileşimleri / çökme günlükleri* seçilir ve **Aktarım sırasında şifrelenir** işaretlenir.
- **Gizlilik Politikası (Privacy Policy):**
  - Basit bir web sayfasında (GitHub Pages veya kendi siten) Türkçe + İngilizce Gizlilik Politikası yayınla; URL'yi hem Play Console'a hem oyun içi Ayarlar ekranına ekle.
- **GDPR / AB Rızası (UMP):**
  - `AdsAndConsentManager` açılışta Google UMP formunu gösterir; Ayarlar ekranındaki **"Gizlilik ve Reklam Tercihleri"** butonu `OpenPrivacyOptionsForm()` çağırır.
- **Yaş Derecelendirme (IARC):**
  - Gerçekçi şiddet yok, kumar/şans kutusu yok, argo/küfür yok, çizgi film mizahı → **PEGI 3 / 7 — Everyone** bandı.
  - Eğer hedef kitleye 13 yaş altı çocukları dahil edeceksen (Families Policy), AdMob'da `TagForChildDirectedTreatment = true` ve aile onaylı reklam ağı ayarını etkinleştir; genel kitle (13+) hedefleniyorsa standart UMP akışı yeterlidir.
- **Özgünlük & Lisans Denetimi:**
  - Yayına göndermeden önce `docs/ASSET_LICENSES.md` tablosundaki her satırın **Tamamlandı / Doğrulandı** olduğundan emin ol.
