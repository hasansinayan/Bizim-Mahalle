using System;
using UnityEngine;
using Kornaaa.Player;
using Kornaaa.World;

namespace Kornaaa.Meta
{
    /// <summary>
    /// Karakter açma (Simit ile), kozmetik kostüm mağazası (Pay-to-Win ve şans kutusu yok)
    /// ve Bölüm Koleksiyonu başlangıç seçimini yönetir.
    /// </summary>
    public sealed class ShopAndCollectionManager : MonoBehaviour
    {
        [SerializeField] private SaveManager saveManager;
        [SerializeField] private CharacterAbilityController abilityController;
        [SerializeField] private BiomeManager biomeManager;

        public event Action OnCatalogChanged;

        public bool IsCharacterUnlocked(CharacterId id) =>
            saveManager != null && saveManager.Data.unlockedCharacterIds.Contains((int)id);

        public bool IsCostumeUnlocked(string costumeId) =>
            string.IsNullOrEmpty(costumeId) ||
            (saveManager != null && saveManager.Data.unlockedCostumeIds.Contains(costumeId));

        public bool IsBiomeUnlocked(BiomeId id) =>
            saveManager != null && saveManager.Data.unlockedBiomeIds.Contains((int)id);

        public bool TryUnlockOrSelectCharacter(CharacterId id)
        {
            if (saveManager == null || abilityController == null) return false;
            CharacterProfile profile = abilityController.GetProfile(id);
            if (profile == null) return false;

            if (!IsCharacterUnlocked(id))
            {
                if (!saveManager.TrySpendSimits(profile.unlockSimitCost))
                {
                    return false;
                }

                saveManager.Data.unlockedCharacterIds.Add((int)id);
            }

            saveManager.Data.selectedCharacterId = (int)id;
            saveManager.Save();

            abilityController.LoadCharacter(id, saveManager.GetSelectedCostume(id));
            OnCatalogChanged?.Invoke();
            return true;
        }

        public bool TryUnlockOrSelectCostumeWithSimits(CharacterId charId, string costumeId)
        {
            if (saveManager == null || abilityController == null || !IsCharacterUnlocked(charId)) return false;

            CharacterProfile profile = abilityController.GetProfile(charId);
            if (profile == null) return false;

            CostumeDefinition found = FindCostume(profile, costumeId);
            if (found == null) return false;

            if (!IsCostumeUnlocked(costumeId))
            {
                if (!string.IsNullOrEmpty(found.iapProductId) && found.simitCost <= 0)
                {
                    // Yalnızca kozmetik IAP ürünüdür; IAPManager üzerinden satın alınmalıdır
                    return false;
                }

                if (!saveManager.TrySpendSimits(found.simitCost))
                {
                    return false;
                }

                saveManager.Data.unlockedCostumeIds.Add(costumeId);
            }

            saveManager.SetSelectedCostume(charId, costumeId);
            if ((CharacterId)saveManager.Data.selectedCharacterId == charId)
            {
                abilityController.LoadCharacter(charId, costumeId);
            }

            OnCatalogChanged?.Invoke();
            return true;
        }

        public void GrantCosmeticFromIap(string iapProductId)
        {
            if (saveManager == null || abilityController == null || string.IsNullOrEmpty(iapProductId)) return;

            var roster = abilityController.AvailableCharacters;
            if (roster == null) return;

            for (int i = 0; i < roster.Length; i++)
            {
                CharacterProfile profile = roster[i];
                if (profile == null || profile.costumes == null) continue;

                for (int c = 0; c < profile.costumes.Length; c++)
                {
                    CostumeDefinition def = profile.costumes[c];
                    if (def != null && def.iapProductId == iapProductId)
                    {
                        if (!saveManager.Data.unlockedCostumeIds.Contains(def.costumeId))
                        {
                            saveManager.Data.unlockedCostumeIds.Add(def.costumeId);
                        }

                        saveManager.SetSelectedCostume(profile.characterId, def.costumeId);
                        if ((CharacterId)saveManager.Data.selectedCharacterId == profile.characterId)
                        {
                            abilityController.LoadCharacter(profile.characterId, def.costumeId);
                        }

                        saveManager.Save();
                        OnCatalogChanged?.Invoke();
                        return;
                    }
                }
            }
        }

        public bool TrySelectStartingBiome(BiomeId biomeId)
        {
            if (saveManager == null || !IsBiomeUnlocked(biomeId)) return false;

            saveManager.Data.selectedStartBiomeId = (int)biomeId;
            saveManager.Save();
            biomeManager?.SetStartingBiome(biomeId);
            OnCatalogChanged?.Invoke();
            return true;
        }

        private static CostumeDefinition FindCostume(CharacterProfile profile, string costumeId)
        {
            if (profile.costumes == null) return null;
            for (int i = 0; i < profile.costumes.Length; i++)
            {
                if (profile.costumes[i] != null && profile.costumes[i].costumeId == costumeId)
                {
                    return profile.costumes[i];
                }
            }

            return null;
        }
    }
}
