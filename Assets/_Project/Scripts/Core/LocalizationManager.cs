using System;
using System.Collections.Generic;
using UnityEngine;

namespace Kornaaa.Core
{
    /// <summary>
    /// %100 çevrimdışı çalışan, anlık dil değiştirebilen Türkçe (tr) ve İngilizce (en)
    /// yerelleştirme yöneticisi.
    /// </summary>
    public sealed class LocalizationManager : MonoBehaviour
    {
        public static LocalizationManager Instance { get; private set; }

        public string CurrentLanguage { get; private set; } = "tr";
        public event Action OnLanguageChanged;

        private static readonly Dictionary<string, (string tr, string en)> Table = new Dictionary<string, (string, string)>
        {
            // Genel / Menü
            ["game_title"] = ("Bizim Mahalle", "Our Neighborhood"),
            ["btn_play"] = ("OYNA", "PLAY"),
            ["btn_shop"] = ("MAĞAZA", "SHOP"),
            ["btn_missions"] = ("GÖREVLER", "MISSIONS"),
            ["btn_biomes"] = ("BÖLÜMLER", "DISTRICTS"),
            ["btn_leaderboard"] = ("SIRALAMA", "LEADERBOARD"),
            ["btn_settings"] = ("AYARLAR", "SETTINGS"),
            ["btn_back"] = ("GERİ", "BACK"),
            ["btn_resume"] = ("DEVAM ET", "RESUME"),
            ["btn_restart"] = ("TEKRAR OYNA", "PLAY AGAIN"),
            ["btn_main_menu"] = ("ANA MENÜ", "MAIN MENU"),
            ["btn_ability"] = ("YETENEK", "ABILITY"),
            ["btn_equip"] = ("SEÇ", "EQUIP"),
            ["btn_equipped"] = ("SEÇİLİ", "EQUIPPED"),
            ["btn_unlock"] = ("AÇ", "UNLOCK"),
            ["btn_claim"] = ("AL", "CLAIM"),
            ["btn_claimed"] = ("ALINDI", "CLAIMED"),

            // Oyun içi & Oyun sonu
            ["tap_to_start"] = ("Başlamak için Dokun veya Kaydır", "Tap or Swipe to Run"),
            ["paused_title"] = ("DURAKLATILDI", "PAUSED"),
            ["gameover_title"] = ("YAKALANDIN!", "CAUGHT!"),
            ["near_miss"] = ("KIL PAYI", "NEAR MISS"),
            ["revive_ad"] = ("REKLAM İZLE & DEVAM ET", "WATCH AD & CONTINUE"),
            ["double_simit_ad"] = ("2X SİMİT (REKLAM)", "2X SIMIT (AD)"),
            ["no_ads_btn"] = ("ZORUNLU REKLAMLARI KALDIR", "REMOVE INTERSTITIAL ADS"),
            ["restore_purchases"] = ("SATIN ALIMLARI GERİ YÜKLE", "RESTORE PURCHASES"),
            ["privacy_options"] = ("GİZLİLİK VE REKLAM TERCİHLERİ", "PRIVACY & AD CONSENT"),
            ["language_toggle"] = ("DİL: TÜRKÇE", "LANGUAGE: ENGLISH"),

            // Karakterler ve Yetenekler
            ["char_necmi_name"] = ("Böcük Necmi", "Necmi the Bug"),
            ["char_necmi_desc"] = ("Pijamalı, terlikli, tansiyonu hassas mahalle sakini.", "Pajama-wearing, slipper-sporting hypochondriac bug."),
            ["ability_necmi_name"] = ("Panik Süzülüşü", "Panic Glide"),

            ["char_kadir_name"] = ("Mahalle Delikanlısı", "Street Tough Kadir"),
            ["char_kadir_desc"] = ("Eşofmanlı, tespihli, özgüveni tavan mahalle delikanlısı.", "Tracksuit-wearing, overconfident neighborhood hero."),
            ["ability_kadir_name"] = ("Mahalle Dalışı", "Street Charge"),

            ["char_bebe_name"] = ("Mahallenin Bebesi", "Neighborhood Kid"),
            ["char_bebe_desc"] = ("Enerjisi bitmeyen, araba tavanlarına zıplayan afacan.", "Unstoppable kid leaping right onto car roofs."),
            ["ability_bebe_name"] = ("Süper Zıplayış", "Super Bounce"),

            ["char_abla_name"] = ("Mahallenin Ablası", "Big Sister"),
            ["char_abla_desc"] = ("Kulaklıklı, pratik, bütün mahallenin tanıdığı hızlı abla.", "Quick, stylish big sister everyone in town knows."),
            ["ability_abla_name"] = ("Mahalle Popüleri", "Local Legend"),

            // Bölümler
            ["biome_mahalle"] = ("Mahalle Arası", "Side Streets"),
            ["biome_pazar"] = ("Pazar Yeri", "Street Market"),
            ["biome_sahil"] = ("Sahil Yolu", "Coastal Road"),
            ["biome_kopru"] = ("Köprü Trafiği", "Bridge Traffic"),
            ["biome_sanayi"] = ("Gece Sanayisi", "Night Workshop"),

            // Günlük Görevler
            ["mission_simit"] = ("{0} Simit Topla", "Collect {0} Simits"),
            ["mission_nearmiss"] = ("{0} Kıl Payı Geçiş Yap", "Do {0} Near Misses"),
            ["mission_distance"] = ("Tek Koşuda {0} m Git", "Run {0} m in One Run"),
            ["mission_ability"] = ("{0} Kez Özel Yetenek Kullan", "Use Special Ability {0} Times"),
            ["mission_powerup"] = ("{0} Güçlendirici Topla", "Collect {0} Power-Ups")
        };

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            CurrentLanguage = Application.systemLanguage == SystemLanguage.Turkish ? "tr" : "en";
        }

        public void SetLanguage(string languageCode)
        {
            string normalized = languageCode == "en" ? "en" : "tr";
            if (CurrentLanguage == normalized)
            {
                return;
            }

            CurrentLanguage = normalized;
            OnLanguageChanged?.Invoke();
        }

        public void ToggleLanguage()
        {
            SetLanguage(CurrentLanguage == "tr" ? "en" : "tr");
        }

        public string Get(string key)
        {
            if (string.IsNullOrEmpty(key)) return string.Empty;
            if (!Table.TryGetValue(key, out var pair)) return key;
            return CurrentLanguage == "en" ? pair.en : pair.tr;
        }

        public string Format(string key, params object[] args)
        {
            return string.Format(Get(key), args);
        }
    }
}
