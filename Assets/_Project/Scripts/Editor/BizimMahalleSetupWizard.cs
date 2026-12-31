#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Kornaaa.Audio;
using Kornaaa.Core;
using Kornaaa.Gameplay;
using Kornaaa.Meta;
using Kornaaa.Monetization;
using Kornaaa.Player;
using Kornaaa.UI;
using Kornaaa.World;

namespace Kornaaa.EditorTools
{
    /// <summary>
    /// Tek tıkla (veya bulut CI batchmode'da otomatik) tüm Bizim Mahalle URP ayarlarını,
    /// materyalleri, 4 aile karakter profilini, 5 biyom profilini, stilize Türk trafiği
    /// prefablarını ve tam bağlı Gameplay.unity sahnesini oluşturan Unity 6 sihirbazı.
    /// </summary>
    public static class BizimMahalleSetupWizard
    {
        private const string RootPath = "Assets/_Project";
        private const string MatPath = RootPath + "/Art/Materials";
        private const string FontPath = RootPath + "/Art/Fonts";
        private const string SettingsPath = RootPath + "/Settings";
        private const string PrefabPath = RootPath + "/Prefabs";
        private const string SoPath = RootPath + "/ScriptableObjects";
        private const string CharSoPath = SoPath + "/Characters";
        private const string BiomeSoPath = SoPath + "/Biomes";
        public const string ScenePath = RootPath + "/Scenes/Gameplay.unity";
        private const string VoiceFolderPath = RootPath + "/Audio/VoiceOvers";

        private static Font _uiFont;

        [MenuItem("Bizim Mahalle/1. Tüm Projeyi ve Sahneyi Otomatik Kur")]
        public static void BuildEntireProjectAndSceneMenu()
        {
            BuildEntireProjectAndScene(silent: false);
        }

        public static void BuildEntireProjectAndScene(bool silent)
        {
            EnsureFolders();
            EnsureUrpPipelineConfigured();
            _uiFont = LoadUiFont();

            // 1. URP Materyalleri
            Material matRoad = CreateOrUpdateMaterial("Mat_Road", new Color(0.24f, 0.26f, 0.30f));
            Material matSidewalk = CreateOrUpdateMaterial("Mat_Sidewalk", new Color(0.76f, 0.74f, 0.69f));
            Material matLaneLine = CreateOrUpdateMaterial("Mat_LaneLine", new Color(0.96f, 0.96f, 0.96f));
            Material matPlayer = CreateOrUpdateMaterial("Mat_Player", new Color(0.18f, 0.55f, 0.95f));
            Material matChaser = CreateOrUpdateMaterial("Mat_Chaser", new Color(0.78f, 0.18f, 0.44f));
            Material matSofa = CreateOrUpdateMaterial("Mat_Koltuk", new Color(0.72f, 0.24f, 0.20f));
            Material matBarrier = CreateOrUpdateMaterial("Mat_Bariyer", new Color(0.95f, 0.45f, 0.08f));
            Material matAwning = CreateOrUpdateMaterial("Mat_PazarTentesi", new Color(0.96f, 0.78f, 0.15f));
            Material matRampCar = CreateOrUpdateMaterial("Mat_RampaliSedan", new Color(0.16f, 0.66f, 0.54f));
            Material matRampDeck = CreateOrUpdateMaterial("Mat_Rampa", new Color(0.62f, 0.65f, 0.68f));
            Material matParkedCar = CreateOrUpdateMaterial("Mat_ParkSedan", new Color(0.26f, 0.42f, 0.72f));
            Material matDolmus = CreateOrUpdateMaterial("Mat_Dolmus", new Color(0.98f, 0.80f, 0.16f));
            Material matHazard = CreateOrUpdateMaterial("Mat_Sinyal", new Color(1f, 0.55f, 0.0f));
            Material matSimit = CreateOrUpdateMaterial("Mat_Simit", new Color(0.86f, 0.56f, 0.16f));
            Material matTea = CreateOrUpdateMaterial("Mat_Cay", new Color(0.68f, 0.12f, 0.08f));
            Material matNazar = CreateOrUpdateMaterial("Mat_Nazar", new Color(0.06f, 0.30f, 0.88f));
            Material matMagnet = CreateOrUpdateMaterial("Mat_Miknatis", new Color(0.88f, 0.16f, 0.16f));
            Material matCarpet = CreateOrUpdateMaterial("Mat_Hali", new Color(0.62f, 0.10f, 0.24f));
            Material matWhite = CreateOrUpdateMaterial("Mat_Beyaz", Color.white);
            Material matDark = CreateOrUpdateMaterial("Mat_Koyu", new Color(0.13f, 0.14f, 0.17f));

            // Mahalle çevre ve stilize detay materyalleri
            Material matBldgWarm = CreateOrUpdateMaterial("Mat_BinaSari", new Color(0.95f, 0.79f, 0.52f));
            Material matBldgTerracotta = CreateOrUpdateMaterial("Mat_BinaKiremit", new Color(0.86f, 0.49f, 0.38f));
            Material matBldgMint = CreateOrUpdateMaterial("Mat_BinaNane", new Color(0.62f, 0.84f, 0.76f));
            Material matBldgCream = CreateOrUpdateMaterial("Mat_BinaKrem", new Color(0.93f, 0.89f, 0.80f));
            Material matWindow = CreateOrUpdateMaterial("Mat_Pencere", new Color(0.20f, 0.32f, 0.46f));
            Material matTreeLeaf = CreateOrUpdateMaterial("Mat_AgacYaprak", new Color(0.22f, 0.62f, 0.28f));
            Material matTreeTrunk = CreateOrUpdateMaterial("Mat_AgacGovde", new Color(0.46f, 0.30f, 0.18f));
            Material matLampGlow = CreateOrUpdateMaterial("Mat_LambaIsik", new Color(1.0f, 0.94f, 0.68f));
            Material matSkin = CreateOrUpdateMaterial("Mat_Ten", new Color(0.94f, 0.76f, 0.62f));
            Material matSlipper = CreateOrUpdateMaterial("Mat_Terlik", new Color(0.96f, 0.34f, 0.28f));

            // 2. ScriptableObject Profilleri
            RunBalanceConfig balanceConfig = CreateOrLoadAsset<RunBalanceConfig>(SoPath + "/DefaultRunBalance.asset");
            EditorUtility.SetDirty(balanceConfig);
            CharacterProfile[] characters = CreateCharacterProfiles();
            BiomeProfile[] biomes = CreateBiomeProfiles();

            // 3. Stilize Türk Trafiği ve Toplanabilir Prefabları
            CreateTrackSegmentPrefab(
                matRoad, matSidewalk, matLaneLine, matDark,
                matBldgWarm, matBldgTerracotta, matBldgMint, matBldgCream,
                matWindow, matTreeLeaf, matTreeTrunk, matLampGlow, matBarrier);
            CreateOverturnedSofaPrefab(matSofa, matDark);
            CreateRoadworkBarrierPrefab(matBarrier, matWhite);
            CreateMarketAwningPrefab(matAwning, matDark);
            CreateRampCarPrefab(matRampCar, matRampDeck, matDark);
            CreateParkedSedanDoorPrefab(matParkedCar, matHazard, matDark);
            CreateDolmusPrefab(matDolmus, matHazard, matDark);

            CreateSimitPrefab(matSimit, matWhite);
            CreateTeaPrefab(matTea, matWhite);
            CreateNazarPrefab(matNazar, matWhite, matDark);
            CreateMagnetPrefab(matMagnet, matWhite);
            CreateCarpetPrefab(matCarpet, matAwning);

            // KRİTİK: Tüm prefab ve ScriptableObject'leri diske yazıp senkron içe aktar
            // (NewScene öncesinde flush edilmezse TrackGenerator prefab referansları sahneye null yazılabiliyor!)
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            // 4. Tam Bağlı Gameplay.unity Sahnesi (NewScene sonrası tüm prefabları diskten taze yükler)
            BuildGameplayScene(
                characters,
                biomes,
                matRoad,
                matPlayer,
                matChaser,
                matNazar,
                matCarpet,
                matTea,
                matWhite,
                matDark,
                matSkin,
                matSlipper,
                matAwning);

            // 5. Varsa aile seslerini de otomatik bağla ve BuildSettings sahnesini kaydet
            AutoBindFamilyVoiceOvers(silent: true);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            if (!silent && !Application.isBatchMode)
            {
                EditorUtility.DisplayDialog(
                    "Bizim Mahalle Hazır!",
                    "Tüm URP ayarları, materyaller, 4 aile karakter profili, 5 biyom, 12 stilize prefab ve Gameplay.unity sahnesi otomatik kuruldu.\n\nŞimdi doğrudan PLAY tuşuna basıp test edebilirsin!",
                    "Harika!");
            }
            else
            {
                Debug.Log("[Bizim Mahalle] Bulut / otomatik proje ve sahne kurulumu tamamlandı.");
            }
        }

        [MenuItem("Bizim Mahalle/2. Aile Seslerini Otomatik Bağla")]
        public static void AutoBindFamilyVoiceOversMenu()
        {
            AutoBindFamilyVoiceOvers(silent: false);
        }

        public static void AutoBindFamilyVoiceOvers(bool silent)
        {
            EnsureFolders();

            string[] guids = AssetDatabase.FindAssets("t:AudioClip", new[] { VoiceFolderPath });
            if (guids.Length == 0)
            {
                if (!silent && !Application.isBatchMode)
                {
                    EditorUtility.DisplayDialog(
                        "Ses Dosyası Bulunamadı",
                        $"Henüz '{VoiceFolderPath}' klasöründe ses dosyası yok.\n\nAile seslerini (.wav / .mp3 / .m4a) bu klasöre koyup tekrar tıkladığında tüm replikler otomatik bağlanacak.",
                        "Tamam");
                }

                return;
            }

            List<AudioClip> allClips = new List<AudioClip>(guids.Length);
            for (int i = 0; i < guids.Length; i++)
            {
                AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(AssetDatabase.GUIDToAssetPath(guids[i]));
                if (clip != null) allClips.Add(clip);
            }

            int boundCount = 0;
            boundCount += BindCharacterClips(CharSoPath + "/Char_BocuNecmi.asset", allClips, "vo_necmi_", "vo_teyze_");
            boundCount += BindCharacterClips(CharSoPath + "/Char_HirtKadir.asset", allClips, "vo_kadir_", "vo_bakkal_");
            boundCount += BindCharacterClips(CharSoPath + "/Char_MahalleBebesi.asset", allClips, "vo_bebe_", "vo_kaynana_");
            boundCount += BindCharacterClips(CharSoPath + "/Char_MahalleAblasi.asset", allClips, "vo_abla_", "vo_teyze_");

            AssetDatabase.SaveAssets();

            if (!silent && !Application.isBatchMode)
            {
                EditorUtility.DisplayDialog(
                    "Aile Sesleri Bağlandı!",
                    $"Toplam {boundCount} adet aile seslendirme klibi 4 karakter ve kovalayan yuvalarına otomatik atandı!",
                    "Tamam");
            }
            else
            {
                Debug.Log($"[Bizim Mahalle] {boundCount} adet aile seslendirme klibi otomatik bağlandı.");
            }
        }

