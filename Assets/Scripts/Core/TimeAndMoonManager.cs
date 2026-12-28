using System;
using UnityEngine;

namespace SevenFloorsHorror.Core
{
    /// <summary>
    /// Endless day/night cycle. Every 7th night (end of each week: 7, 14, 21...) is the Blood-Red Moon.
    /// Every night at 03:00 AM, the blind sorcerer performs a forbidden blood ritual.
    /// </summary>
    public class TimeAndMoonManager : MonoBehaviour
    {
        public static TimeAndMoonManager Instance { get; private set; }

        [Header("Time Settings")]
        [Tooltip("Seconds of real time per in-game hour.")]
        public float RealSecondsPerGameHour = 10f;
        [Range(0f, 24f)]
        public float CurrentHour = 22f; // Start at 10 PM
        public int CurrentDay { get; private set; } = 1;

        [Header("Blood Moon & Ritual")]
        public bool IsBloodMoonActive { get; private set; }
        public bool RitualTriggeredTonight { get; private set; }
        public Light DirectionalMoonLight;
        public Color NormalNightColor = new Color(0.18f, 0.22f, 0.35f);
        public Color BloodMoonColor = new Color(0.85f, 0.08f, 0.08f);

        public event Action<int, float> OnTimeUpdated;
        public event Action<bool> OnBloodMoonChanged;
        public event Action<int> OnThreeAMRitual;
        public event Action<int> OnNewDay;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            UpdateMoonState();
        }

        private void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameState.Playing)
                return;

            float deltaHours = Time.deltaTime / Mathf.Max(0.1f, RealSecondsPerGameHour);
            float previousHour = CurrentHour;
            CurrentHour += deltaHours;

            // Trigger 3:00 AM Blood Ritual once per night
            if (!RitualTriggeredTonight && previousHour < 3f && CurrentHour >= 3f)
            {
                RitualTriggeredTonight = true;
                OnThreeAMRitual?.Invoke(CurrentDay);
                GameManager.Instance?.Notify($"الساعة 3:00 ليلاً! الساحر الأعمى يقيم طقوساً دموية في وسط البيت (اليوم {CurrentDay})!");
            }

            if (CurrentHour >= 24f)
            {
                CurrentHour -= 24f;
                CurrentDay++;
                RitualTriggeredTonight = false;
                OnNewDay?.Invoke(CurrentDay);
                UpdateMoonState();
            }

            OnTimeUpdated?.Invoke(CurrentDay, CurrentHour);
        }

        private void UpdateMoonState()
        {
            bool bloodMoonNow = (CurrentDay % 7 == 0);
            if (bloodMoonNow != IsBloodMoonActive)
            {
                IsBloodMoonActive = bloodMoonNow;
                OnBloodMoonChanged?.Invoke(IsBloodMoonActive);

                if (IsBloodMoonActive)
                {
                    GameManager.Instance?.Notify("إنها الليلة السابعة! ظهر القمر الأحمر الدموي — اكسر النوافذ لإضعاف الجن!");
                }
            }

            if (DirectionalMoonLight != null)
            {
                DirectionalMoonLight.color = IsBloodMoonActive ? BloodMoonColor : NormalNightColor;
                DirectionalMoonLight.intensity = IsBloodMoonActive ? 1.15f : 0.45f;
            }
        }

        public string GetFormattedClock()
        {
            int hour = Mathf.FloorToInt(CurrentHour);
            int minute = Mathf.FloorToInt((CurrentHour - hour) * 60f);
            return $"{hour:00}:{minute:00}";
        }

        public int DaysUntilBloodMoon()
        {
            int mod = CurrentDay % 7;
            return mod == 0 ? 0 : 7 - mod;
        }
    }
}
