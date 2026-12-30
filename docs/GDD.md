# Bizim Mahalle — Kısa Oyun Tasarım Belgesi (GDD) ve Aşama Planı

## 1. Oyun Özeti
- **Oyun Adı:** Bizim Mahalle *(eski geçici ad: Kornaaa!)*
- **Tür:** 3 şeritli, dikey ekran (9:16 – 9:21), 3D sonsuz koşu (Endless Runner)
- **Hedef Platform:** Android (Google Play) — düşük/orta seviye cihazlarda sabit 60 FPS
- **Dil Desteği:** Türkçe ve İngilizce
- **Temel Döngü:** Sıkışık hayali Türk trafiğinde koş → engelleri aş & kıl payı bonus topla → simit ve güçlendirici topla → özel yetenek kullan → görev tamamla → yeni karakter, kostüm ve bölüm aç.

---

## 2. Özgünlük ve Telif Politikası (Kırmızı Çizgi)
1. Tür mekaniği (3 şeritli sonsuz koşu) dışında hiçbir oyundan karakter, arayüz yerleşimi/görseli, ses, müzik, harita düzeni, güçlendirici ikonu veya isim kopyalanmaz.
2. Gerçek marka, logo, gerçek araba modeli, gerçek plaka/kurum adı, ünlü sesi veya viral video alıntısı kullanılmaz. Tüm araçlar, dükkân tabelaları ve plakalar tamamen hayalidir. Aileden esinlenen karakterler **stilize 3D çizgi film** olarak tasarlanır; gerçek fotoğraf veya gerçek kişi adı oyuna konmaz.
3. Projeye giren her 3D model, ses, müzik, font ve doku [`ASSET_LICENSES.md`](ASSET_LICENSES.md) tablosuna kaynak ve ticari lisans bilgisiyle kaydedilir; lisansı belirsiz hiçbir varlık projeye eklenmez.

---

## 3. Karakterler, Özel Yetenekler ve Kovalayanlar

> Detaylı aile seslendirme replikleri ve referans fotoğraf rehberi için bkz: [`SES_VE_REFERANS_REHBERI.md`](SES_VE_REFERANS_REHBERI.md)

| Karakter | Tasarım & Kişilik | Seslendirme | Özel Yetenek (Bar Dolunca — 4 sn) | Kovalayan |
|---|---|---|---|---|
| **Böcük Necmi** | İri gözlü, sevimli çizgi film tarzı, pijamalı, ev terlikli, hipokondriyak hamam böceği | Baba (Sen) | **Panik Süzülüşü:** Kanat açıp araçların üstünden süzülür, çarpışma almaz. | **Terlikli Teyze** *(Eşin)* |
| **Hırt Kadir (Mahalle Delikanlısı)** | Eşofmanlı, sivri ayakkabılı, tespihli, aşırı özgüvenli mahalle delikanlısı | Diğer Oğlan | **Mahalle Dalışı:** Önündeki hafif/orta engelleri devirip bonus simit kazanır. | **Alacaklı Bakkal** *(Kayınbaba)* |
| **Mahallenin Bebesi** | Şapkalı/kapüşonlu, sırt çantalı, enerjik küçük mahalle kahramanı | Küçük Oğlan | **Süper Zıplayış:** Çok yükseğe zıplar (araç tavanına tek hamlede çıkar) + inişte yakındaki simitleri çeker. | **Çorbalı / Tencereli Teyze** *(Kaynana)* |
| **Mahallenin Ablası** | Şık spor kombinli, kulaklıklı, kahveli, hızlı mahalle ablası | Büyük Kız | **Mahalle Popüleri:** Hız artışı + geniş çaplı simit çekimi ve ekstra kıl payı puanı. | **Terlikli Teyze / Meraklı Komşu** *(Eşin / Kaynana)* |

- **Tökezleme (Stumble) Kuralı:** Önden doğrudan çarpma koşuyu bitirir. Yandan sürtme karakteri tökezletir ve kovalayan ekrana yaklaşır; 5 saniye içinde ikinci kez tökezlenirse kovalayan yakalar.