        private static int BindCharacterClips(string assetPath, List<AudioClip> clips, string charPrefix, string chaserPrefix)
        {
            CharacterProfile profile = AssetDatabase.LoadAssetAtPath<CharacterProfile>(assetPath);
            if (profile == null) return 0;

            List<AudioClip> start = new List<AudioClip>();
            List<AudioClip> stumble = new List<AudioClip>();
            List<AudioClip> ability = new List<AudioClip>();
            List<AudioClip> nearMiss = new List<AudioClip>();
            List<AudioClip> gameOver = new List<AudioClip>();
            List<AudioClip> chaserApproach = new List<AudioClip>();
            List<AudioClip> chaserCatch = new List<AudioClip>();

            for (int i = 0; i < clips.Count; i++)
            {
                AudioClip c = clips[i];
                string n = c.name.ToLowerInvariant();

                if (n.StartsWith(charPrefix))
                {
                    if (n.Contains("start")) start.Add(c);
                    else if (n.Contains("stumble") || n.Contains("react")) stumble.Add(c);
                    else if (n.Contains("ability") || n.Contains("jump")) ability.Add(c);
                    else if (n.Contains("nearmiss") || n.Contains("simit")) nearMiss.Add(c);
                    else if (n.Contains("gameover")) gameOver.Add(c);
                }
                else if (n.StartsWith(chaserPrefix))
                {
                    if (n.Contains("catch")) chaserCatch.Add(c);
                    else chaserApproach.Add(c);
                }
            }

            if (start.Count > 0) profile.startVoiceClips = start.ToArray();
            if (stumble.Count > 0) profile.stumbleVoiceClips = stumble.ToArray();
            if (ability.Count > 0) profile.abilityVoiceClips = ability.ToArray();
            if (nearMiss.Count > 0) profile.nearMissVoiceClips = nearMiss.ToArray();
            if (gameOver.Count > 0) profile.gameOverVoiceClips = gameOver.ToArray();
            if (chaserApproach.Count > 0) profile.chaserApproachClips = chaserApproach.ToArray();
            if (chaserCatch.Count > 0) profile.chaserCatchClips = chaserCatch.ToArray();

            EditorUtility.SetDirty(profile);
            return start.Count + stumble.Count + ability.Count + nearMiss.Count + gameOver.Count + chaserApproach.Count + chaserCatch.Count;
        }

        private static void EnsureFolders()
        {
            string[] folders =
            {
                RootPath,
                RootPath + "/Art",
                MatPath,
                FontPath,
                SettingsPath,
                RootPath + "/Audio",
                VoiceFolderPath,
                PrefabPath,
                RootPath + "/Scenes",
                SoPath,
                CharSoPath,
                BiomeSoPath
            };

            foreach (string f in folders)
            {
                if (!Directory.Exists(f))
                {
                    Directory.CreateDirectory(f);
                }
            }

            AssetDatabase.Refresh();
        }

        private static void EnsureUrpPipelineConfigured()
        {
            string rendererPath = SettingsPath + "/URP_Mobile_Renderer.asset";
            string pipelinePath = SettingsPath + "/URP_Mobile_Pipeline.asset";

            UniversalRendererData rendererData = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(rendererPath);
            if (rendererData == null)
            {
                rendererData = ScriptableObject.CreateInstance<UniversalRendererData>();
                AssetDatabase.CreateAsset(rendererData, rendererPath);
            }

            // KRİTİK (Unity 6 URP 17): ScriptableObject.CreateInstance ile üretilen UniversalRendererData'nın
            // katman maskeleri varsayılan 0 (Nothing) kalırsa tüm 3D sahne görünmez olur (düz gökyüzü ekranı).
            rendererData.opaqueLayerMask = -1;
            rendererData.transparentLayerMask = -1;
            rendererData.renderingMode = RenderingMode.Forward;
            rendererData.depthPrimingMode = DepthPrimingMode.Disabled;
            EditorUtility.SetDirty(rendererData);

            UniversalRenderPipelineAsset pipelineAsset = AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>(pipelinePath);
            if (pipelineAsset == null)
            {
                pipelineAsset = UniversalRenderPipelineAsset.Create(rendererData);
                AssetDatabase.CreateAsset(pipelineAsset, pipelinePath);
            }

            pipelineAsset.msaaSampleCount = 2;
            pipelineAsset.shadowDistance = 35f;
            EditorUtility.SetDirty(pipelineAsset);

            GraphicsSettings.defaultRenderPipeline = pipelineAsset;

            // Android'de hangi kalite kademesi seçilirse seçilsin URP pipeline'ı aktif olsun
            int initialQuality = QualitySettings.GetQualityLevel();
            int qualityCount = QualitySettings.names.Length;
            for (int i = 0; i < qualityCount; i++)
            {
                QualitySettings.SetQualityLevel(i, applyExpensiveChanges: false);
                QualitySettings.renderPipeline = pipelineAsset;
            }

            QualitySettings.SetQualityLevel(initialQuality, applyExpensiveChanges: false);
            QualitySettings.renderPipeline = pipelineAsset;
            AssetDatabase.SaveAssets();
            Debug.Log("[Bizim Mahalle] URP 17 Mobil Pipeline yapılandırıldı (opaqueLayerMask=-1, transparentLayerMask=-1, DepthPriming=Disabled, tüm kalite seviyeleri atandı).");
        }

        private static Font LoadUiFont()
        {
            Font poppins = AssetDatabase.LoadAssetAtPath<Font>(FontPath + "/Poppins-Bold.ttf");
            if (poppins != null)
            {
                Debug.Log("[Bizim Mahalle] UI fontu yüklendi: Poppins-Bold.ttf (TR/EN SIL OFL 1.1)");
                return poppins;
            }

            return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        }

        private static Material CreateOrUpdateMaterial(string name, Color color)
        {
            string path = $"{MatPath}/{name}.mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                Shader shader = Shader.Find("Universal Render Pipeline/Simple Lit")
                                ?? Shader.Find("Universal Render Pipeline/Lit")
                                ?? Shader.Find("Standard");
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, path);
            }

            if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", color);
            else mat.color = color;

            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static T CreateOrLoadAsset<T>(string path) where T : ScriptableObject
        {
            T asset = AssetDatabase.LoadAssetAtPath<T>(path);
            if (asset == null)
            {
                asset = ScriptableObject.CreateInstance<T>();
                AssetDatabase.CreateAsset(asset, path);
            }

            return asset;
        }

        private static CharacterProfile[] CreateCharacterProfiles()
        {
            CharacterProfile necmi = CreateOrLoadAsset<CharacterProfile>(CharSoPath + "/Char_BocuNecmi.asset");
            necmi.characterId = CharacterId.BocuNecmi;
            necmi.displayNameKey = "char_necmi_name";
            necmi.abilityNameKey = "ability_necmi_name";
            necmi.descriptionKey = "char_necmi_desc";
            necmi.unlockSimitCost = 0;
            necmi.abilityType = CharacterAbilityType.NecmiWingGlide;
            necmi.abilityDuration = 4.0f;
            necmi.assignedChaser = ChaserType.TerlikliTeyze;
            necmi.placeholderColor = new Color(0.24f, 0.62f, 0.96f);
            necmi.costumes = new[]
            {
                new CostumeDefinition
                {
                    costumeId = "necmi_doktor",
                    displayNameKey = "char_necmi_name",
                    simitCost = 0,
                    iapProductId = IAPManager.ProductCostumeNecmiDoktor,
                    tintColor = new Color(0.92f, 0.96f, 1f)
                }
            };
            EditorUtility.SetDirty(necmi);

            CharacterProfile kadir = CreateOrLoadAsset<CharacterProfile>(CharSoPath + "/Char_HirtKadir.asset");
            kadir.characterId = CharacterId.MahalleDelikanlisi;
            kadir.displayNameKey = "char_kadir_name";
            kadir.abilityNameKey = "ability_kadir_name";
            kadir.descriptionKey = "char_kadir_desc";
            kadir.unlockSimitCost = 400;
            kadir.abilityType = CharacterAbilityType.KadirHeavyDash;
            kadir.abilityDuration = 4.0f;
            kadir.assignedChaser = ChaserType.AlacakliBakkal;
            kadir.placeholderColor = new Color(0.18f, 0.22f, 0.28f);
            kadir.costumes = new[]
            {
                new CostumeDefinition
                {
                    costumeId = "kadir_dugun",
                    displayNameKey = "char_kadir_name",
                    simitCost = 0,
                    iapProductId = IAPManager.ProductCostumeKadirDugun,
                    tintColor = new Color(0.82f, 0.72f, 0.45f)
                }
            };
            EditorUtility.SetDirty(kadir);

            CharacterProfile bebe = CreateOrLoadAsset<CharacterProfile>(CharSoPath + "/Char_MahalleBebesi.asset");
            bebe.characterId = CharacterId.MahalleBebesi;
            bebe.displayNameKey = "char_bebe_name";
            bebe.abilityNameKey = "ability_bebe_name";
            bebe.descriptionKey = "char_bebe_desc";
            bebe.unlockSimitCost = 650;
            bebe.abilityType = CharacterAbilityType.BebeSuperJump;
            bebe.abilityDuration = 4.0f;
            bebe.assignedChaser = ChaserType.CorbaliTeyze;
            bebe.placeholderColor = new Color(0.20f, 0.78f, 0.38f);
            bebe.costumes = new[]
            {
                new CostumeDefinition
                {
                    costumeId = "bebe_super",
                    displayNameKey = "char_bebe_name",
                    simitCost = 0,
                    iapProductId = IAPManager.ProductCostumeBebeSuper,
                    tintColor = new Color(0.96f, 0.32f, 0.22f)
                }
            };
            EditorUtility.SetDirty(bebe);

            CharacterProfile abla = CreateOrLoadAsset<CharacterProfile>(CharSoPath + "/Char_MahalleAblasi.asset");
            abla.characterId = CharacterId.MahalleAblasi;
            abla.displayNameKey = "char_abla_name";
            abla.abilityNameKey = "ability_abla_name";
            abla.descriptionKey = "char_abla_desc";
            abla.unlockSimitCost = 900;
            abla.abilityType = CharacterAbilityType.AblaPopularFlow;
            abla.abilityDuration = 4.0f;
            abla.assignedChaser = ChaserType.TerlikliTeyze;
            abla.placeholderColor = new Color(0.88f, 0.36f, 0.68f);
            abla.costumes = new[]
            {
                new CostumeDefinition
                {
                    costumeId = "abla_festival",
                    displayNameKey = "char_abla_name",
                    simitCost = 0,
                    iapProductId = IAPManager.ProductCostumeAblaFestival,
                    tintColor = new Color(0.98f, 0.76f, 0.22f)
                }
            };
            EditorUtility.SetDirty(abla);

            return new[] { necmi, kadir, bebe, abla };
        }

