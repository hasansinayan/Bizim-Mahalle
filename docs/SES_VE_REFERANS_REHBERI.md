# Bizim Mahalle — Seslendirme Replik Listesi ve Referans Fotoğraf Rehberi

> **Gizlilik & Google Play Kuralı:** Göndereceğin fotoğraflar oyunda gerçek fotoğraf olarak kullanılmaz; yalnızca 3D stilize/çizgi film karakter tasarımında saç, giysi paleti ve aksesuar referansı olarak kullanılır. Oyunda gerçek kişi adları yer almaz; tüm karakterler "Mahallenin Bebesi", "Mahallenin Ablası" gibi kurgusal mahalle tipleridir.

---

## 1. Ses Kayıt Teknik Kuralları (Telefonla Kaliteli Kayıt)
- **Ortam:** Yankısız sessiz oda (perde/halı olan oda, klima/TV kapalı).
- **Mesafe:** Telefon mikrofonunu ağızdan `15–20 cm` uzakta ve hafif yan açıda tut (patlama `p/b/t` seslerini azaltır).
- **Format:** Mümkünse `.wav` (44.1 kHz, Mono) veya temiz `.m4a` (Unity'de kolayca `.wav`/`.ogg`'a çevrilir).
- **Kayıt Şekli:** Her cümleyi **2 farklı tonlamayla** (biri normal, biri daha coşkulu/komik) oku; her replik `1–2.5 saniye` uzunluğunda olsun (hızlı koşu oyununda kısa replik çok daha akıcı duyulur).
- **Klasör:** Tüm dosyaları `Assets/_Project/Audio/VoiceOvers/<KarakterAdi>/` altına koyacağız.

---

## 2. Aile Seslendirme Kadrosu ve Replik Listesi

### A) Böcük Necmi *(Seslendiren: Sen / Baba)*
| Dosya Adı | Olay (Ne Zaman Çalar?) | Türkçe Replik | İngilizce Alternatif (İsteğe Bağlı) |
|---|---|---|---|
| `vo_necmi_start_01.wav` | Koşu başlangıcı | *"Ambülans nerdeee!"* | *"Where's the ambulance?!"* |
| `vo_necmi_stumble_01.wav` | Yandan sürtme / tökezleme | *"Tansiyonum çıktı ağabey!"* | *"My blood pressure is spiking!"* |
| `vo_necmi_ability_01.wav` | Kanat açıp süzülme | *"Uçuyorum doktor bey, tutmayın!"* | *"I'm flying, doctor!"* |
| `vo_necmi_nearmiss_01.wav` | Kıl payı geçiş | *"Of, kalbim sıkıştı!"* | *"Whoa, my heart!"* |
| `vo_necmi_gameover_01.wav` | Yakalanma / çarpma | *"Bana bi' kolonya verin..."* | *"Get me some cologne..."* |

### B) Mahalle Delikanlısı — Hırt Kadir *(Seslendiren: Diğer Oğlan)*
| Dosya Adı | Olay | Türkçe Replik | İngilizce Alternatif |
|---|---|---|---|
| `vo_kadir_start_01.wav` | Koşu başlangıcı | *"Yol ver koçum!"* | *"Make way, buddy!"* |
| `vo_kadir_stumble_01.wav` | Yandan sürtme | *"Sen benim kim olduğumu biliyon mu?"* | *"Do you know who I am?!"* |
| `vo_kadir_ability_01.wav` | Engel devirme yeteneği | *"Çekilin, geliyorum!"* | *"Outta the way, coming through!"* |
| `vo_kadir_nearmiss_01.wav` | Kıl payı geçiş | *"Şeklimiz yeter be!"* | *"Pure style!"* |
| `vo_kadir_gameover_01.wav` | Yakalanma | *"Tamam abi, hallederiz..."* | *"Alright boss, we'll sort it..."* |

### C) Mahallenin Bebesi *(Seslendiren: Küçük Oğlan)*
| Dosya Adı | Olay | Türkçe Replik | İngilizce Alternatif |
|---|---|---|---|
| `vo_bebe_start_01.wav` | Koşu başlangıcı | *"Beni yakalayamazsın ki!"* | *"Can't catch me!"* |
| `vo_bebe_jump_01.wav` | Yüksek zıplama / yetenek | *"Hooop, uçtum gittim!"* | *"Whooa, super jump!"* |
| `vo_bebe_simit_01.wav` | Güçlendirici / çok simit | *"Yaşasın, taze simit!"* | *"Yay, fresh simit!"* |
| `vo_bebe_stumble_01.wav` | Tökezleme | *"Ay, ayakkabım çözülüyo!"* | *"Oops, my shoelace!"* |
| `vo_bebe_gameover_01.wav` | Yakalanma | *"Bi' tur daha oynayayım!"* | *"Just one more turn!"* |

