using System;
using UnityEngine;

namespace SevenFloorsHorror.Player
{
    /// <summary>
    /// Deepened Size Manipulation superpower:
    /// - Minimum: Ant size (0.12m) for escaping the 7th floor cell, stealth, and low vibration.
    /// - Maximum: 5.0m strictly limited by ceiling height raycast above the player.
    /// - Smoothly adjusts camera FOV and emits a ground-tremor alert to the Blind Sorcerer when growing huge.
    /// </summary>
    public class SizeManipulation : MonoBehaviour
    {
        [Header("Height Limits (Meters)")]
        public float AntHeight = 0.12f;
        public float NormalHeight = 1.75f;
        public float MaxAllowedHeight = 5.0f;

        [Header("Scaling & Feel")]
        public float CurrentHeightMeters { get; private set; } = 1.75f;
        public float ScaleLerpSpeed = 6f;
        public LayerMask CeilingMask = ~0;
        public Camera PlayerCamera;

        public bool IsAntSize => CurrentHeightMeters <= 0.30f;
        public bool IsGiantSize => CurrentHeightMeters >= 3.50f;

        public event Action<float> OnHeightChanged;

        private float _targetHeight = 1.75f;
        private CharacterController _controller;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            if (PlayerCamera == null)
                PlayerCamera = GetComponentInChildren<Camera>();

            CurrentHeightMeters = NormalHeight;
            _targetHeight = NormalHeight;
            ApplyScale(CurrentHeightMeters);
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Q)) ShrinkToAnt();
            if (Input.GetKeyDown(KeyCode.E)) GrowStep(0.75f);
            if (Input.GetKeyDown(KeyCode.R)) ResetToNormal();

            float maxCeiling = GetCeilingAllowedHeight();
            float clampedTarget = Mathf.Clamp(_targetHeight, AntHeight, Mathf.Min(MaxAllowedHeight, maxCeiling));

            if (Mathf.Abs(CurrentHeightMeters - clampedTarget) > 0.005f)
            {
                CurrentHeightMeters = Mathf.Lerp(CurrentHeightMeters, clampedTarget, Time.deltaTime * ScaleLerpSpeed);
                ApplyScale(CurrentHeightMeters);
                UpdateCameraFeel();
                OnHeightChanged?.Invoke(CurrentHeightMeters);
            }
        }

        public void ShrinkToAnt()
        {
            _targetHeight = AntHeight;
            Core.GameManager.Instance?.Notify("تم تقليص حجمك إلى حجم نملة (تسلل واهتزاز شبه معدوم)!");
        }

        public void ResetToNormal()
        {
            float maxCeiling = GetCeilingAllowedHeight();
            _targetHeight = Mathf.Min(NormalHeight, maxCeiling);
        }

        public void GrowToMax()
        {
            float maxCeiling = GetCeilingAllowedHeight();
            _targetHeight = Mathf.Min(MaxAllowedHeight, maxCeiling);

            if (maxCeiling < MaxAllowedHeight - 0.1f)
            {
                Core.GameManager.Instance?.Notify($"السقف يحدّ نموّك عند {maxCeiling:0.0} متر!");
            }
            else
            {
                Core.GameManager.Instance?.Notify("تضخمت إلى الحد الأقصى: 5 أمتار! احذر، اهتزازك ينبّه الساحر الأعمى!");
            }

            // Growing big sends a vibration ripple the Blind Sorcerer can sense
            var sorcerer = FindObjectOfType<Enemies.BlindSorcererAI>();
            if (sorcerer != null && _targetHeight >= 3.0f)
            {
                sorcerer.AlertBySound(transform.position, 0.72f);
            }
        }

        public void GrowStep(float delta)
        {
            float maxCeiling = GetCeilingAllowedHeight();
            _targetHeight = Mathf.Clamp(_targetHeight + delta, AntHeight, Mathf.Min(MaxAllowedHeight, maxCeiling));
        }

        /// <summary>
        /// Casts upward to verify there is ceiling clearance before growing up to 5m.
        /// </summary>
        public float GetCeilingAllowedHeight()
        {
            Vector3 origin = transform.position + Vector3.up * 0.05f;
            if (Physics.Raycast(origin, Vector3.up, out RaycastHit hit, MaxAllowedHeight + 0.5f, CeilingMask, QueryTriggerInteraction.Ignore))
            {
                return Mathf.Clamp(hit.distance - 0.15f, AntHeight, MaxAllowedHeight);
            }
            return MaxAllowedHeight;
        }

        public float GetSpeedMultiplier()
        {
            if (IsAntSize) return 0.58f;
            if (IsGiantSize) return 1.25f;
            return 1.0f;
        }

        public float GetNoiseMultiplier()
        {
            if (IsAntSize) return 0.10f;
            if (IsGiantSize) return 2.80f;
            return 1.0f;
        }

        private void ApplyScale(float heightMeters)
        {
            float ratio = heightMeters / NormalHeight;
            transform.localScale = new Vector3(
                Mathf.Clamp(ratio, 0.1f, 2.2f),
                ratio,
                Mathf.Clamp(ratio, 0.1f, 2.2f)
            );

            if (_controller != null)
            {
                _controller.height = 1.8f;
                _controller.center = new Vector3(0f, 0.9f, 0f);
            }
        }

        private void UpdateCameraFeel()
        {
            if (PlayerCamera == null) return;
            float targetFov = IsAntSize ? 72f : (IsGiantSize ? 58f : 64f);
            PlayerCamera.fieldOfView = Mathf.Lerp(PlayerCamera.fieldOfView, targetFov, Time.deltaTime * 4f);
        }
    }
}