        private static BiomeProfile[] CreateBiomeProfiles()
        {
            return new[]
            {
                ConfigureBiome("Biome_01_Mahalle", BiomeId.MahalleArasi, "biome_mahalle", 0f, false,
                    new Color(0.24f, 0.26f, 0.30f), new Color(0.82f, 0.89f, 0.96f), 0.007f,
                    new Color(1f, 0.96f, 0.88f), 1.25f, new Color(0.56f, 0.60f, 0.66f), new Color(0.56f, 0.80f, 0.98f)),

                ConfigureBiome("Biome_02_Pazar", BiomeId.PazarYeri, "biome_pazar", 550f, false,
                    new Color(0.30f, 0.27f, 0.25f), new Color(0.98f, 0.90f, 0.76f), 0.008f,
                    new Color(1f, 0.92f, 0.74f), 1.35f, new Color(0.66f, 0.58f, 0.50f), new Color(0.96f, 0.84f, 0.62f)),

                ConfigureBiome("Biome_03_Sahil", BiomeId.SahilYolu, "biome_sahil", 1100f, false,
                    new Color(0.26f, 0.30f, 0.34f), new Color(0.74f, 0.92f, 0.98f), 0.006f,
                    new Color(1f, 0.98f, 0.92f), 1.35f, new Color(0.54f, 0.68f, 0.76f), new Color(0.42f, 0.82f, 0.98f)),

                ConfigureBiome("Biome_04_Kopru", BiomeId.KopruTrafigi, "biome_kopru", 1650f, false,
                    new Color(0.22f, 0.23f, 0.27f), new Color(0.96f, 0.74f, 0.62f), 0.008f,
                    new Color(1f, 0.76f, 0.56f), 1.20f, new Color(0.58f, 0.46f, 0.48f), new Color(0.94f, 0.62f, 0.48f)),

                ConfigureBiome("Biome_05_GeceSanayi", BiomeId.GeceSanayisi, "biome_sanayi", 2200f, true,
                    new Color(0.14f, 0.15f, 0.18f), new Color(0.10f, 0.12f, 0.20f), 0.011f,
                    new Color(1f, 0.76f, 0.42f), 0.75f, new Color(0.24f, 0.26f, 0.36f), new Color(0.07f, 0.09f, 0.16f))
            };
        }

        private static BiomeProfile ConfigureBiome(
            string fileName, BiomeId id, string key, float unlockDist, bool isNight,
            Color road, Color fog, float fogDens, Color sun, float sunInt, Color ambient, Color sky)
        {
            BiomeProfile bp = CreateOrLoadAsset<BiomeProfile>($"{BiomeSoPath}/{fileName}.asset");
            bp.biomeId = id;
            bp.nameKey = key;
            bp.unlockDistanceMeters = unlockDist;
            bp.isNightBiome = isNight;
            bp.roadColor = road;
            bp.fogColor = fog;
            bp.fogDensity = fogDens;
            bp.sunLightColor = sun;
            bp.sunLightIntensity = sunInt;
            bp.ambientLightColor = ambient;
            bp.cameraBackgroundColor = sky;
            EditorUtility.SetDirty(bp);
            return bp;
        }

        private static TrackSegment CreateTrackSegmentPrefab(
            Material roadMat, Material sidewalkMat, Material lineMat, Material poleMat,
            Material bldgWarm, Material bldgTerra, Material bldgMint, Material bldgCream,
            Material windowMat, Material treeLeaf, Material treeTrunk, Material lampGlow, Material awningMat)
        {
            GameObject root = new GameObject("TrackSegment_Greybox");
            TrackSegment seg = root.AddComponent<TrackSegment>();
            SetSerializedFloat(seg, "length", 30f);

            // Asfalt (üst yüzey tam Y = 0)
            CreateBoxChild(root.transform, "Road", new Vector3(0f, -0.25f, 15f), new Vector3(8.6f, 0.5f, 30f), roadMat, keepCollider: true);

            // Sol ve sağ kaldırımlar + bordür
            CreateBoxChild(root.transform, "SidewalkLeft", new Vector3(-6.2f, 0.05f, 15f), new Vector3(3.8f, 0.6f, 30f), sidewalkMat, keepCollider: false);
            CreateBoxChild(root.transform, "SidewalkRight", new Vector3(6.2f, 0.05f, 15f), new Vector3(3.8f, 0.6f, 30f), sidewalkMat, keepCollider: false);

            // Kesikli beyaz şerit çizgileri
            for (int i = 0; i < 6; i++)
            {
                float z = 2.5f + i * 5f;
                CreateBoxChild(root.transform, $"DashL_{i}", new Vector3(-1.25f, 0.015f, z), new Vector3(0.14f, 0.02f, 2.4f), lineMat, keepCollider: false);
                CreateBoxChild(root.transform, $"DashR_{i}", new Vector3(1.25f, 0.015f, z), new Vector3(0.14f, 0.02f, 2.4f), lineMat, keepCollider: false);
            }

            // Yol kenarı sürekli çizgileri
            CreateBoxChild(root.transform, "EdgeLineL", new Vector3(-4.0f, 0.015f, 15f), new Vector3(0.10f, 0.02f, 30f), lineMat, keepCollider: false);
            CreateBoxChild(root.transform, "EdgeLineR", new Vector3(4.0f, 0.015f, 15f), new Vector3(0.10f, 0.02f, 30f), lineMat, keepCollider: false);

            // Sokak lambaları (parlayan başlık dahil)
            for (int side = -1; side <= 1; side += 2)
            {
                float x = side * 4.75f;
                CreateBoxChild(root.transform, $"LampPole_{side}", new Vector3(x, 2.7f, 15f), new Vector3(0.18f, 5.4f, 0.18f), poleMat, keepCollider: false);
                CreateBoxChild(root.transform, $"LampArm_{side}", new Vector3(x - side * 0.55f, 5.3f, 15f), new Vector3(1.2f, 0.14f, 0.14f), poleMat, keepCollider: false);
                CreateBoxChild(root.transform, $"LampGlow_{side}", new Vector3(x - side * 0.95f, 5.15f, 15f), new Vector3(0.45f, 0.18f, 0.35f), lampGlow, keepCollider: false);
            }

            // Stilize mahalle apartmanları ve dükkan tenteleri (sol & sağ)
            AddMahalleBuilding(root.transform, "BldgL1", -10.5f, 7.5f, 7.2f, 9.5f, 12.0f, bldgWarm, windowMat, awningMat, faceDir: 1f);
            AddMahalleBuilding(root.transform, "BldgL2", -10.8f, 22.5f, 7.8f, 12.2f, 11.5f, bldgMint, windowMat, null, faceDir: 1f);
            AddMahalleBuilding(root.transform, "BldgR1", 10.6f, 8.0f, 7.5f, 11.0f, 12.5f, bldgTerra, windowMat, awningMat, faceDir: -1f);
            AddMahalleBuilding(root.transform, "BldgR2", 10.4f, 22.8f, 7.2f, 8.8f, 11.0f, bldgCream, windowMat, null, faceDir: -1f);

            // Kaldırım ağaçları
            AddStreetTree(root.transform, "TreeL", -5.6f, 3.5f, treeTrunk, treeLeaf);
            AddStreetTree(root.transform, "TreeR", 5.6f, 19.5f, treeTrunk, treeLeaf);

            return SaveAsPrefab<TrackSegment>(root, PrefabPath + "/TrackSegment_Greybox.prefab");
        }

        private static void AddMahalleBuilding(
            Transform parent, string name, float x, float z, float width, float height, float depth,
            Material bodyMat, Material windowMat, Material awningMat, float faceDir)
        {
            GameObject b = CreateBoxChild(parent, name, new Vector3(x, height * 0.5f, z), new Vector3(width, height, depth), bodyMat, keepCollider: false);
            float faceX = x + faceDir * (width * 0.5f + 0.04f);

            // Pencereler (2 kat x 2 sütun)
            for (int row = 0; row < 2; row++)
            {
                float wy = 4.2f + row * 2.8f;
                if (wy > height - 1.2f) break;
                for (int col = -1; col <= 1; col += 2)
                {
                    CreateBoxChild(parent, $"{name}_W{row}_{col}", new Vector3(faceX, wy, z + col * 2.6f), new Vector3(0.08f, 1.45f, 1.8f), windowMat, keepCollider: false);
                }
            }

            // Zemin kat dükkan tentesi
            if (awningMat != null)
            {
                GameObject aw = CreateBoxChild(parent, $"{name}_Awning", new Vector3(faceX + faceDir * 0.65f, 2.75f, z), new Vector3(1.5f, 0.25f, depth * 0.65f), awningMat, keepCollider: false);
                aw.transform.localRotation = Quaternion.Euler(0f, 0f, faceDir * -16f);
            }
        }

        private static void AddStreetTree(Transform parent, string name, float x, float z, Material trunkMat, Material leafMat)
        {
            CreateBoxChild(parent, $"{name}_Trunk", new Vector3(x, 1.35f, z), new Vector3(0.36f, 2.7f, 0.36f), trunkMat, keepCollider: false);
            CreateSphereChild(parent, $"{name}_Crown1", new Vector3(x, 3.2f, z), new Vector3(2.2f, 2.0f, 2.2f), leafMat);
            CreateSphereChild(parent, $"{name}_Crown2", new Vector3(x, 4.15f, z), new Vector3(1.5f, 1.4f, 1.5f), leafMat);
        }

        private static SimpleObstacle CreateOverturnedSofaPrefab(Material sofaMat, Material darkMat)
        {
            // Yolda devrilmiş komik koltuk / tam blok engeli (Hırt Kadir devirebilir!)
            GameObject root = new GameObject("Obs_FullBlock_Koltuk");
            SimpleObstacle obs = root.AddComponent<SimpleObstacle>();
            SetSerializedEnum(obs, "kind", (int)ObstacleKind.FullBlock);
            SetSerializedBool(obs, "isLightObstacle", true);

            CreateBoxChild(root.transform, "SofaBody", new Vector3(0f, 1.15f, 0f), new Vector3(2.0f, 2.3f, 2.2f), sofaMat, keepCollider: true);
            CreateBoxChild(root.transform, "SofaBack", new Vector3(0f, 1.45f, 0.85f), new Vector3(2.05f, 1.5f, 0.45f), darkMat, keepCollider: false);

            return SaveAsPrefab<SimpleObstacle>(root, PrefabPath + "/Obs_FullBlock.prefab");
        }

