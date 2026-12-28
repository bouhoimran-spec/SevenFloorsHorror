using UnityEngine;

namespace SevenFloorsHorror.World
{
    /// <summary>
    /// Deepened Surreal Watching Painting:
    /// - Eyes track the player smoothly when in range.
    /// - Slightly tilts its frame toward the player like a living head.
    /// - Periodically blinks/twitches eerily.
    /// - If the player stares at it for too long, it whispers/alerts the Blind Sorcerer.
    /// </summary>
    public class WatchingPainting : MonoBehaviour
    {
        public Transform PlayerTransform;
        public Transform LeftEye;
        public Transform RightEye;

        [Header("Tracking")]
        public float MaxEyeOffset = 0.09f;
        public float StareRange = 18f;
        public float FrameTiltDegrees = 7f;
        public float EyeSmoothSpeed = 8f;

        [Header("Creepy Stare Penalty")]
        public float AlertAfterStareSeconds = 4.0f;
        public float BlinkIntervalMin = 3.5f;
        public float BlinkIntervalMax = 8.0f;

        private Vector3 _leftEyeBase;
        private Vector3 _rightEyeBase;
        private Quaternion _baseRotation;
        private float _stareTimer;
        private float _nextBlinkTime;
        private float _blinkCloseTimer;
        private bool _hasAlerted;

        private void Start()
        {
            if (PlayerTransform == null && Core.GameManager.Instance != null)
                PlayerTransform = Core.GameManager.Instance.PlayerTransform;

            if (LeftEye != null) _leftEyeBase = LeftEye.localPosition;
            if (RightEye != null) _rightEyeBase = RightEye.localPosition;
            _baseRotation = transform.localRotation;
            _nextBlinkTime = Time.time + Random.Range(BlinkIntervalMin, BlinkIntervalMax);
        }

        private void Update()
        {
            if (PlayerTransform == null) return;
            float dist = Vector3.Distance(transform.position, PlayerTransform.position);
            if (dist > StareRange)
            {
                _stareTimer = 0f;
                _hasAlerted = false;
                transform.localRotation = Quaternion.Slerp(transform.localRotation, _baseRotation, Time.deltaTime * 2f);
                return;
            }

            UpdateBlink();
            UpdateEye(LeftEye, _leftEyeBase);
            UpdateEye(RightEye, _rightEyeBase);
            UpdateSubtleFrameTilt();
            CheckMutualStare(dist);
        }

        private void UpdateBlink()
        {
            if (_blinkCloseTimer > 0f)
            {
                _blinkCloseTimer -= Time.deltaTime;
                SetEyeScaleY(0.15f);
                return;
            }

            SetEyeScaleY(1f);
            if (Time.time >= _nextBlinkTime)
            {
                _blinkCloseTimer = 0.14f;
                _nextBlinkTime = Time.time + Random.Range(BlinkIntervalMin, BlinkIntervalMax);
            }
        }

        private void SetEyeScaleY(float factor)
        {
            if (LeftEye != null) LeftEye.localScale = new Vector3(0.16f, 0.16f * factor, 0.16f);
            if (RightEye != null) RightEye.localScale = new Vector3(0.16f, 0.16f * factor, 0.16f);
        }

        private void UpdateEye(Transform eye, Vector3 baseLocalPos)
        {
            if (eye == null) return;
            Vector3 localPlayer = transform.InverseTransformPoint(PlayerTransform.position);
            Vector2 dir = new Vector2(localPlayer.x, localPlayer.y).normalized;
            Vector3 target = baseLocalPos + new Vector3(dir.x * MaxEyeOffset, dir.y * MaxEyeOffset, 0f);
            eye.localPosition = Vector3.Lerp(eye.localPosition, target, Time.deltaTime * EyeSmoothSpeed);
        }

        private void UpdateSubtleFrameTilt()
        {
            Vector3 toPlayer = (PlayerTransform.position - transform.position).normalized;
            float dotRight = Vector3.Dot(transform.right, toPlayer);
            Quaternion targetRot = _baseRotation * Quaternion.Euler(0f, -dotRight * FrameTiltDegrees, 0f);
            transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRot, Time.deltaTime * 2.5f);
        }

        private void CheckMutualStare(float dist)
        {
            if (dist > 8f)
            {
                _stareTimer = Mathf.Max(0f, _stareTimer - Time.deltaTime);
                return;
            }

            Vector3 dirToPainting = (transform.position - PlayerTransform.position).normalized;
            float playerLooking = Vector3.Dot(PlayerTransform.forward, dirToPainting);

            if (playerLooking > 0.75f)
            {
                _stareTimer += Time.deltaTime;
                if (_stareTimer >= AlertAfterStareSeconds && !_hasAlerted)
                {
                    _hasAlerted = true;
                    var sorcerer = FindObjectOfType<Enemies.BlindSorcererAI>();
                    if (sorcerer != null)
                        sorcerer.AlertBySound(PlayerTransform.position, 0.8f);

                    Core.GameManager.Instance?.Notify("حدّقت في اللوحة طويلاً... لقد همست بمكانك للساحر الأعمى!");
                }
            }
            else
            {
                _stareTimer = Mathf.Max(0f, _stareTimer - Time.deltaTime * 0.5f);
                if (_stareTimer <= 0.1f) _hasAlerted = false;
            }
        }
    }
}
