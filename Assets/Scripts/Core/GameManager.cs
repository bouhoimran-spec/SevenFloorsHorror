using System;
using UnityEngine;

namespace SevenFloorsHorror.Core
{
    public enum GameState
    {
        Playing,
        Dead,
        Escaped,
        Paused
    }

    /// <summary>
    /// Central coordinator for game state, escape attempts, player stats, and death/revival flow.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Core State")]
        public GameState CurrentState { get; private set; } = GameState.Playing;
        public int CurrentFloor { get; private set; } = 7; // Starts imprisoned on the 7th floor
        public int EscapeChancesRemaining { get; private set; } = 2; // System grants 2 escape/survival chances

        [Header("Player Health")]
        public float MaxHealth = 100f;
        public float CurrentHealth { get; private set; } = 100f;

        [Header("References")]
        public Transform PlayerTransform;
        public Transform SafeRespawnPoint;
        public Systems.ElixirOfLifeManager ElixirManager;
        public Systems.SystemPhoneAI SystemPhone;

        public event Action<GameState> OnGameStateChanged;
        public event Action<float, float> OnHealthChanged;
        public event Action<int> OnFloorChanged;
        public event Action<string> OnNotification;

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
            CurrentHealth = MaxHealth;
            OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
            Notify("أنت مسجون في الطابق السابع. قلّص حجمك للهروب من الزنزانة!");
        }

        public void SetFloor(int floor)
        {
            floor = Mathf.Clamp(floor, 1, 7);
            if (floor == CurrentFloor) return;
            CurrentFloor = floor;
            OnFloorChanged?.Invoke(CurrentFloor);
            Notify($"الطابق {CurrentFloor}");
        }

        public void DamagePlayer(float amount, string reason = "")
        {
            if (CurrentState != GameState.Playing) return;

            CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
            OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);

            if (!string.IsNullOrEmpty(reason))
            {
                Notify(reason);
            }

            if (CurrentHealth <= 0f)
            {
                HandlePlayerDeath(reason);
            }
        }

        public void InstantKill(string reason)
        {
            if (CurrentState != GameState.Playing) return;
            CurrentHealth = 0f;
            OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
            HandlePlayerDeath(reason);
        }

        public void HealPlayer(float amount)
        {
            CurrentHealth = Mathf.Min(MaxHealth, CurrentHealth + amount);
            OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
        }

        private void HandlePlayerDeath(string reason)
        {
            // Check Elixir of Life first
            if (ElixirManager != null && ElixirManager.TryConsumeElixir())
            {
                RevivePlayer("أنقذتك قنينة إكسير الحياة من الموت!");
                return;
            }

            // Otherwise consume one of the System's 2 survival/escape chances
            if (EscapeChancesRemaining > 0)
            {
                EscapeChancesRemaining--;
                RevivePlayer($"أنقذك النظام! المحاولات المتبقية: {EscapeChancesRemaining}");
                return;
            }

            CurrentState = GameState.Dead;
            OnGameStateChanged?.Invoke(CurrentState);
            Notify($"سقطت في الكابوس: {reason}");
        }

        public void RevivePlayer(string message)
        {
            CurrentHealth = MaxHealth;
            CurrentState = GameState.Playing;
            if (PlayerTransform != null && SafeRespawnPoint != null)
            {
                var cc = PlayerTransform.GetComponent<CharacterController>();
                if (cc != null) cc.enabled = false;
                PlayerTransform.position = SafeRespawnPoint.position;
                if (cc != null) cc.enabled = true;
            }
            OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
            OnGameStateChanged?.Invoke(CurrentState);
            Notify(message);
        }

        public void TriggerEscape()
        {
            CurrentState = GameState.Escaped;
            OnGameStateChanged?.Invoke(CurrentState);
            Notify("نجحت في الهروب من البيت ذي السبعة طوابق!");
        }

        public void Notify(string message)
        {
            Debug.Log($"[SevenFloors] {message}");
            OnNotification?.Invoke(message);
        }
    }
}