        private static SimpleObstacle CreateRoadworkBarrierPrefab(Material orangeMat, Material whiteMat)
        {
            GameObject root = new GameObject("Obs_LowBarrier_YolCalismasi");
            SimpleObstacle obs = root.AddComponent<SimpleObstacle>();
            SetSerializedEnum(obs, "kind", (int)ObstacleKind.LowBarrier);
            SetSerializedBool(obs, "isLightObstacle", true);

            CreateBoxChild(root.transform, "BarrierBase", new Vector3(0f, 0.475f, 0f), new Vector3(2.0f, 0.95f, 0.75f), orangeMat, keepCollider: true);
            CreateBoxChild(root.transform, "Stripe", new Vector3(0f, 0.65f, -0.39f), new Vector3(1.85f, 0.22f, 0.05f), whiteMat, keepCollider: false);

            return SaveAsPrefab<SimpleObstacle>(root, PrefabPath + "/Obs_LowBarrier.prefab");
        }

        private static SimpleObstacle CreateMarketAwningPrefab(Material awningMat, Material darkMat)
        {
            GameObject root = new GameObject("Obs_HighGate_PazarTentesi");
            SimpleObstacle obs = root.AddComponent<SimpleObstacle>();
            SetSerializedEnum(obs, "kind", (int)ObstacleKind.HighGate);
            SetSerializedBool(obs, "isLightObstacle", true);

            CreateBoxChild(root.transform, "AwningBeam", new Vector3(0f, 1.75f, 0f), new Vector3(2.2f, 1.2f, 0.85f), awningMat, keepCollider: true);
            CreateBoxChild(root.transform, "PoleL", new Vector3(-1.05f, 1.15f, 0f), new Vector3(0.12f, 2.3f, 0.12f), darkMat, keepCollider: false);
            CreateBoxChild(root.transform, "PoleR", new Vector3(1.05f, 1.15f, 0f), new Vector3(0.12f, 2.3f, 0.12f), darkMat, keepCollider: false);

            return SaveAsPrefab<SimpleObstacle>(root, PrefabPath + "/Obs_HighGate.prefab");
        }

        private static SimpleObstacle CreateRampCarPrefab(Material carMat, Material rampMat, Material wheelMat)
        {
            GameObject root = new GameObject("Obs_RampCar");
            SimpleObstacle obs = root.AddComponent<SimpleObstacle>();
            SetSerializedEnum(obs, "kind", (int)ObstacleKind.RampCar);
            SetSerializedBool(obs, "canRunOnRoof", true);

            CreateBoxChild(root.transform, "CarBody", new Vector3(0f, 0.82f, 1.5f), new Vector3(2.0f, 1.65f, 4.6f), carMat, keepCollider: true);
            GameObject ramp = CreateBoxChild(root.transform, "FrontRamp", new Vector3(0f, 0.72f, -2.35f), new Vector3(1.95f, 0.25f, 3.6f), rampMat, keepCollider: true);
            ramp.transform.localRotation = Quaternion.Euler(-26f, 0f, 0f);
            CreateBoxChild(root.transform, "Wheels", new Vector3(0f, 0.3f, 1.5f), new Vector3(2.1f, 0.55f, 3.6f), wheelMat, keepCollider: false);

            return SaveAsPrefab<SimpleObstacle>(root, PrefabPath + "/Obs_RampCar.prefab");
        }

        private static SimpleObstacle CreateParkedSedanDoorPrefab(Material carMat, Material hazardMat, Material darkMat)
        {
            GameObject root = new GameObject("Obs_ParkedSedanDoor");
            SimpleObstacle obs = root.AddComponent<SimpleObstacle>();
            SetSerializedEnum(obs, "kind", (int)ObstacleKind.ParkedSedanDoor);
            SetSerializedBool(obs, "canRunOnRoof", true);

            OpeningDoorBehavior doorBeh = root.AddComponent<OpeningDoorBehavior>();

            CreateBoxChild(root.transform, "Body", new Vector3(0f, 0.8f, 0f), new Vector3(1.9f, 1.6f, 4.2f), carMat, keepCollider: true);
            CreateBoxChild(root.transform, "Cabin", new Vector3(0f, 1.55f, 0.1f), new Vector3(1.65f, 0.55f, 2.2f), darkMat, keepCollider: false);

            GameObject leftPivot = new GameObject("LeftDoorPivot");
            leftPivot.transform.SetParent(root.transform, false);
            leftPivot.transform.localPosition = new Vector3(-0.95f, 0.8f, 0.6f);
            CreateBoxChild(leftPivot.transform, "LeftDoorMesh", new Vector3(0f, 0f, -0.6f), new Vector3(0.14f, 1.15f, 1.25f), carMat, keepCollider: true);

            GameObject rightPivot = new GameObject("RightDoorPivot");
            rightPivot.transform.SetParent(root.transform, false);
            rightPivot.transform.localPosition = new Vector3(0.95f, 0.8f, 0.6f);
            CreateBoxChild(rightPivot.transform, "RightDoorMesh", new Vector3(0f, 0f, -0.6f), new Vector3(0.14f, 1.15f, 1.25f), carMat, keepCollider: true);

            GameObject hazard = CreateBoxChild(root.transform, "HazardLight", new Vector3(0f, 1.85f, -1.9f), new Vector3(1.6f, 0.25f, 0.25f), hazardMat, keepCollider: false);

            SerializedObject so = new SerializedObject(doorBeh);
            so.FindProperty("leftDoorPivot").objectReferenceValue = leftPivot.transform;
            so.FindProperty("rightDoorPivot").objectReferenceValue = rightPivot.transform;
            so.FindProperty("hazardLightVisual").objectReferenceValue = hazard;
            so.ApplyModifiedPropertiesWithoutUndo();

            return SaveAsPrefab<SimpleObstacle>(root, PrefabPath + "/Obs_ParkedSedanDoor.prefab");
        }

        private static SimpleObstacle CreateDolmusPrefab(Material dolmusMat, Material signalMat, Material darkMat)
        {
            GameObject root = new GameObject("Obs_Dolmus");
            SimpleObstacle obs = root.AddComponent<SimpleObstacle>();
            SetSerializedEnum(obs, "kind", (int)ObstacleKind.Dolmus);
            SetSerializedBool(obs, "canRunOnRoof", true);

            DolmusLaneChanger dolmus = root.AddComponent<DolmusLaneChanger>();

            GameObject bodyVisual = new GameObject("BodyVisual");
            bodyVisual.transform.SetParent(root.transform, false);
            CreateBoxChild(bodyVisual.transform, "VanMesh", new Vector3(0f, 1.1f, 0f), new Vector3(2.0f, 2.2f, 4.8f), dolmusMat, keepCollider: true);
            CreateBoxChild(bodyVisual.transform, "Windshield", new Vector3(0f, 1.55f, -2.41f), new Vector3(1.75f, 0.7f, 0.06f), darkMat, keepCollider: false);
            GameObject leftSig = CreateBoxChild(bodyVisual.transform, "LeftSignal", new Vector3(-0.88f, 0.95f, -2.44f), new Vector3(0.35f, 0.35f, 0.14f), signalMat, keepCollider: false);
            GameObject rightSig = CreateBoxChild(bodyVisual.transform, "RightSignal", new Vector3(0.88f, 0.95f, -2.44f), new Vector3(0.35f, 0.35f, 0.14f), signalMat, keepCollider: false);

            SerializedObject so = new SerializedObject(dolmus);
            so.FindProperty("bodyVisual").objectReferenceValue = bodyVisual.transform;
            so.FindProperty("leftSignalVisual").objectReferenceValue = leftSig;
            so.FindProperty("rightSignalVisual").objectReferenceValue = rightSig;
            so.ApplyModifiedPropertiesWithoutUndo();

            return SaveAsPrefab<SimpleObstacle>(root, PrefabPath + "/Obs_Dolmus.prefab");
        }

        private static CollectibleItem CreateSimitPrefab(Material simitMat, Material sesameMat)
        {
            GameObject root = new GameObject("Item_Simit");
            SphereCollider col = root.AddComponent<SphereCollider>();
            col.radius = 0.82f;
            col.isTrigger = true;
            Rigidbody rb = root.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;

            // Halka şeklinde stilize Türk simidi (8 altın parça + susam vurgusu)
            const int ringPieces = 8;
            const float ringRadius = 0.34f;
            for (int i = 0; i < ringPieces; i++)
            {
                float ang = (i * Mathf.PI * 2f) / ringPieces;
                Vector3 pos = new Vector3(Mathf.Cos(ang) * ringRadius, Mathf.Sin(ang) * ringRadius, 0f);
                CreateSphereChild(root.transform, $"Crust_{i}", pos, new Vector3(0.24f, 0.24f, 0.22f), simitMat);
                if (i % 2 == 0)
                {
                    CreateSphereChild(root.transform, $"Sesame_{i}", pos * 1.15f, new Vector3(0.08f, 0.08f, 0.08f), sesameMat);
                }
            }

            CollectibleItem item = root.AddComponent<CollectibleItem>();
            SetSerializedEnum(item, "itemType", (int)CollectibleType.Simit);
            return SaveAsPrefab<CollectibleItem>(root, PrefabPath + "/Item_Simit.prefab");
        }

        private static CollectibleItem CreateTeaPrefab(Material teaMat, Material rimMat)
        {
            GameObject root = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            root.name = "PU_Tea";
            root.transform.localScale = new Vector3(0.62f, 0.65f, 0.62f);
            root.GetComponent<Renderer>().sharedMaterial = teaMat;
            root.GetComponent<Collider>().isTrigger = true;
            AddKinematicTriggerRigidbody(root);
            CreateBoxChild(root.transform, "Saucer", new Vector3(0f, -0.85f, 0f), new Vector3(1.5f, 0.15f, 1.5f), rimMat, keepCollider: false);
            CollectibleItem item = root.AddComponent<CollectibleItem>();
            SetSerializedEnum(item, "itemType", (int)CollectibleType.Tea);
            return SaveAsPrefab<CollectibleItem>(root, PrefabPath + "/PU_Tea.prefab");
        }

        private static CollectibleItem CreateNazarPrefab(Material blueMat, Material whiteMat, Material darkMat)
        {
            GameObject root = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            root.name = "PU_Nazar";
            root.transform.localScale = new Vector3(0.9f, 0.9f, 0.35f);
            root.GetComponent<Renderer>().sharedMaterial = blueMat;
            root.GetComponent<Collider>().isTrigger = true;
            AddKinematicTriggerRigidbody(root);
            CreateSphereChild(root.transform, "WhiteRing", Vector3.zero, new Vector3(0.65f, 0.65f, 1.05f), whiteMat);
            CreateSphereChild(root.transform, "Pupil", Vector3.zero, new Vector3(0.32f, 0.32f, 1.15f), darkMat);
            CollectibleItem item = root.AddComponent<CollectibleItem>();
            SetSerializedEnum(item, "itemType", (int)CollectibleType.Nazar);
            return SaveAsPrefab<CollectibleItem>(root, PrefabPath + "/PU_Nazar.prefab");
        }

