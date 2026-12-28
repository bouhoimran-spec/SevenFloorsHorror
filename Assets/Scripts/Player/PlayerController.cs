using UnityEngine;

namespace SevenFloorsHorror.Player
{
    /// <summary>
    /// Mobile-friendly + keyboard player controller using CharacterController.
    /// Emits vibration/noise strength to the Blind Sorcerer based on speed and current size.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        public float BaseMoveSpeed = 4.2f;
        public float SprintMultiplier = 1.6f;
        public float Gravity = -18f;
        public float LookSensitivity = 2.0f;

        [Header("References")]
        public Transform CameraPivot;
        public SizeManipulation SizeSystem;

        [Header("Noise / Vibration Output")]
        public float CurrentNoiseLevel { get; private set; }

        private CharacterController _controller;
        private Vector3 _velocity;
        private Vector2 _mobileMoveInput;
        private Vector2 _mobileLookInput;
        private bool _mobileSprint;
        private float _pitch;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            if (SizeSystem == null)
                SizeSystem = GetComponent<SizeManipulation>();
        }

        private void Update()
        {
            if (Core.GameManager.Instance != null && Core.GameManager.Instance.CurrentState != Core.GameState.Playing)
            {
                CurrentNoiseLevel = 0f;
                return;
            }

            HandleMovement();
            HandleLook();
        }

        public void SetMobileMove(Vector2 input) => _mobileMoveInput = Vector2.ClampMagnitude(input, 1f);
        public void SetMobileLook(Vector2 delta) => _mobileLookInput = delta;
        public void SetMobileSprint(bool sprinting) => _mobileSprint = sprinting;

        private void HandleMovement()
        {
            float h = Input.GetAxisRaw("Horizontal");
            float v = Input.GetAxisRaw("Vertical");
            Vector2 moveInput = _mobileMoveInput.sqrMagnitude > 0.001f
                ? _mobileMoveInput
                : new Vector2(h, v).normalized;

            bool sprinting = _mobileSprint || Input.GetKey(KeyCode.LeftShift);
            float sizeFactor = SizeSystem != null ? SizeSystem.GetSpeedMultiplier() : 1f;
            float speed = BaseMoveSpeed * sizeFactor * (sprinting ? SprintMultiplier : 1f);

            Vector3 moveDir = transform.right * moveInput.x + transform.forward * moveInput.y;
            _controller.Move(moveDir * speed * Time.deltaTime);

            if (_controller.isGrounded && _velocity.y < 0f)
                _velocity.y = -2f;

            _velocity.y += Gravity * Time.deltaTime;
            _controller.Move(_velocity * Time.deltaTime);

            // Calculate vibration/noise for Blind Sorcerer sensing
            float noiseMult = SizeSystem != null ? SizeSystem.GetNoiseMultiplier() : 1f;
            float moveMag = moveInput.magnitude;
            CurrentNoiseLevel = moveMag > 0.05f
                ? moveMag * (sprinting ? 1.8f : 1.0f) * noiseMult
                : 0f;
        }

        private void HandleLook()
        {
            float mouseX = Input.GetAxis("Mouse X") * LookSensitivity + _mobileLookInput.x * LookSensitivity * 0.15f;
            float mouseY = Input.GetAxis("Mouse Y") * LookSensitivity + _mobileLookInput.y * LookSensitivity * 0.15f;
            _mobileLookInput = Vector2.zero;

            transform.Rotate(Vector3.up * mouseX);

            if (CameraPivot != null)
            {
                _pitch = Mathf.Clamp(_pitch - mouseY, -75f, 75f);
                CameraPivot.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
            }
        }
    }
}