### D) Mahallenin Ablası *(Seslendiren: Büyük Kız)*
| Dosya Adı | Olay | Türkçe Replik | İngilizce Alternatif |
|---|---|---|---|
| `vo_abla_start_01.wav` | Koşu başlangıcı | *"Geç kaldım, açılın!"* | *"I'm late, coming through!"* |
| `vo_abla_ability_01.wav` | Yetenek aktivasyonu | *"Bütün mahalle beni tanır!"* | *"Everyone knows me here!"* |
| `vo_abla_nearmiss_01.wav` | Kıl payı geçiş | *"Sıfır hata, devam!"* | *"Flawless, keep going!"* |
| `vo_abla_stumble_01.wav` | Tökezleme | *"Kahvem dökülmesin sakın!"* | *"Watch my coffee!"* |
| `vo_abla_gameover_01.wav` | Yakalanma | *"Of ya, tam yetişiyordum!"* | *"Ugh, I almost made it!"* |

### E) Kovalayanlar — Terlikli Teyze *(Seslendiren: Eşin)* & Kaynana *(Seslendiren: Kaynana)*
| Dosya Adı | Karakter | Olay | Türkçe Replik |
|---|---|---|---|
| `vo_teyze_chase_01.wav` | Terlikli Teyze | Yaklaşırken | *"Dur bakayım sen buraya gel!"* |
| `vo_teyze_catch_01.wav` | Terlikli Teyze | Yakalayınca | *"Terliği yedin işte!"* |
| `vo_kaynana_chase_01.wav` | Tencereli / Süpürgeli Teyze | Yaklaşırken | *"Yemeğini bitirmeden nereye!"* |
| `vo_kaynana_catch_01.wav` | Tencereli / Süpürgeli Teyze | Yakalayınca | *"Çorban soğudu, gel çabuk!"* |

### F) Kovalayan / Sürpriz Karakter — Alacaklı Bakkal / Mahallenin Amcası *(Seslendiren: Kayınbaba veya Sen)*
| Dosya Adı | Olay | Türkçe Replik |
|---|---|---|
| `vo_bakkal_chase_01.wav` | Yaklaşırken | *"Veresiye defteri doldu, kaçma!"* |
| `vo_bakkal_catch_01.wav` | Yakalayınca | *"Hesabı kapatmadan bırakmam!"* |
| `vo_amca_traffic_01.wav` | Trafik / korna tepkisi | *"Bu trafikte araba mı sürülür yahu!"* |

### G) Ortak Trafik & Efekt Sesleri *(İstersen Ağızla Komik Efekt / Foley — Sen)*
- `sfx_horn_short.wav`: Kısa dolmuş kornası (`"Düt düt!"` — ya sentetik/CC0 ya da komik ses tasarımı)
- `sfx_simit_pickup.wav`: Temiz, parlak toplama tınısı (CC0 / sentetik)
- `sfx_tea_boost.wav`: Çay kaşığı "çın çın" + hız rüzgârı

---

## 3. Karakter Tasarımı İçin Referans Fotoğraf Rehberi

Karakterleri stilize 3D/çizgi film modellerine dönüştürürken (Blender veya düşük poligon 3D üretiminde) işimizi en çok kolaylaştıracak referans detayları:

1. **Çekim Açısı:** Düz, iyi aydınlatılmış ortamda **1 önden tam boy** ve **1 yandan (profil) tam boy** fotoğraf (kollar hafif açık, rahat duruş).
2. **Ne Kopyalanır / Ne Kopyalanmaz:**
   - **Alınacaklar:** Saç şekli/rengi, şapka/gözlük/kulaklık gibi imza aksesuarlar, giysi tarzı ve renk paleti (örn. kapüşonlu + sırt çantası, spor ayakkabı, eşofman, başörtüsü/ev yeleği, kasket vb.), boy oranı (çocuk daha kısa ve enerjik siluet).
   - **Alınmayacaklar:** Gerçek yüz dokusu/fotoğrafı kesinlikle oyuna kaplama (texture) olarak yapıştırılmaz; tüm yüzler sevimli stilize çizgi film 3D karakter olarak sıfırdan modellenir.
3. **Ne Zaman Yükleyeceksin?**
   - Şu an Aşama 3 kodlarını yazarken fotoğraf veya ses yüklemek zorunda değilsin; önce tüm karakter, yetenek, biyom ve ses altyapısını **hazır yuvalarla (ScriptableObject + AudioClip slotları)** kuracağız.
   - Sen ses dosyalarını ve referans fotoğrafları hazır oldukça sırayla paylaşırsın, biz de doğrudan ilgili karakterin `CharacterProfile` ve `Audio` klasörüne bağlarız.