        private static CollectibleItem CreateMagnetPrefab(Material redMat, Material tipMat)
        {
            GameObject root = GameObject.CreatePrimitive(PrimitiveType.Cube);
            root.name = "PU_Magnet";
            root.transform.localScale = new Vector3(0.85f, 0.85f, 0.4f);
            root.GetComponent<Renderer>().sharedMaterial = redMat;
            root.GetComponent<Collider>().isTrigger = true;
            AddKinematicTriggerRigidbody(root);
            CreateBoxChild(root.transform, "TipL", new Vector3(-0.35f, 0.55f, 0f), new Vector3(0.28f, 0.3f, 1.05f), tipMat, keepCollider: false);
            CreateBoxChild(root.transform, "TipR", new Vector3(0.35f, 0.55f, 0f), new Vector3(0.28f, 0.3f, 1.05f), tipMat, keepCollider: false);
            CollectibleItem item = root.AddComponent<CollectibleItem>();
            SetSerializedEnum(item, "itemType", (int)CollectibleType.Magnet);
            return SaveAsPrefab<CollectibleItem>(root, PrefabPath + "/PU_Magnet.prefab");
        }

        private static CollectibleItem CreateCarpetPrefab(Material carpetMat, Material borderMat)
        {
            GameObject root = GameObject.CreatePrimitive(PrimitiveType.Cube);
            root.name = "PU_Carpet";
            root.transform.localScale = new Vector3(1.1f, 0.14f, 1.45f);
            root.GetComponent<Renderer>().sharedMaterial = carpetMat;
            root.GetComponent<Collider>().isTrigger = true;
            AddKinematicTriggerRigidbody(root);
            CreateBoxChild(root.transform, "GoldPattern", new Vector3(0f, 0.55f, 0f), new Vector3(0.65f, 0.1f, 0.72f), borderMat, keepCollider: false);
            CollectibleItem item = root.AddComponent<CollectibleItem>();
            SetSerializedEnum(item, "itemType", (int)CollectibleType.Carpet);
            return SaveAsPrefab<CollectibleItem>(root, PrefabPath + "/PU_Carpet.prefab");
        }

