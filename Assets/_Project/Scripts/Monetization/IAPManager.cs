using System;
using UnityEngine;
using Kornaaa.Meta;

namespace Kornaaa.Monetization
{
    /// <summary>
    /// Yalnızca kozmetik kostümler ve isteğe bağlı "Zorunlu Reklamları Kaldır" paketi.
    /// Kesinlikle Pay-to-Win veya şans kutusu içermez.
    /// </summary>
    public sealed class IAPManager : MonoBehaviour
    {
        public const string ProductNoAds = "com.bizimmahalle.noads";
        public const string ProductCostumeNecmiDoktor = "com.bizimmahalle.costume.necmi_doktor";
        public const string ProductCostumeKadirDugun = "com.bizimmahalle.costume.kadir_dugun";
        public const string ProductCostumeBebeSuper = "com.bizimmahalle.costume.bebe_super";
        public const string ProductCostumeAblaFestival = "com.bizimmahalle.costume.abla_festival";

        [SerializeField] private SaveManager saveManager;
        [SerializeField] private ShopAndCollectionManager shopManager;
        [SerializeField] private bool allowEditorPurchaseSimulation = true;

        public event Action<string> OnPurchaseSucceeded;
        public event Action<string> OnPurchaseFailed;

        public void BuyNoAds() => BuyProduct(ProductNoAds);

        public void BuyCosmeticProduct(string productId)
        {
            if (string.IsNullOrEmpty(productId)) return;
            BuyProduct(productId);
        }

        public void BuyProduct(string productId)
        {
#if UNITY_EDITOR
            if (allowEditorPurchaseSimulation)
            {
                Debug.Log($"[Bizim Mahalle] Editör IAP Simülasyonu başarılı: {productId}");
                GrantProduct(productId);
                return;
            }
#endif

            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                OnPurchaseFailed?.Invoke("offline");
                return;
            }

            // Unity Purchasing (com.unity.purchasing) kurulduğunda storeController.InitiatePurchase(productId) bağlanır
            // ve ProcessPurchase geri çağrısı doğrudan GrantProduct(productId) metodunu tetikler.
            Debug.Log($"[Bizim Mahalle] Google Play Billing satın alma başlatılıyor: {productId}");
        }

        public void GrantProduct(string productId)
        {
            if (productId == ProductNoAds)
            {
                if (saveManager != null)
                {
                    saveManager.Data.noAdsPurchased = true;
                    saveManager.Save();
                }

                OnPurchaseSucceeded?.Invoke(productId);
                return;
            }

            shopManager?.GrantCosmeticFromIap(productId);
            OnPurchaseSucceeded?.Invoke(productId);
        }

        public void RestorePurchases()
        {
            // Google Play Billing otomatik sahip olunan non-consumable ürünleri açılışta doğrular;
            // bu buton kullanıcıya manuel yenileme ve geri bildirim imkânı sunar.
            Debug.Log("[Bizim Mahalle] Satın alımlar Google Play hesabından yenileniyor...");
        }
    }
}
