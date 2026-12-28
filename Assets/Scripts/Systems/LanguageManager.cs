using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SevenFloorsHorror.Systems
{
    public enum GameLanguage
    {
        Arabic,
        English,
        French,
        Spanish,
        Portuguese
    }

    /// <summary>
    /// Multi-language localization manager supporting Arabic (RTL), English, French, Spanish, and Portuguese (LTR).
    /// Persists the player's selection in PlayerPrefs and notifies all UI elements on change.
    /// </summary>
    public class LanguageManager : MonoBehaviour
    {
        public static LanguageManager Instance { get; private set; }

        public const string PrefLanguageKey = "Game_SelectedLanguage";
        public const string PrefLanguageChosenKey = "Game_LanguageChosen";

        public GameLanguage CurrentLanguage { get; private set; } = GameLanguage.English;
        public bool IsRTL => CurrentLanguage == GameLanguage.Arabic;
        public bool HasChosenLanguage => PlayerPrefs.GetInt(PrefLanguageChosenKey, 0) == 1;

        public event Action<GameLanguage> OnLanguageChanged;

        private readonly Dictionary<string, string[]> _translations = new Dictionary<string, string[]>
        {
            // Order: [0]=Arabic, [1]=English, [2]=French, [3]=Spanish, [4]=Portuguese
            ["btn_backpack"] = new[] { "حقيبة", "Bag", "Sac", "Bolsa", "Mochila" },
            ["btn_attack"] = new[] { "هجوم", "Attack", "Attaque", "Atacar", "Atacar" },
            ["btn_size"] = new[] { "حجم", "Size", "Taille", "Tamaño", "Tamanho" },
            ["btn_interact"] = new[] { "تفاعل", "Use", "Action", "Usar", "Usar" },
            ["btn_phone"] = new[] { "هاتف", "Phone", "Tél", "Tel", "Cel" },
            ["slot_sword"] = new[] { "سيف", "Sword", "Épée", "Espada", "Espada" },
            ["slot_light"] = new[] { "مصباح", "Light", "Lampe", "Linterna", "Lanterna" },
            ["slot_phone"] = new[] { "هاتف", "Phone", "Tél", "Tel", "Cel" },
            ["slot_elixir"] = new[] { "إكسير", "Elixir", "Élixir", "Elixir", "Elixir" },
            ["btn_hint"] = new[] { "تلميح (2)", "Hint (2)", "Indice (2)", "Pista (2)", "Dica (2)" },
            ["btn_train"] = new[] { "تطوير القوة", "Train", "Entraîner", "Entrenar", "Treinar" },
            ["btn_ask_moon"] = new[] { "سؤال: القمر", "Ask: Moon", "Lune ?", "Luna ?", "Lua ?" },
            ["btn_ask_doors"] = new[] { "سؤال: الأبواب", "Ask: Doors", "Portes ?", "Puertas ?", "Portas ?" },
            ["btn_watch_ad"] = new[] { "مشاهدة إعلان (5 للإكسير)", "Watch Ad (5 for Elixir)", "Voir pub (5 pour Élixir)", "Ver anuncio (5 para Elixir)", "Ver anúncio (5 p/ Elixir)" },
            ["btn_buy_1"] = new[] { "شراء 1 إكسير ($1)", "Buy 1 Elixir ($1)", "Acheter 1 Élixir (1$)", "Comprar 1 Elixir ($1)", "Comprar 1 Elixir ($1)" },
            ["btn_buy_2"] = new[] { "شراء 2 إكسير ($2)", "Buy 2 Elixirs ($2)", "Acheter 2 Élixirs (2$)", "Comprar 2 Elixires ($2)", "Comprar 2 Elixires ($2)" },
            ["lang_title"] = new[] { "اختر لغتك", "Choose Your Language", "Choisissez votre langue", "Elige tu idioma", "Escolha seu idioma" },
            ["quest_escape_f7"] = new[] { "مهمة النظام: اهرب من الطابق السابع بتقليص حجمك", "System Quest: Escape Floor 7 by shrinking", "Quête : Échappez-vous de l'étage 7", "Misión: Escapa del piso 7 encogiéndote", "Missão: Escape do 7º andar encolhendo" },
            ["hint_1"] = new[] { "تلميح 1: قلّص حجمك إلى نملة للهروب وتقليل اهتزازاتك.", "Hint 1: Shrink to ant size to escape and silence vibrations.", "Indice 1 : Rétrécissez pour fuir et réduire les vibrations.", "Pista 1: Encógete al tamaño de hormiga para escapar.", "Dica 1: Encolha para o tamanho de formiga para escapar." },
            ["hint_2"] = new[] { "تلميح 2: اصمد لليلة السابعة واكسر نافذة لإدخال القمر الأحمر!", "Hint 2: Survive to Night 7 and break a window for the Blood Moon!", "Indice 2 : Survivez à la nuit 7 et brisez une fenêtre !", "Pista 2: ¡Sobrevive a la noche 7 y rompe una ventana!", "Dica 2: Sobreviva até a noite 7 e quebre uma janela!" },
            ["intro_notice"] = new[] { "أنت مسجون في الطابق السابع. قلّص حجمك للهروب!", "You are trapped on Floor 7. Shrink to escape!", "Prisonnier à l'étage 7. Rétrécissez pour fuir !", "Estás atrapado en el piso 7. ¡Encógete para escapar!", "Você está preso no 7º andar. Encolha para escapar!" }
        };

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            LoadLanguage();
        }

        private void LoadLanguage()
        {
            int saved = PlayerPrefs.GetInt(PrefLanguageKey, (int)GameLanguage.English);
            CurrentLanguage = (GameLanguage)Mathf.Clamp(saved, 0, 4);
        }

        public void SetLanguage(GameLanguage language)
        {
            CurrentLanguage = language;
            PlayerPrefs.SetInt(PrefLanguageKey, (int)language);
            PlayerPrefs.SetInt(PrefLanguageChosenKey, 1);
            PlayerPrefs.Save();
            OnLanguageChanged?.Invoke(CurrentLanguage);
        }

        public void SetLanguageByIndex(int index)
        {
            SetLanguage((GameLanguage)Mathf.Clamp(index, 0, 4));
        }

        public string Get(string key)
        {
            if (_translations.TryGetValue(key, out string[] arr))
            {
                int idx = Mathf.Clamp((int)CurrentLanguage, 0, arr.Length - 1);
                return arr[idx];
            }
            return key;
        }

        /// <summary>
        /// Aligns a Unity UI Text element based on RTL (Arabic) vs LTR (other languages).
        /// </summary>
        public void ApplyDirection(Text textComponent)
        {
            if (textComponent == null) return;
            switch (textComponent.alignment)
            {
                case TextAnchor.UpperLeft:
                case TextAnchor.UpperRight:
                    textComponent.alignment = IsRTL ? TextAnchor.UpperRight : TextAnchor.UpperLeft;
                    break;
                case TextAnchor.MiddleLeft:
                case TextAnchor.MiddleRight:
                    textComponent.alignment = IsRTL ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft;
                    break;
                case TextAnchor.LowerLeft:
                case TextAnchor.LowerRight:
                    textComponent.alignment = IsRTL ? TextAnchor.LowerRight : TextAnchor.LowerLeft;
                    break;
            }
        }
    }
}