        private static void AddKinematicTriggerRigidbody(GameObject go)
        {
            Rigidbody rb = go.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        private static void BuildGameplayScene(
            CharacterProfile[] characters,
            BiomeProfile[] biomes,
            Material matRoad,
            Material matPlayer,
            Material matChaser,
            Material matNazar,
            Material matCarpet,
            Material matTea,
            Material matWhite,
            Material matDark,
            Material matSkin,
            Material matSlipper,
            Material matAccent)
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            // NewScene sonrasında tüm prefab ve ScriptableObject referanslarını diskten taze yükle
            RunBalanceConfig balanceConfig = AssetDatabase.LoadAssetAtPath<RunBalanceConfig>(SoPath + "/DefaultRunBalance.asset");
            TrackSegment segmentPrefab = LoadPrefabComponent<TrackSegment>(PrefabPath + "/TrackSegment_Greybox.prefab");
            SimpleObstacle fullBlockPrefab = LoadPrefabComponent<SimpleObstacle>(PrefabPath + "/Obs_FullBlock.prefab");
            SimpleObstacle lowBarrierPrefab = LoadPrefabComponent<SimpleObstacle>(PrefabPath + "/Obs_LowBarrier.prefab");
            SimpleObstacle highGatePrefab = LoadPrefabComponent<SimpleObstacle>(PrefabPath + "/Obs_HighGate.prefab");
            SimpleObstacle rampCarPrefab = LoadPrefabComponent<SimpleObstacle>(PrefabPath + "/Obs_RampCar.prefab");
            SimpleObstacle parkedDoorPrefab = LoadPrefabComponent<SimpleObstacle>(PrefabPath + "/Obs_ParkedSedanDoor.prefab");
            SimpleObstacle dolmusPrefab = LoadPrefabComponent<SimpleObstacle>(PrefabPath + "/Obs_Dolmus.prefab");
            CollectibleItem simitPrefab = LoadPrefabComponent<CollectibleItem>(PrefabPath + "/Item_Simit.prefab");
            CollectibleItem teaPrefab = LoadPrefabComponent<CollectibleItem>(PrefabPath + "/PU_Tea.prefab");
            CollectibleItem nazarPrefab = LoadPrefabComponent<CollectibleItem>(PrefabPath + "/PU_Nazar.prefab");
            CollectibleItem magnetPrefab = LoadPrefabComponent<CollectibleItem>(PrefabPath + "/PU_Magnet.prefab");
            CollectibleItem carpetPrefab = LoadPrefabComponent<CollectibleItem>(PrefabPath + "/PU_Carpet.prefab");

            Camera mainCam = Object.FindFirstObjectByType<Camera>();
            CameraFollow cameraFollow = mainCam.gameObject.AddComponent<CameraFollow>();
            mainCam.clearFlags = CameraClearFlags.SolidColor;
            mainCam.cullingMask = ~0;
            mainCam.nearClipPlane = 0.2f;
            mainCam.farClipPlane = 180f;
            mainCam.transform.position = new Vector3(0f, 5.4f, -7.8f);
            mainCam.transform.LookAt(new Vector3(0f, 1.5f, 6f));
            if (mainCam.GetComponent<UniversalAdditionalCameraData>() == null)
            {
                mainCam.gameObject.AddComponent<UniversalAdditionalCameraData>();
            }

            Light sunLight = Object.FindFirstObjectByType<Light>();
            if (sunLight != null)
            {
                sunLight.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
                sunLight.intensity = 1.25f;
                if (sunLight.GetComponent<UniversalAdditionalLightData>() == null)
                {
                    sunLight.gameObject.AddComponent<UniversalAdditionalLightData>();
                }
            }

            // Systems
            GameObject systems = new GameObject("Systems");
            systems.AddComponent<PerformanceBootstrap>();
            GameManager gameManager = systems.AddComponent<GameManager>();
            SwipeInputReader inputReader = systems.AddComponent<SwipeInputReader>();
            FloatingOrigin floatingOrigin = systems.AddComponent<FloatingOrigin>();
            PowerUpManager powerUpManager = systems.AddComponent<PowerUpManager>();
            NearMissDetector nearMissDetector = systems.AddComponent<NearMissDetector>();
            OnboardingController onboarding = systems.AddComponent<OnboardingController>();
            BiomeManager biomeManager = systems.AddComponent<BiomeManager>();
            LocalizationManager localization = systems.AddComponent<LocalizationManager>();
            AudioManager audioManager = systems.AddComponent<AudioManager>();
            SaveManager saveManager = systems.AddComponent<SaveManager>();
            DailyMissionManager missionManager = systems.AddComponent<DailyMissionManager>();
            ShopAndCollectionManager shopManager = systems.AddComponent<ShopAndCollectionManager>();
            LeaderboardManager leaderboardManager = systems.AddComponent<LeaderboardManager>();
            AdsAndConsentManager adsManager = systems.AddComponent<AdsAndConsentManager>();
            IAPManager iapManager = systems.AddComponent<IAPManager>();

            AudioSource bgmSrc = CreateChildAudioSource(systems.transform, "BgmSource");
            AudioSource sfxSrc = CreateChildAudioSource(systems.transform, "SfxSource");
            AudioSource voiceSrc = CreateChildAudioSource(systems.transform, "VoiceSource");

            // TrackGenerator
            GameObject trackObj = new GameObject("TrackGenerator");
            TrackGenerator trackGen = trackObj.AddComponent<TrackGenerator>();
            GameObject poolContainer = new GameObject("PoolContainer");
            poolContainer.transform.SetParent(trackObj.transform, false);

            // Player (stilize sevimli karakter: pijama gövde, iri gözler, antenler, terlikler, sırt kanatları)
            GameObject playerObj = new GameObject("Player");
            playerObj.transform.position = new Vector3(0f, 0.05f, 0f);
            CharacterController cc = playerObj.AddComponent<CharacterController>();
            cc.radius = 0.35f;
            cc.height = 1.8f;
            cc.center = new Vector3(0f, 0.9f, 0f);
            PlayerController playerController = playerObj.AddComponent<PlayerController>();
            CharacterAbilityController abilityController = playerObj.AddComponent<CharacterAbilityController>();

            GameObject playerVisual = new GameObject("Visual");
            playerVisual.transform.SetParent(playerObj.transform, false);
            playerVisual.transform.localPosition = new Vector3(0f, 0.9f, 0f);

            GameObject playerTorso = CreateBoxChild(playerVisual.transform, "Torso", new Vector3(0f, -0.05f, 0f), new Vector3(0.68f, 0.88f, 0.46f), matPlayer, keepCollider: false);
            CreateBoxChild(playerVisual.transform, "PajamaStripe", new Vector3(0f, -0.05f, 0f), new Vector3(0.71f, 0.14f, 0.49f), matWhite, keepCollider: false);
            CreateSphereChild(playerVisual.transform, "Head", new Vector3(0f, 0.62f, 0.04f), new Vector3(0.58f, 0.56f, 0.54f), matSkin);
            CreateSphereChild(playerVisual.transform, "EyeL", new Vector3(-0.14f, 0.68f, 0.28f), new Vector3(0.18f, 0.20f, 0.10f), matWhite);
            CreateSphereChild(playerVisual.transform, "EyeR", new Vector3(0.14f, 0.68f, 0.28f), new Vector3(0.18f, 0.20f, 0.10f), matWhite);
            CreateSphereChild(playerVisual.transform, "PupilL", new Vector3(-0.14f, 0.68f, 0.33f), new Vector3(0.08f, 0.09f, 0.05f), matDark);
            CreateSphereChild(playerVisual.transform, "PupilR", new Vector3(0.14f, 0.68f, 0.33f), new Vector3(0.08f, 0.09f, 0.05f), matDark);
            CreateBoxChild(playerVisual.transform, "WingL", new Vector3(-0.34f, 0.08f, -0.26f), new Vector3(0.14f, 0.55f, 0.26f), matAccent, keepCollider: false);
            CreateBoxChild(playerVisual.transform, "WingR", new Vector3(0.34f, 0.08f, -0.26f), new Vector3(0.14f, 0.55f, 0.26f), matAccent, keepCollider: false);
            CreateBoxChild(playerVisual.transform, "LegL", new Vector3(-0.18f, -0.64f, 0f), new Vector3(0.22f, 0.42f, 0.24f), matPlayer, keepCollider: false);
            CreateBoxChild(playerVisual.transform, "LegR", new Vector3(0.18f, -0.64f, 0f), new Vector3(0.22f, 0.42f, 0.24f), matPlayer, keepCollider: false);
            CreateBoxChild(playerVisual.transform, "SlipperL", new Vector3(-0.18f, -0.84f, 0.08f), new Vector3(0.26f, 0.12f, 0.40f), matSlipper, keepCollider: false);
            CreateBoxChild(playerVisual.transform, "SlipperR", new Vector3(0.18f, -0.84f, 0.08f), new Vector3(0.26f, 0.12f, 0.40f), matSlipper, keepCollider: false);

            GameObject nazarVis = CreateSphereChild(playerObj.transform, "NazarShieldVisual", new Vector3(0f, 1.0f, 0f), new Vector3(1.8f, 1.8f, 1.8f), matNazar);
            nazarVis.SetActive(false);
            GameObject carpetVis = CreateBoxChild(playerObj.transform, "CarpetVisual", new Vector3(0f, -0.05f, 0f), new Vector3(1.4f, 0.12f, 2.0f), matCarpet, keepCollider: false);
            carpetVis.SetActive(false);
            GameObject teaVis = CreateSphereChild(playerObj.transform, "TeaAuraVisual", new Vector3(0f, 0.9f, -0.6f), new Vector3(0.7f, 0.7f, 0.7f), matTea);
            teaVis.SetActive(false);

            // Chaser (stilize Terlikli Teyze / kovalayan figürü)
            GameObject chaserObj = new GameObject("Chaser");
            chaserObj.transform.position = new Vector3(0f, 0f, -10f);
            ChaserController chaserController = chaserObj.AddComponent<ChaserController>();
            GameObject chaserVisual = new GameObject("Visual");
            chaserVisual.transform.SetParent(chaserObj.transform, false);
            chaserVisual.transform.localPosition = new Vector3(0f, 0.95f, 0f);
            CreateBoxChild(chaserVisual.transform, "ChaserDress", new Vector3(0f, -0.15f, 0f), new Vector3(0.84f, 1.15f, 0.56f), matChaser, keepCollider: false);
            CreateSphereChild(chaserVisual.transform, "ChaserHead", new Vector3(0f, 0.65f, 0f), new Vector3(0.56f, 0.56f, 0.54f), matSkin);
            CreateBoxChild(chaserVisual.transform, "ChaserScarf", new Vector3(0f, 0.78f, -0.05f), new Vector3(0.62f, 0.34f, 0.58f), matWhite, keepCollider: false);
            CreateBoxChild(chaserVisual.transform, "FlyingSlipper", new Vector3(0.54f, 0.35f, 0.25f), new Vector3(0.22f, 0.12f, 0.42f), matSlipper, keepCollider: false);

            // EventSystem (Unity 6 New Input System UI)
            GameObject eventSys = new GameObject("EventSystem");
            eventSys.AddComponent<EventSystem>();
            eventSys.AddComponent<InputSystemUIInputModule>();

            // Portrait Canvas & Tam Arayüz
            BuildCompletePortraitCanvas(
                gameManager, powerUpManager, abilityController, nearMissDetector, onboarding, biomeManager,
                saveManager, missionManager, shopManager, leaderboardManager, adsManager, iapManager,
                localization, audioManager, trackGen, playerObj.transform);

            // Tüm SerializedObject Referanslarını Bağla
            WireObject(cameraFollow, ("target", playerObj.transform));

            WireObject(gameManager,
                ("balanceConfig", balanceConfig),
                ("powerUpManager", powerUpManager),
                ("abilityController", abilityController));

            WireObject(floatingOrigin,
                ("player", playerController),
                ("cameraFollow", cameraFollow),
                ("chaserController", chaserController),
                ("trackGenerator", trackGen));

            WireObject(playerController,
                ("gameManager", gameManager),
                ("inputReader", inputReader),
                ("powerUpManager", powerUpManager),
                ("abilityController", abilityController),
                ("chaserController", chaserController),
                ("onboardingController", onboarding),
                ("visualRoot", playerVisual.transform));

            WireObject(abilityController,
                ("gameManager", gameManager),
                ("inputReader", inputReader),
                ("powerUpManager", powerUpManager),
                ("playerVisualMount", playerVisual.transform),
                ("fallbackPlayerRenderer", playerTorso.GetComponent<Renderer>()),
                ("chaserVisualMount", chaserVisual.transform));
            SetSerializedArray(abilityController, "availableCharacters", characters);

            WireObject(chaserController,
                ("gameManager", gameManager),
                ("playerTransform", playerObj.transform));

            WireObject(powerUpManager,
                ("gameManager", gameManager),
                ("playerTransform", playerObj.transform),
                ("trackGenerator", trackGen),
                ("nazarShieldVisual", nazarVis),
                ("carpetVisual", carpetVis),
                ("teaAuraVisual", teaVis));

            WireObject(nearMissDetector,
                ("gameManager", gameManager),
                ("playerController", playerController),
                ("powerUpManager", powerUpManager),
                ("abilityController", abilityController));

            WireObject(onboarding,
                ("gameManager", gameManager),
                ("playerTransform", playerObj.transform),
                ("chaserController", chaserController));

            WireObject(trackGen,
                ("gameManager", gameManager),
                ("playerTransform", playerObj.transform),
                ("poolContainer", poolContainer.transform),
                ("onboardingController", onboarding),
                ("segmentPrefab", segmentPrefab),
                ("fullBlockPrefab", fullBlockPrefab),
                ("lowBarrierPrefab", lowBarrierPrefab),
                ("highGatePrefab", highGatePrefab),
                ("rampCarPrefab", rampCarPrefab),
                ("parkedSedanDoorPrefab", parkedDoorPrefab),
                ("dolmusPrefab", dolmusPrefab),
                ("simitPrefab", simitPrefab),
                ("teaPrefab", teaPrefab),
                ("nazarPrefab", nazarPrefab),
                ("magnetPrefab", magnetPrefab),
                ("carpetPrefab", carpetPrefab));

            WireObject(biomeManager,
                ("gameManager", gameManager),
                ("directionalLight", sunLight),
                ("mainCamera", mainCam),
                ("sharedRoadMaterial", matRoad));
            SetSerializedArray(biomeManager, "biomes", biomes);

            WireObject(audioManager,
                ("bgmSource", bgmSrc),
                ("sfxSource", sfxSrc),
                ("voiceSource", voiceSrc),
                ("gameManager", gameManager),
                ("playerController", playerController),
                ("abilityController", abilityController),
                ("powerUpManager", powerUpManager),
                ("nearMissDetector", nearMissDetector));

            WireObject(saveManager,
                ("localizationManager", localization),
                ("audioManager", audioManager),
                ("abilityController", abilityController),
                ("biomeManager", biomeManager));

            WireObject(missionManager,
                ("saveManager", saveManager),
                ("gameManager", gameManager),
                ("nearMissDetector", nearMissDetector),
                ("powerUpManager", powerUpManager),
                ("abilityController", abilityController));

            WireObject(shopManager,
                ("saveManager", saveManager),
                ("abilityController", abilityController),
                ("biomeManager", biomeManager));

            WireObject(leaderboardManager, ("saveManager", saveManager));
            WireObject(adsManager, ("saveManager", saveManager));
            WireObject(iapManager, ("saveManager", saveManager), ("shopManager", shopManager));

            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene, ScenePath))
            {
                throw new System.InvalidOperationException($"[Bizim Mahalle] Sahne kaydedilemedi: {ScenePath}");
            }

            Debug.Log("[Bizim Mahalle] Gameplay.unity sahnesi ve 12 prefab + DefaultRunBalance + 4 karakter + 5 biyom bağlantıları doğrulandı ve kaydedildi.");
        }

        private static void BuildCompletePortraitCanvas(
            GameManager gameManager, PowerUpManager powerUpManager, CharacterAbilityController abilityController,
            NearMissDetector nearMissDetector, OnboardingController onboarding, BiomeManager biomeManager,
            SaveManager saveManager, DailyMissionManager missionManager, ShopAndCollectionManager shopManager,
            LeaderboardManager leaderboardManager, AdsAndConsentManager adsManager, IAPManager iapManager,
            LocalizationManager localization, AudioManager audioManager, TrackGenerator trackGen, Transform playerTransform)
        {
            GameObject canvasObj = new GameObject("Canvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasObj.AddComponent<GraphicRaycaster>();

            PrototypeHUD hud = canvasObj.AddComponent<PrototypeHUD>();
            MainMenuController menu = canvasObj.AddComponent<MainMenuController>();

            // Üst HUD (kamera çentiği / durum çubuğu için güvenli boşluklu)
            Text scoreText = CreateLabel(canvasObj.transform, "ScoreText", "0", 64, new Vector2(0.5f, 1f), new Vector2(0f, -125f));
            Text distText = CreateLabel(canvasObj.transform, "DistanceText", "0 m", 38, new Vector2(0.5f, 1f), new Vector2(0f, -190f));
            Text simitText = CreateLabel(canvasObj.transform, "SimitText", "Simit: 0", 38, new Vector2(0f, 1f), new Vector2(165f, -125f));
            Text speedText = CreateLabel(canvasObj.transform, "SpeedText", "14.0 m/s", 32, new Vector2(0f, 1f), new Vector2(165f, -180f));
            Text fpsText = CreateLabel(canvasObj.transform, "FpsText", "60 FPS", 30, new Vector2(1f, 1f), new Vector2(-120f, -110f));
            Text biomeBanner = CreateLabel(canvasObj.transform, "BiomeBannerText", "Mahalle Arası", 48, new Vector2(0.5f, 1f), new Vector2(0f, -275f));
            Text nearMissText = CreateLabel(canvasObj.transform, "NearMissText", "KIL PAYI!", 54, new Vector2(0.5f, 0.68f), Vector2.zero);
            nearMissText.color = new Color(1f, 0.9f, 0.15f);

            Button pauseBtn = CreateButton(canvasObj.transform, "PauseButton", "||", new Vector2(1f, 1f), new Vector2(-100f, -190f), new Vector2(110f, 90f));
            UnityEventTools.AddPersistentListener(pauseBtn.onClick, menu.OnClickPause);

            // Yetenek Butonu ve Barı (sağ alt; bar alt kenara yaslı, yazıyı kapatmaz)
            Button abilityBtn = CreateButton(canvasObj.transform, "AbilityButton", "YETENEK", new Vector2(1f, 0f), new Vector2(-170f, 175f), new Vector2(240f, 100f));
            Image abilityBar = CreateFilledBar(abilityBtn.transform, "AbilityFill", new Color(0.2f, 0.85f, 0.4f), new Vector2(0f, -42f), new Vector2(240f, 16f));

            // 4 Güçlendirici Göstergesi (sol alt)
            Image teaBar = CreateFilledBar(canvasObj.transform, "TeaBarFill", new Color(0.85f, 0.25f, 0.15f), new Vector2(-340f, -680f), new Vector2(220f, 26f));
            Image magnetBar = CreateFilledBar(canvasObj.transform, "MagnetBarFill", new Color(0.95f, 0.20f, 0.20f), new Vector2(-340f, -720f), new Vector2(220f, 26f));
            Image carpetBar = CreateFilledBar(canvasObj.transform, "CarpetBarFill", new Color(0.65f, 0.20f, 0.85f), new Vector2(-340f, -760f), new Vector2(220f, 26f));
            GameObject nazarBadge = CreateBadge(canvasObj.transform, "NazarBadge", new Color(0.1f, 0.35f, 0.95f), new Vector2(-420f, -620f), new Vector2(70f, 70f));

            // İlk 30 sn Yazısız Eğitim İkonları (sadece ok sembollü görseller)
            RectTransform hIcon = CreateTutorialArrow(canvasObj.transform, "SwipeHorizontalIcon", "←   →");
            RectTransform uIcon = CreateTutorialArrow(canvasObj.transform, "SwipeUpIcon", "↑");
            RectTransform dIcon = CreateTutorialArrow(canvasObj.transform, "SwipeDownIcon", "↓");

            // Paneller (ana menü yarı şeffaf — arkada canlı 3D mahalle görünür)
            GameObject mainMenuPanel = CreatePanel(canvasObj.transform, "MainMenuPanel", new Color(0.06f, 0.08f, 0.14f, 0.50f));
            CreateLocalizedLabel(mainMenuPanel.transform, "Title", "game_title", 84, new Vector2(0.5f, 0.84f), Vector2.zero);
            Text walletText = CreateLabel(mainMenuPanel.transform, "WalletSimitText", "Simit: 0", 42, new Vector2(0.5f, 0.74f), Vector2.zero);
            Text bestText = CreateLabel(mainMenuPanel.transform, "BestScoreText", "Rekor: 0", 38, new Vector2(0.5f, 0.69f), Vector2.zero);
            BindButton(CreateButton(mainMenuPanel.transform, "PlayBtn", "OYNA", new Vector2(0.5f, 0.54f), Vector2.zero, new Vector2(480f, 110f)), menu.OnClickPlay);
            BindButton(CreateButton(mainMenuPanel.transform, "ShopBtn", "MAĞAZA", new Vector2(0.5f, 0.43f), Vector2.zero, new Vector2(420f, 88f)), menu.OnClickOpenShop);
            BindButton(CreateButton(mainMenuPanel.transform, "MissionsBtn", "GÖREVLER", new Vector2(0.5f, 0.34f), Vector2.zero, new Vector2(420f, 88f)), menu.OnClickOpenMissions);
            BindButton(CreateButton(mainMenuPanel.transform, "BiomesBtn", "BÖLÜMLER", new Vector2(0.5f, 0.25f), Vector2.zero, new Vector2(420f, 88f)), menu.OnClickOpenBiomes);
            BindButton(CreateButton(mainMenuPanel.transform, "LeaderboardBtn", "SIRALAMA", new Vector2(0.32f, 0.15f), Vector2.zero, new Vector2(300f, 84f)), menu.OnClickLeaderboard);
            BindButton(CreateButton(mainMenuPanel.transform, "SettingsBtn", "AYARLAR", new Vector2(0.68f, 0.15f), Vector2.zero, new Vector2(300f, 84f)), menu.OnClickOpenSettings);

            // Mağaza Paneli
            GameObject shopPanel = CreatePanel(canvasObj.transform, "ShopPanel", new Color(0.08f, 0.10f, 0.18f, 0.94f));
            CreateLocalizedLabel(shopPanel.transform, "ShopTitle", "btn_shop", 64, new Vector2(0.5f, 0.86f), Vector2.zero);
            BindIntButton(CreateButton(shopPanel.transform, "Char0Btn", "Böcük Necmi (Ücretsiz)", new Vector2(0.5f, 0.70f), Vector2.zero, new Vector2(620f, 92f)), menu.OnClickSelectOrBuyCharacter, 0);
            BindIntButton(CreateButton(shopPanel.transform, "Char1Btn", "Mahalle Delikanlısı (400 Simit)", new Vector2(0.5f, 0.59f), Vector2.zero, new Vector2(620f, 92f)), menu.OnClickSelectOrBuyCharacter, 1);
            BindIntButton(CreateButton(shopPanel.transform, "Char2Btn", "Mahallenin Bebesi (650 Simit)", new Vector2(0.5f, 0.48f), Vector2.zero, new Vector2(620f, 92f)), menu.OnClickSelectOrBuyCharacter, 2);
            BindIntButton(CreateButton(shopPanel.transform, "Char3Btn", "Mahallenin Ablası (900 Simit)", new Vector2(0.5f, 0.37f), Vector2.zero, new Vector2(620f, 92f)), menu.OnClickSelectOrBuyCharacter, 3);
            Button noAdsBtn = CreateButton(shopPanel.transform, "NoAdsBtn", "Zorunlu Reklamları Kaldır", new Vector2(0.5f, 0.25f), Vector2.zero, new Vector2(620f, 88f));
            BindButton(noAdsBtn, menu.OnClickBuyNoAds);
            BindButton(CreateButton(shopPanel.transform, "ShopBackBtn", "GERİ", new Vector2(0.5f, 0.13f), Vector2.zero, new Vector2(360f, 84f)), menu.OnClickBackToMenu);

            // Görevler Paneli
            GameObject missionsPanel = CreatePanel(canvasObj.transform, "MissionsPanel", new Color(0.08f, 0.10f, 0.18f, 0.94f));
            CreateLocalizedLabel(missionsPanel.transform, "MissionsTitle", "btn_missions", 64, new Vector2(0.5f, 0.85f), Vector2.zero);
            Text missionsSummary = CreateLabel(missionsPanel.transform, "MissionsSummaryText", "...", 36, new Vector2(0.5f, 0.60f), Vector2.zero);
            missionsSummary.rectTransform.sizeDelta = new Vector2(880f, 420f);
            BindIntButton(CreateButton(missionsPanel.transform, "Claim0", "1. Ödülü Al", new Vector2(0.22f, 0.32f), Vector2.zero, new Vector2(260f, 80f)), menu.OnClickClaimMission, 0);
            BindIntButton(CreateButton(missionsPanel.transform, "Claim1", "2. Ödülü Al", new Vector2(0.50f, 0.32f), Vector2.zero, new Vector2(260f, 80f)), menu.OnClickClaimMission, 1);
            BindIntButton(CreateButton(missionsPanel.transform, "Claim2", "3. Ödülü Al", new Vector2(0.78f, 0.32f), Vector2.zero, new Vector2(260f, 80f)), menu.OnClickClaimMission, 2);
            BindButton(CreateButton(missionsPanel.transform, "MissionsBackBtn", "GERİ", new Vector2(0.5f, 0.15f), Vector2.zero, new Vector2(360f, 84f)), menu.OnClickBackToMenu);

            // Bölümler Paneli
            GameObject biomesPanel = CreatePanel(canvasObj.transform, "BiomesPanel", new Color(0.08f, 0.10f, 0.18f, 0.94f));
            CreateLocalizedLabel(biomesPanel.transform, "BiomesTitle", "btn_biomes", 64, new Vector2(0.5f, 0.86f), Vector2.zero);
            BindIntButton(CreateButton(biomesPanel.transform, "Biome0", "1. Mahalle Arası", new Vector2(0.5f, 0.72f), Vector2.zero, new Vector2(560f, 86f)), menu.OnClickSelectBiome, 0);
            BindIntButton(CreateButton(biomesPanel.transform, "Biome1", "2. Pazar Yeri", new Vector2(0.5f, 0.61f), Vector2.zero, new Vector2(560f, 86f)), menu.OnClickSelectBiome, 1);
            BindIntButton(CreateButton(biomesPanel.transform, "Biome2", "3. Sahil Yolu", new Vector2(0.5f, 0.50f), Vector2.zero, new Vector2(560f, 86f)), menu.OnClickSelectBiome, 2);
            BindIntButton(CreateButton(biomesPanel.transform, "Biome3", "4. Köprü Trafiği", new Vector2(0.5f, 0.39f), Vector2.zero, new Vector2(560f, 86f)), menu.OnClickSelectBiome, 3);
            BindIntButton(CreateButton(biomesPanel.transform, "Biome4", "5. Gece Sanayisi", new Vector2(0.5f, 0.28f), Vector2.zero, new Vector2(560f, 86f)), menu.OnClickSelectBiome, 4);
            BindButton(CreateButton(biomesPanel.transform, "BiomesBackBtn", "GERİ", new Vector2(0.5f, 0.14f), Vector2.zero, new Vector2(360f, 84f)), menu.OnClickBackToMenu);

            // Ayarlar Paneli
            GameObject settingsPanel = CreatePanel(canvasObj.transform, "SettingsPanel", new Color(0.08f, 0.10f, 0.18f, 0.94f));
            CreateLocalizedLabel(settingsPanel.transform, "SettingsTitle", "btn_settings", 64, new Vector2(0.5f, 0.85f), Vector2.zero);
            BindButton(CreateButton(settingsPanel.transform, "LangBtn", "TR / EN Dil Değiştir", new Vector2(0.5f, 0.69f), Vector2.zero, new Vector2(580f, 88f)), menu.OnClickToggleLanguage);
            BindButton(CreateButton(settingsPanel.transform, "MusicBtn", "Müzik Aç / Kapat", new Vector2(0.5f, 0.58f), Vector2.zero, new Vector2(580f, 84f)), menu.OnClickToggleMusic);
            BindButton(CreateButton(settingsPanel.transform, "SfxBtn", "Efekt Sesleri Aç / Kapat", new Vector2(0.5f, 0.48f), Vector2.zero, new Vector2(580f, 84f)), menu.OnClickToggleSfx);
            BindButton(CreateButton(settingsPanel.transform, "VoiceBtn", "Aile Seslendirmeleri Aç / Kapat", new Vector2(0.5f, 0.38f), Vector2.zero, new Vector2(580f, 84f)), menu.OnClickToggleVoice);
            BindButton(CreateButton(settingsPanel.transform, "PrivacyBtn", "Gizlilik ve Reklam Tercihleri", new Vector2(0.5f, 0.27f), Vector2.zero, new Vector2(580f, 84f)), menu.OnClickPrivacyOptions);
            BindButton(CreateButton(settingsPanel.transform, "SettingsBackBtn", "GERİ", new Vector2(0.5f, 0.14f), Vector2.zero, new Vector2(360f, 84f)), menu.OnClickBackToMenu);

            // Duraklatma Paneli
            GameObject pausePanel = CreatePanel(canvasObj.transform, "PausePanel", new Color(0.05f, 0.07f, 0.12f, 0.88f));
            CreateLocalizedLabel(pausePanel.transform, "PauseTitle", "paused_title", 64, new Vector2(0.5f, 0.72f), Vector2.zero);
            BindButton(CreateButton(pausePanel.transform, "ResumeBtn", "DEVAM ET", new Vector2(0.5f, 0.55f), Vector2.zero, new Vector2(460f, 96f)), menu.OnClickResume);
            BindButton(CreateButton(pausePanel.transform, "PauseRestartBtn", "TEKRAR OYNA", new Vector2(0.5f, 0.43f), Vector2.zero, new Vector2(460f, 92f)), menu.OnClickPlay);
            BindButton(CreateButton(pausePanel.transform, "PauseMenuBtn", "ANA MENÜ", new Vector2(0.5f, 0.31f), Vector2.zero, new Vector2(460f, 92f)), menu.OnClickBackToMenu);

            // Oyun Sonu Paneli
            GameObject gameOverPanel = CreatePanel(canvasObj.transform, "GameOverPanel", new Color(0.10f, 0.05f, 0.08f, 0.90f));
            CreateLocalizedLabel(gameOverPanel.transform, "GameOverTitle", "gameover_title", 72, new Vector2(0.5f, 0.78f), Vector2.zero);
            Text finalText = CreateLabel(gameOverPanel.transform, "FinalDistanceText", "Skor: 0", 42, new Vector2(0.5f, 0.66f), Vector2.zero);
            Button reviveBtn = CreateButton(gameOverPanel.transform, "ReviveAdBtn", "REKLAM İZLE & DEVAM ET", new Vector2(0.5f, 0.52f), Vector2.zero, new Vector2(620f, 96f));
            BindButton(reviveBtn, menu.OnClickReviveWithAd);
            Button doubleSimitBtn = CreateButton(gameOverPanel.transform, "DoubleSimitBtn", "2X SİMİT (REKLAM)", new Vector2(0.5f, 0.41f), Vector2.zero, new Vector2(620f, 92f));
            BindButton(doubleSimitBtn, menu.OnClickDoubleSimitWithAd);
            BindButton(CreateButton(gameOverPanel.transform, "RestartBtn", "TEKRAR OYNA", new Vector2(0.5f, 0.29f), Vector2.zero, new Vector2(480f, 92f)), menu.OnClickPlay);
            BindButton(CreateButton(gameOverPanel.transform, "MenuBtn", "ANA MENÜ", new Vector2(0.5f, 0.18f), Vector2.zero, new Vector2(480f, 86f)), menu.OnClickBackToMenu);

            // HUD ve MainMenuController referanslarını bağla
            WireObject(hud,
                ("gameManager", gameManager),
                ("powerUpManager", powerUpManager),
                ("abilityController", abilityController),
                ("nearMissDetector", nearMissDetector),
                ("onboardingController", onboarding),
                ("biomeManager", biomeManager),
                ("distanceText", distText),
                ("scoreText", scoreText),
                ("simitText", simitText),
                ("speedText", speedText),
                ("fpsText", fpsText),
                ("biomeBannerText", biomeBanner),
                ("abilityBarFill", abilityBar),
                ("abilityButton", abilityBtn),
                ("teaBarFill", teaBar),
                ("magnetBarFill", magnetBar),
                ("carpetBarFill", carpetBar),
                ("nazarBadge", nazarBadge),
                ("nearMissText", nearMissText),
                ("swipeHorizontalIcon", hIcon),
                ("swipeUpIcon", uIcon),
                ("swipeDownIcon", dIcon),
                ("finalDistanceText", finalText));

            WireObject(menu,
                ("gameManager", gameManager),
                ("saveManager", saveManager),
                ("missionManager", missionManager),
                ("shopManager", shopManager),
                ("leaderboardManager", leaderboardManager),
                ("adsManager", adsManager),
                ("iapManager", iapManager),
                ("localizationManager", localization),
                ("audioManager", audioManager),
                ("powerUpManager", powerUpManager),
                ("trackGenerator", trackGen),
                ("playerTransform", playerTransform),
                ("mainMenuPanel", mainMenuPanel),
                ("shopPanel", shopPanel),
                ("missionsPanel", missionsPanel),
                ("biomesPanel", biomesPanel),
                ("settingsPanel", settingsPanel),
                ("pausePanel", pausePanel),
                ("gameOverPanel", gameOverPanel),
                ("walletSimitText", walletText),
                ("bestScoreText", bestText),
                ("missionsSummaryText", missionsSummary),
                ("reviveAdButton", reviveBtn),
                ("doubleSimitAdButton", doubleSimitBtn),
                ("noAdsButton", noAdsBtn));
        }

        // --- Yardımcı Metodlar ---
        private static GameObject CreateBoxChild(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat, bool keepCollider)
        {
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = name;
            cube.transform.SetParent(parent, false);
            cube.transform.localPosition = pos;
            cube.transform.localScale = scale;
            cube.GetComponent<Renderer>().sharedMaterial = mat;
            if (!keepCollider) Object.DestroyImmediate(cube.GetComponent<Collider>());
            return cube;
        }

        private static GameObject CreateSphereChild(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat)
        {
            GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            sphere.name = name;
            sphere.transform.SetParent(parent, false);
            sphere.transform.localPosition = pos;
            sphere.transform.localScale = scale;
            sphere.GetComponent<Renderer>().sharedMaterial = mat;
            Object.DestroyImmediate(sphere.GetComponent<Collider>());
            return sphere;
        }

        private static AudioSource CreateChildAudioSource(Transform parent, string name)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            AudioSource src = go.AddComponent<AudioSource>();
            src.playOnAwake = false;
            return src;
        }

        private static T SaveAsPrefab<T>(GameObject instance, string path) where T : Component
        {
            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(instance, path, out bool success);
            Object.DestroyImmediate(instance);
            if (!success || prefab == null)
            {
                throw new System.InvalidOperationException($"[Bizim Mahalle] Prefab kaydedilemedi: {path}");
            }

            T comp = prefab.GetComponent<T>();
            if (comp == null)
            {
                throw new System.InvalidOperationException($"[Bizim Mahalle] Prefab üzerinde {typeof(T).Name} bileşeni bulunamadı: {path}");
            }

            EditorUtility.SetDirty(prefab);
            return comp;
        }

        private static T LoadPrefabComponent<T>(string path) where T : Component
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
            {
                throw new System.InvalidOperationException($"[Bizim Mahalle] Prefab diskten yüklenemedi: {path}");
            }

            T comp = prefab.GetComponent<T>();
            if (comp == null)
            {
                throw new System.InvalidOperationException($"[Bizim Mahalle] Yüklenen prefab üzerinde {typeof(T).Name} yok: {path}");
            }

            return comp;
        }

        private static GameObject CreatePanel(Transform parent, string name, Color color)
        {
            GameObject panel = new GameObject(name, typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(parent, false);
            RectTransform rt = panel.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            panel.GetComponent<Image>().color = color;
            return panel;
        }

        private static Text CreateLabel(Transform parent, string name, string text, int fontSize, Vector2 anchor, Vector2 offset)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.anchoredPosition = offset;
            rt.sizeDelta = new Vector2(820f, 110f);

            Text lbl = go.GetComponent<Text>();
            if (_uiFont != null)
            {
                lbl.font = _uiFont;
            }
            lbl.text = text;
            lbl.fontSize = fontSize;
            lbl.alignment = TextAnchor.MiddleCenter;
            lbl.horizontalOverflow = HorizontalWrapMode.Wrap;
            lbl.verticalOverflow = VerticalWrapMode.Overflow;
            lbl.color = Color.white;
            return lbl;
        }

        private static Text CreateLocalizedLabel(Transform parent, string name, string key, int fontSize, Vector2 anchor, Vector2 offset)
        {
            Text lbl = CreateLabel(parent, name, key, fontSize, anchor, offset);
            LocalizedText loc = lbl.gameObject.AddComponent<LocalizedText>();
            SerializedObject so = new SerializedObject(loc);
            so.FindProperty("localizationKey").stringValue = key;
            so.ApplyModifiedPropertiesWithoutUndo();
            return lbl;
        }

        private static Button CreateButton(Transform parent, string name, string label, Vector2 anchor, Vector2 offset, Vector2 size)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.anchoredPosition = offset;
            rt.sizeDelta = size;
            go.GetComponent<Image>().color = new Color(0.18f, 0.48f, 0.88f, 0.96f);

            Text txt = CreateLabel(go.transform, "Label", label, 34, new Vector2(0.5f, 0.5f), Vector2.zero);
            txt.rectTransform.sizeDelta = size;
            return go.GetComponent<Button>();
        }

        private static Image CreateFilledBar(Transform parent, string name, Color color, Vector2 anchoredPos, Vector2 size)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
            Image img = go.GetComponent<Image>();
            img.color = color;
            img.type = Image.Type.Filled;
            img.fillMethod = Image.FillMethod.Horizontal;
            img.fillAmount = 1f;
            return img;
        }

        private static GameObject CreateBadge(Transform parent, string name, Color color, Vector2 anchoredPos, Vector2 size)
        {
            GameObject go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            RectTransform rt = go.GetComponent<RectTransform>();
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
            go.GetComponent<Image>().color = color;
            go.SetActive(false);
            return go;
        }

        private static RectTransform CreateTutorialArrow(Transform parent, string name, string symbol)
        {
            Text txt = CreateLabel(parent, name, symbol, 120, new Vector2(0.5f, 0.46f), Vector2.zero);
            txt.color = new Color(1f, 0.92f, 0.25f);
            txt.gameObject.SetActive(false);
            return txt.rectTransform;
        }

        private static void BindButton(Button btn, UnityEngine.Events.UnityAction action)
        {
            UnityEventTools.AddPersistentListener(btn.onClick, action);
        }

        private static void BindIntButton(Button btn, UnityEngine.Events.UnityAction<int> action, int arg)
        {
            UnityEventTools.AddIntPersistentListener(btn.onClick, action, arg);
        }

        private static void WireObject(Object target, params (string prop, Object value)[] bindings)
        {
            SerializedObject so = new SerializedObject(target);
            so.Update();
            for (int i = 0; i < bindings.Length; i++)
            {
                SerializedProperty p = so.FindProperty(bindings[i].prop);
                if (p == null)
                {
                    throw new System.InvalidOperationException($"[Bizim Mahalle] SerializedProperty bulunamadı: {target.GetType().Name}.{bindings[i].prop}");
                }

                if (bindings[i].value == null)
                {
                    throw new System.InvalidOperationException($"[Bizim Mahalle] Null referans atanamaz: {target.GetType().Name}.{bindings[i].prop}");
                }

                p.objectReferenceValue = bindings[i].value;
            }

            so.ApplyModifiedPropertiesWithoutUndo();
            so.Update();
            for (int i = 0; i < bindings.Length; i++)
            {
                SerializedProperty p = so.FindProperty(bindings[i].prop);
                if (p.objectReferenceValue == null)
                {
                    throw new System.InvalidOperationException($"[Bizim Mahalle] Referans kaydı doğrulanamadı: {target.GetType().Name}.{bindings[i].prop} (tip uyuşmazlığı veya silinmiş nesne)");
                }
            }

            EditorUtility.SetDirty(target);
        }

        private static void SetSerializedArray<T>(Object target, string propName, T[] values) where T : Object
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty p = so.FindProperty(propName);
            if (p == null) return;
            p.arraySize = values.Length;
            for (int i = 0; i < values.Length; i++)
            {
                p.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            }

            so.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(target);
        }

        private static void SetSerializedFloat(Object target, string propName, float value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty p = so.FindProperty(propName);
            if (p != null) p.floatValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetSerializedBool(Object target, string propName, bool value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty p = so.FindProperty(propName);
            if (p != null) p.boolValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetSerializedEnum(Object target, string propName, int value)
        {
            SerializedObject so = new SerializedObject(target);
            SerializedProperty p = so.FindProperty(propName);
            if (p != null) p.enumValueIndex = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
#endif