---

## 4. Oynanış, Mekanikler ve İlk 30 Saniye Eğitimi

### Kontroller
- **Sağa / Sola Kaydır:** Hızlı şerit değiştirme (`-2.5m`, `0m`, `+2.5m`), input buffer destekli.
- **Yukarı Kaydır:** Zıplama (küçük coyote-time toleransı).
- **Aşağı Kaydır:** Eğilme / yuvarlanma; havadayken **Hızlı İniş (Fast Fall)**.
- **Çift Dokunma / Yetenek Butonu:** Doluysa karakterin özel yeteneğini tetikler.

### Trafik ve Skor Mekanikleri
- **Kademeli Hızlanma:** Başlangıç hızı `14 m/s`, mesafeye bağlı logaritmik artışla `32 m/s` tavanına ulaşır.
- **Araba Üstüne Çıkma:** Rampalı araçlar veya zamanlı zıplamayla araç tavanlarına çıkma ve tavanlar arası sekme.
- **Açılan Kapılar:** Park hâlindeki hayali sedanlarda dörtlü flaşör + hafif aralanma uyarısından `0.6s` sonra kapı açılır.
- **Aniden Şerit Değiştiren Dolmuş:** Sinyal lambası + kısa korna uyarısından `0.7s` sonra yan şeride geçer.
- **Kıl Payı Geçiş (Near-Miss):** Engele `< 0.45m` mesafede kurtulunca bonus puan + kombo çarpanı + ekstra yetenek barı.

### Toplanan ve Güçlendiriciler
- **Simit:** Ana oyun içi para birimi.
- **Çay (Hız):** 4 sn yüksek hız + çarpışma koruması + ekstra skor çarpanı (bitişte güvenli yavaşlama).
- **Nazar Boncuğu (Kalkan):** 1 ağır çarpışmayı emer, en yakın engeli etkisizleştirir.
- **Mıknatıs:** 8 sn boyunca 3 şeritteki simitleri toplar.
- **Halı (Uçuş):** 6 sn boyunca trafik üstü hatta uçar, havadaki simit dizilerini toplar (inişte 1.5 sn koruma).

### İlk 30 Saniye Yazısız Eğitim
Hiçbir metin kutusu olmadan, yalnızca hareketli el/ok ikonları ve kısa yavaşlatma (slow-mo) ile öğretilir:
1. **0–7 sn:** Devrilmiş koltuk engeli → sağa/sola kaydırma ikonu.
2. **7–14 sn:** Alçak yol çalışması bariyeri → yukarı kaydırma (zıpla) ikonu.
3. **14–21 sn:** Yüksek pazar tentesi / tabela → aşağı kaydırma (eğil) ikonu.
4. **21–30 sn:** Simit yayı + ilk güçlendirici + kovalayanın kısa görünümü → normal sonsuz koşuya kesintisiz geçiş.

---

## 5. Dünya ve 5 Hayali Bölüm (Biyom)
Tüm araçlar, tabelalar ve sokak objeleri hayalidir:
1. **Mahalle Arası:** Köşeli eski sedanlar, devrilmiş koltuk, simitçi arabası, tüpçü kamyoneti.
2. **Pazar Yeri:** Eğilme gerektiren tenteler, seyyar karpuzcu, meyve kasaları.
3. **Sahil Yolu:** Deniz kenarı korkulukları, hızlı akan sahil trafiği, bank/duba engelleri.
4. **Köprü Trafiği:** Yoğun araç konvoyları, sık şerit değiştiren dolmuşlar, tavan üstü geçiş zincirleri.
5. **Gece Sanayisi:** Sıcak sokak lambaları, yol çalışması bariyerleri, far ışıklı yüksek kontrastlı gece sürüşü.

---

