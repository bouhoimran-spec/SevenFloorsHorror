using UnityEngine;
using UnityEngine.UI;

namespace SevenFloorsHorror.UI
{
    /// <summary>
    /// Semi-transparent Free Fire-style HUD controller:
    /// - Top-Left: Mini-map + Floor badge
    /// - Bottom-Center: Ultra-thin HP & Stamina bars
    /// - Bottom-Left: Backpack button above virtual joystick
    /// - Top-Right: Quick-switch slots (Sword, Flashlight, Phone, Elixir)
    /// - Bottom-Right: Thumb-arc action buttons
    /// </summary>
    public class GameHUDController : MonoBehaviour
    {
        [Header("Top-Left Mini-map")]
        public Text MiniMapFloorText;
        public RectTransform MiniMapPlayerDot;

        [Header("Bottom-Center Thin Bars")]
        public Image HealthBarFill;
        public Image StaminaBarFill;

        [Header("Notifications & Info")]
        public Text NotificationText;
        public Text PhoneResponseText;
        public Text BackpackContentsText;
        public Text ElixirText;

        [Header("Panels")]
        public GameObject PhonePanel;
        public GameObject ElixirShopPanel;
        public GameObject BackpackPanel;

        [Header("Quick-Switch Slot Images")]
        public Image[] QuickSlotBackgrounds;

        [Header("References")]
        public Systems.SystemPhoneAI SystemPhone;
        public Systems.ElixirOfLifeManager ElixirManager;
        public Player.SizeManipulation SizeSystem;

        private float _stamina = 100f;

        private void Start()
        {
            if (Core.GameManager.Instance != null)
            {
                Core.GameManager.Instance.OnNotification += ShowNotification;
                Core.GameManager.Instance.OnHealthChanged += UpdateHealthBar;
            }

            if (SystemPhone != null)
                SystemPhone.OnSystemMessage += msg => { if (PhoneResponseText != null) PhoneResponseText.text = msg; };

            if (ElixirManager != null)
                ElixirManager.OnElixirStateChanged += (_, __) => RefreshElixirText();

            RefreshElixirText();
            HighlightQuickSlot(0);
        }

        private void Update()
        {
            var gm = Core.GameManager.Instance;
            var tm = Core.TimeAndMoonManager.Instance;

            // Update mini-map floor badge
            if (MiniMapFloorText != null)
            {
                int floor = gm != null ? gm.CurrentFloor : 7;
                string clock = tm != null ? tm.GetFormattedClock() : "22:00";
                string moonTag = (tm != null && tm.IsBloodMoonActive) ? " [قمر دموي]" : "";
                MiniMapFloorText.text = $"F{floor} | {clock}{moonTag}";
            }

            // Update player dot on mini-map
            if (MiniMapPlayerDot != null && gm != null && gm.PlayerTransform != null)
            {
                Vector3 p = gm.PlayerTransform.position;
                MiniMapPlayerDot.anchoredPosition = new Vector2(
                    Mathf.Clamp(p.x * 3.5f, -38f, 38f),
                    Mathf.Clamp(p.z * 3.5f, -38f, 38f)
                );
            }

            // Simple stamina visual regen
            _stamina = Mathf.Min(100f, _stamina + Time.deltaTime * 12f);
            if (StaminaBarFill != null)
                StaminaBarFill.fillAmount = _stamina / 100f;
        }

        private void UpdateHealthBar(float current, float max)
        {
            if (HealthBarFill != null && max > 0f)
                HealthBarFill.fillAmount = Mathf.Clamp01(current / max);
        }

        private void ShowNotification(string msg)
        {
            if (NotificationText != null)
                NotificationText.text = msg;
        }

        private void RefreshElixirText()
        {
            if (ElixirText == null || ElixirManager == null) return;
            ElixirText.text = $"إكسير: {ElixirManager.CurrentBottles}/{Systems.ElixirOfLifeManager.MaxBottles} | إعلانات: {ElixirManager.AdsWatchedProgress}/5";
        }

        public void HighlightQuickSlot(int activeIndex)
        {
            if (QuickSlotBackgrounds == null) return;
            for (int i = 0; i < QuickSlotBackgrounds.Length; i++)
            {
                if (QuickSlotBackgrounds[i] == null) continue;
                QuickSlotBackgrounds[i].color = (i == activeIndex)
                    ? new Color(0.75f, 0.22f, 0.28f, 0.55f)
                    : new Color(0.08f, 0.08f, 0.10f, 0.32f);
            }
        }

        public void TogglePhonePanel()
        {
            if (PhonePanel != null) PhonePanel.SetActive(!PhonePanel.activeSelf);
        }

        public void ToggleElixirShop()
        {
            if (ElixirShopPanel != null) ElixirShopPanel.SetActive(!ElixirShopPanel.activeSelf);
        }

        public void ToggleBackpackPanel()
        {
            if (BackpackPanel == null) return;
            bool next = !BackpackPanel.activeSelf;
            BackpackPanel.SetActive(next);
            if (next && BackpackContentsText != null)
            {
                int bottles = ElixirManager != null ? ElixirManager.CurrentBottles : 0;
                int lvl = SystemPhone != null ? SystemPhone.PlayerLevel : 1;
                int jinn = SystemPhone != null ? SystemPhone.JinnSoldiersCount : 0;
                BackpackContentsText.text =
                    $"الحقيبة:\n- سيف عادي (مستوى القوة {lvl})\n- مصباح يدوي\n- هاتف النظام\n- إكسير الحياة: {bottles}\n- جنود الجن: {jinn}";
            }
        }

        public void OnRequestHintClicked() => SystemPhone?.RequestEscapeHint();
        public void OnAskAboutMoonClicked() => SystemPhone?.AskAnything("القمر الأحمر والجن");
        public void OnAskAboutDoorsClicked() => SystemPhone?.AskAnything("باب ثقب أسود وبحر");
        public void OnTrainClicked() => SystemPhone?.TrainStrength();
        public void OnWatchAdClicked() => ElixirManager?.WatchRewardedAd();
        public void OnBuyOneElixirClicked() => ElixirManager?.PurchaseBottles(1);
        public void OnBuyTwoElixirsClicked() => ElixirManager?.PurchaseBottles(2);
    }
}
