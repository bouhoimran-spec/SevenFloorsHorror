using System;
using UnityEngine;

namespace SevenFloorsHorror.Systems
{
    /// <summary>
    /// Elixir of Life monetization & revival system:
    /// - 1 free bottle regenerates once every day.
    /// - Max 2 bottles carried.
    /// - Buy extra bottles for $1 each ($2 for 2).
    /// - Or watch 5 rewarded ads to earn the 2nd bottle for free.
    /// </summary>
    public class ElixirOfLifeManager : MonoBehaviour
    {
        public const int MaxBottles = 2;
        public const int AdsRequiredForSecondBottle = 5;
        public const float PricePerBottleUSD = 1.0f;

        public int CurrentBottles { get; private set; } = 1;
        public int AdsWatchedProgress { get; private set; }

        public event Action<int, int> OnElixirStateChanged;

        private const string PrefLastDailyRefill = "Elixir_LastDailyRefill";
        private const string PrefBottles = "Elixir_Bottles";
        private const string PrefAdsProgress = "Elixir_AdsProgress";

        private void Awake()
        {
            LoadState();
            CheckDailyFreeRefill();
        }

        private void LoadState()
        {
            CurrentBottles = Mathf.Clamp(PlayerPrefs.GetInt(PrefBottles, 1), 0, MaxBottles);
            AdsWatchedProgress = Mathf.Clamp(PlayerPrefs.GetInt(PrefAdsProgress, 0), 0, AdsRequiredForSecondBottle);
        }

        private void SaveState()
        {
            PlayerPrefs.SetInt(PrefBottles, CurrentBottles);
            PlayerPrefs.SetInt(PrefAdsProgress, AdsWatchedProgress);
            PlayerPrefs.Save();
            OnElixirStateChanged?.Invoke(CurrentBottles, AdsWatchedProgress);
        }

        public void CheckDailyFreeRefill()
        {
            string today = DateTime.UtcNow.ToString("yyyy-MM-dd");
            string lastRefill = PlayerPrefs.GetString(PrefLastDailyRefill, "");

            if (lastRefill != today)
            {
                if (CurrentBottles < 1)
                    CurrentBottles = 1;

                PlayerPrefs.SetString(PrefLastDailyRefill, today);
                SaveState();
            }
        }

        public bool TryConsumeElixir()
        {
            if (CurrentBottles <= 0) return false;
            CurrentBottles--;
            SaveState();
            return true;
        }

        /// <summary>
        /// Simulates watching one rewarded ad toward the 2nd Elixir bottle (5 ads total).
        /// Hook your AdMob/Unity Ads callback here in production.
        /// </summary>
        public void WatchRewardedAd()
        {
            if (CurrentBottles >= MaxBottles)
            {
                Core.GameManager.Instance?.Notify("لديك بالفعل قنينة إكسير الحياة الثانية (الحد الأقصى 2).");
                return;
            }

            AdsWatchedProgress++;
            if (AdsWatchedProgress >= AdsRequiredForSecondBottle)
            {
                AdsWatchedProgress = 0;
                CurrentBottles = Mathf.Min(MaxBottles, CurrentBottles + 1);
                Core.GameManager.Instance?.Notify("أكملت 5 إعلانات! حصلت على قنينة إكسير حياة إضافية!");
            }
            else
            {
                Core.GameManager.Instance?.Notify($"تقدّم الإعلانات للحصول على الإكسير: {AdsWatchedProgress}/{AdsRequiredForSecondBottle}");
            }
            SaveState();
        }

        /// <summary>
        /// Hook for Unity IAP ($1 per bottle, $2 for 2 bottles).
        /// </summary>
        public void PurchaseBottles(int quantity)
        {
            quantity = Mathf.Clamp(quantity, 1, MaxBottles);
            int before = CurrentBottles;
            CurrentBottles = Mathf.Min(MaxBottles, CurrentBottles + quantity);
            int gained = CurrentBottles - before;
            float totalPrice = quantity * PricePerBottleUSD;

            Core.GameManager.Instance?.Notify($"تم شراء {gained} قنينة إكسير حياة (السعر: ${totalPrice:0}).");
            SaveState();
        }
    }
}
