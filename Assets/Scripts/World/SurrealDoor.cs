using UnityEngine;

namespace SevenFloorsHorror.World
{
    public enum SurrealDoorType
    {
        BlackHole,      // Gravitational pull + instant void death at center
        DeepOcean11km,  // Crushing 11km underwater pressure + blue-black abyss fog
        FourthDimension // Unstable 4D spatial distortion & non-Euclidean warp
    }

    /// <summary>
    /// Deepened surreal cursed door prototypes:
    /// - BlackHole: Emits a gravitational pull aura when the player gets close, then instant kill on entry.
    /// - DeepOcean11km: Severe pressure damage, dark abyss fog shift, and slow teleportation.
    /// - FourthDimension: Rotates/pulses its portal, shifts player camera FOV/reality, and warps between floors.
    /// </summary>
    public class SurrealDoor : MonoBehaviour
    {
        public SurrealDoorType DoorType = SurrealDoorType.FourthDimension;
        public Transform DestinationPoint;
        public Renderer DoorPortalRenderer;

        [Header("Surreal Aura")]
        public float AuraRadius = 5.5f;
        public float BlackHolePullStrength = 3.2f;
        public float PulseSpeed = 2.2f;

        private Transform _player;
        private Vector3 _baseScale;
        private Color _baseColor;

        private void Start()
        {
            _baseScale = transform.localScale;
            if (Core.GameManager.Instance != null)
                _player = Core.GameManager.Instance.PlayerTransform;

            ApplyDoorTheme();
        }

        private void ApplyDoorTheme()
        {
            switch (DoorType)
            {
                case SurrealDoorType.BlackHole:
                    _baseColor = new Color(0.03f, 0.0f, 0.06f);
                    break;
                case SurrealDoorType.DeepOcean11km:
                    _baseColor = new Color(0.02f, 0.14f, 0.35f);
                    break;
                case SurrealDoorType.FourthDimension:
                    _baseColor = new Color(0.45f, 0.08f, 0.58f);
                    break;
            }

            if (DoorPortalRenderer != null)
                DoorPortalRenderer.material.color = _baseColor;
        }

        private void Update()
        {
            UpdatePortalAnimation();
            UpdatePlayerAura();
        }

        private void UpdatePortalAnimation()
        {
            float pulse = Mathf.Sin(Time.time * PulseSpeed);

            if (DoorType == SurrealDoorType.FourthDimension)
            {
                // Subtle uncanny 4D breathing distortion
                transform.localScale = new Vector3(
                    _baseScale.x * (1f + pulse * 0.06f),
                    _baseScale.y * (1f - pulse * 0.05f),
                    _baseScale.z
                );
            }
            else if (DoorType == SurrealDoorType.BlackHole)
            {
                transform.localScale = _baseScale * (1f + pulse * 0.03f);
            }

            if (DoorPortalRenderer != null)
            {
                float glow = 0.85f + (pulse * 0.15f);
                DoorPortalRenderer.material.color = _baseColor * glow;
            }
        }

        private void UpdatePlayerAura()
        {
            if (_player == null)
            {
                if (Core.GameManager.Instance != null)
                    _player = Core.GameManager.Instance.PlayerTransform;
                return;
            }

            float dist = Vector3.Distance(transform.position, _player.position);
            if (dist > AuraRadius) return;

            if (DoorType == SurrealDoorType.BlackHole)
            {
                // Pull the player slightly toward the black hole door
                Vector3 pullDir = (transform.position - _player.position).normalized;
                pullDir.y = 0f;
                var cc = _player.GetComponent<CharacterController>();
                if (cc != null && cc.enabled)
                {
                    float factor = 1f - Mathf.Clamp01(dist / AuraRadius);
                    cc.Move(pullDir * (BlackHolePullStrength * factor) * Time.deltaTime);
                }
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            EnterDoor(other.transform);
        }

        public void EnterDoor(Transform player)
        {
            switch (DoorType)
            {
                case SurrealDoorType.BlackHole:
                    RenderSettings.fogColor = new Color(0.01f, 0.0f, 0.02f);
                    Core.GameManager.Instance?.InstantKill("فتحت باب الثقب الأسود وابتلعك الفراغ!");
                    break;

                case SurrealDoorType.DeepOcean11km:
                    RenderSettings.fogColor = new Color(0.01f, 0.07f, 0.16f);
                    RenderSettings.fogDensity = 0.06f;
                    Core.GameManager.Instance?.DamagePlayer(40f, "دخلت باب قاع البحر على عمق 11 كم! الضغط يسحقك!");
                    WarpPlayer(player);
                    break;

                case SurrealDoorType.FourthDimension:
                    RenderSettings.fogColor = new Color(0.14f, 0.03f, 0.18f);
                    RenderSettings.fogDensity = 0.045f;
                    Core.GameManager.Instance?.Notify("دخلت عالماً رباعي الأبعاد... الجدران والزمن يتشوهان حولك!");
                    WarpPlayer(player);
                    break;
            }
        }

        private void WarpPlayer(Transform player)
        {
            if (DestinationPoint == null || player == null) return;
            var cc = player.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            player.position = DestinationPoint.position;
            if (cc != null) cc.enabled = true;
        }
    }
}
