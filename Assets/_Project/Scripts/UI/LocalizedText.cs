using TMPro;
using UnityEngine;
using Kornaaa.Core;

namespace Kornaaa.UI
{
    /// <summary>
    /// Herhangi bir TMP_Text objesine eklendiğinde TR/EN dil değişimini otomatik uygular.
    /// </summary>
    [RequireComponent(typeof(TMP_Text))]
    public sealed class LocalizedText : MonoBehaviour
    {
        [SerializeField] private string localizationKey;

        private TMP_Text _label;

        private void Awake()
        {
            _label = GetComponent<TMP_Text>();
        }

        private void OnEnable()
        {
            if (LocalizationManager.Instance != null)
            {
                LocalizationManager.Instance.OnLanguageChanged += Refresh;
            }

            Refresh();
        }

        private void OnDisable()
        {
            if (LocalizationManager.Instance != null)
            {
                LocalizationManager.Instance.OnLanguageChanged -= Refresh;
            }
        }

        public void SetKey(string newKey)
        {
            localizationKey = newKey;
            Refresh();
        }

        public void Refresh()
        {
            if (_label == null || LocalizationManager.Instance == null || string.IsNullOrEmpty(localizationKey))
            {
                return;
            }

            _label.text = LocalizationManager.Instance.Get(localizationKey);
        }
    }
}
