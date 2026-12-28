using UnityEngine;
using UnityEngine.UI;
using SevenFloorsHorror.Systems;

namespace SevenFloorsHorror.UI
{
    /// <summary>
    /// Attaches to any UI Text element to automatically translate and switch RTL/LTR
    /// alignment whenever LanguageManager updates the active language.
    /// </summary>
    [RequireComponent(typeof(Text))]
    public class LocalizedText : MonoBehaviour
    {
        public string TranslationKey;
        private Text _text;

        private void Awake()
        {
            _text = GetComponent<Text>();
        }

        private void OnEnable()
        {
            if (LanguageManager.Instance != null)
            {
                LanguageManager.Instance.OnLanguageChanged += OnLanguageChanged;
                Refresh();
            }
        }

        private void OnDisable()
        {
            if (LanguageManager.Instance != null)
                LanguageManager.Instance.OnLanguageChanged -= OnLanguageChanged;
        }

        private void OnLanguageChanged(GameLanguage _) => Refresh();

        public void Refresh()
        {
            if (_text == null || LanguageManager.Instance == null || string.IsNullOrEmpty(TranslationKey))
                return;

            _text.text = LanguageManager.Instance.Get(TranslationKey);
            LanguageManager.Instance.ApplyDirection(_text);
        }
    }
}
