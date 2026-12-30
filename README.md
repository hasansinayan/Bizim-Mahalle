# Bizim Mahalle *(eski geçici ad: Kornaaa!)*

Google Play için geliştirilen, 3 şeritli, dikey ekranlı (portrait), 3D sonsuz koşu oyunu.

- **Motor:** Unity 6 (URP Mobile, C#)
- **Platform:** Android (Google Play — AAB, IL2CPP, ARM64, 60 FPS hedefi)
- **Diller:** Türkçe (`tr`) ve İngilizce (`en`)
- **Çevrimdışı Destek:** %100 çevrimdışı oynanabilir (çevrimiçi özellikler ağ varsa senkronize olur)

## Dokümantasyon
- [Oyun Tasarım Belgesi ve Aşama Planı](docs/GDD.md)
- [Varlık Kaynak ve Ticari Lisans Tablosu](docs/ASSET_LICENSES.md)
- [Aile Fotoğraf ve Ses Kayıt Listesi (Yarın İçin Hazır Kart)](docs/AILE_CEKIM_VE_SES_LISTESI.md)
- [Detaylı Seslendirme ve Referans Rehberi](docs/SES_VE_REFERANS_REHBERI.md)
- [Bilgisayarsız Bulutta APK / AAB Derleme Rehberi](docs/BULUT_APK_REHBERI.md)
- [Google Play Yayın ve 60 FPS Optimizasyon Rehberi](docs/GOOGLE_PLAY_YAYIN_REHBERI.md)

## Planlanan Proje Yapısı (`Assets/_Project/`)
```text
Assets/_Project/
├── Art/            # 3D modeller, atlas dokular, materyaller, animasyonlar
├── Audio/          # Özgün SFX, müzikler, sıfırdan kaydedilen aile replikleri (`VoiceOvers/`)
├── Prefabs/        # Yol parçaları, araçlar, engeller, güçlendiriciler, karakterler
├── Scenes/         # Gameplay (Ana Menü + Oyun İçi tek hafif sahne)
├── ScriptableObjects/ # RunBalanceConfig, 4 CharacterProfile, 5 BiomeProfile
├── Scripts/
│   ├── Audio/      # AudioManager, ProceduralAudioFactory
│   ├── Core/       # GameState, GameManager, ObjectPool, FloatingOrigin, LocalizationManager, PerformanceBootstrap, RunBalanceConfig
│   ├── Editor/     # BizimMahalleSetupWizard (Tek tık sahne kurulum + otomatik ses bağlama)
│   ├── Gameplay/   # CollectibleType, CollectibleItem, PowerUpManager, NearMissDetector, OnboardingController
│   ├── Meta/       # SaveData, SaveManager, DailyMissionManager, ShopAndCollectionManager, LeaderboardManager
│   ├── Monetization/ # AdsAndConsentManager, IAPManager
│   ├── Player/     # SwipeInputReader, PlayerController, CameraFollow, ChaserController, CharacterProfile, CharacterAbilityController
│   ├── UI/         # LocalizedText, PrototypeHUD, MainMenuController
│   └── World/      # SimpleObstacle, OpeningDoorBehavior, DolmusLaneChanger, TrackSegment, TrackGenerator, BiomeProfile, BiomeManager
└── Settings/       # URP Mobile Renderer ve Kalite profilleri
```

## Geliştirme Durumu
- [x] **Aşama 0:** Tasarım Belgesi, Aşama Planı, Lisans Tablosu ve Aile Seslendirme Rehberi
- [x] **Aşama 1:** Küplerle Oynanabilir Prototip
- [x] **Aşama 2:** Engeller, Trafik Mekaniği, Güçlendiriciler, Yazısız Eğitim ve Hız Dengesi
- [x] **Aşama 3:** 4 Aile Karakteri + Özel Yetenekler, 3 Kovalayan, 5 Biyom, Ses Yöneticisi ve TR/EN Yerelleştirme
- [x] **Aşama 4:** Çevrimdışı Kayıt, Günlük Görevler, Mağaza, Bölüm Koleksiyonu, Tam UI ve Play Games Liderlik Tablosu
- [x] **Aşama 5:** AdMob + UMP GDPR, Kozmetik IAP, 60 FPS Optimizasyon ve Google Play Yayın Paketi