## 6. Meta Oyun ve Adil Gelir Modeli
- **Meta:** Günlük 3 görev (simit ödüllü), Karakter & Kozmetik Kostüm Mağazası, Bölüm Koleksiyonu, Liderlik Tablosu (Google Play Games Services — çevrimdışı uyumlu).
- **Reklamlar:**
  - **Ödüllü (Rewarded):** Koşu başına 1 kez "Devam Et" ve koşu sonu "2 Kat Simit".
  - **Seyrek Geçiş (Interstitial):** İlk 2 koşuda gösterilmez; sonrasında en az 3 koşu ve 180 sn bekleme süresiyle yalnızca koşu bitiminde.
- **Uygulama İçi Satın Alma (IAP):** Yalnızca kozmetik kostümler ve isteğe bağlı "Zorunlu Reklamları Kaldır". **Pay-to-Win ve şans kutusu kesinlikle yok.**

---

## 7. Teknik Mimari ve Google Play Uyumluluğu
- **Motor & Render:** Unity 6, URP Mobile Renderer, C#. Stilize düşük poligon + ortak renk paleti/texture atlas + SRP Batcher + basit blob gölge → düşük-orta Android telefonlarda sabit 60 FPS.
- **Bellek & Akıcılık:** Koşu sırasında `Instantiate`/`Destroy` yok (Object Pooling); uzun koşularda float sapmasını önlemek için her `500m`'de **Floating Origin** kaydırması.
- **Çevrimdışı Çalışma:** Yerel JSON kayıt (hash bütünlük kontrollü); internet geldiğinde skor senkronizasyonu.
- **Yerelleştirme:** Unity Localization Package (`tr`, `en`).
- **Google Play Uyumluluğu:** Android App Bundle (`.aab`, IL2CPP, ARM64), güncel hedef API seviyesi (API 35+), Google UMP SDK (GDPR/EEA rıza formu), Veri Güvenliği beyanı, Gizlilik Politikası, IARC yaş derecelendirme (PEGI 3/7 – Everyone çizgisinde temiz mizah).

---

## 8. 5 Aşamalı Geliştirme Planı (Onay Kapılı)

| Aşama | Kapsam | Çıktılar |
|---|---|---|
| **Aşama 1: Küplerle Oynanabilir Prototip** | Unity 6 URP kurulumu, 3 şeritli kaydırma/zıplama/eğilme/hızlı iniş, nesne havuzlu sonsuz yol, Floating Origin, temel kamera ve çarpışma/yeniden başlatma | Tam C# kodları, Unity sahne kurulum adımları, test listesi |
| **Aşama 2: Engeller, Trafik ve Hız Dengesi** | Kademeli hız eğrisi, araç üstüne çıkma, açılan kapı, şerit değiştiren dolmuş, kıl payı geçiş, simitler, 4 güçlendirici (Çay, Nazar, Mıknatıs, Halı), tökezleme + kovalayan mantığı, ilk 30 sn yazısız eğitim | Tam C# kodları, denge parametreleri (ScriptableObject), Unity adımları, test listesi |
| **Aşama 3: Karakterler, Dünya, Ses ve Dil** | Böcük Necmi & Hırt Kadir + özel yetenekler, Teyze & Alacaklı Bakkal, 5 biyom geçiş sistemi, stilize URP materyal/ışık, özgün ses/replik yöneticisi, TR/EN yerelleştirme, lisans tablosu güncellemesi | Tam C# kodları, asset/ses entegrasyon adımları, test listesi |
| **Aşama 4: Görevler, Mağaza ve Koleksiyon** | Çevrimdışı kayıt sistemi, günlük görev motoru, karakter/kostüm mağazası, bölüm koleksiyonu, tam UI akışı (Menü/HUD/Duraklat/Oyun Sonu), Play Games liderlik tablosu | Tam C# kodları, UI hiyerarşi adımları, test listesi |
| **Aşama 5: Reklam, Optimizasyon, Test ve Yayın** | AdMob (Ödüllü + Seyrek Geçiş + UMP rıza), kozmetik IAP, 60 FPS Android profilleme, ekran oranı testi, AAB + Target API + Veri Güvenliği + Gizlilik + IARC yayın hazırlığı | Tam C# kodları, Play Console kontrol listesi, son test raporu |
