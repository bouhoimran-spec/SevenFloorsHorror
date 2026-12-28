using UnityEngine;

namespace SevenFloorsHorror.Enemies
{
    public enum SorcererState
    {
        Patrol,
        Investigate,
        Chase,
        RitualChanneling
    }

    /// <summary>
    /// Deepened Blind Sorcerer AI (Owner of the House):
    /// - Completely blind (zero sight).
    /// - State machine: Patrol -> Investigate -> Chase -> RitualChanneling.
    /// - Vibration memory with confidence decay so sneaking/shrinking actually lets you lose him.
    /// - Multi-phase 03:00 AM Blood Ritual at the center altar that scales power and summons Jinn.
    /// </summary>
    public class BlindSorcererAI : MonoBehaviour
    {
        [Header("State")]
        public SorcererState CurrentState { get; private set; } = SorcererState.Patrol;
        public int PowerLevel { get; private set; } = 1;
        public float SenseConfidence { get; private set; } // 0..1 certainty about player location

        [Header("Sensing Parameters")]
        public float BaseSenseRadius = 14f;
        public float SenseThreshold = 0.22f;
        public float ConfidenceDecayPerSecond = 0.16f;
        public float ChaseThreshold = 0.65f;

        [Header("Movement & Combat")]
        public float PatrolSpeed = 1.6f;
        public float InvestigateSpeed = 2.6f;
        public float ChaseSpeed = 3.8f;
        public float AttackRange = 2.1f;
        public float BaseDamage = 35f;
        public float PatrolRadius = 8f;

        [Header("3:00 AM Ritual")]
        public float RitualDurationSeconds = 12f;
        public Transform RitualCenterPoint;
        public Light RitualAuraLight;
        public GameObject JinnPrefab;

        [Header("References")]
        public Transform PlayerTransform;

        private Player.PlayerController _playerController;
        private Vector3 _lastSensedPosition;
        private Vector3 _patrolTarget;
        private float _attackCooldown;
        private float _stunTimer;
        private float _ritualTimer;
        private float _ritualTickTimer;
        private int _pendingRitualDay;

        private void Start()
        {
            if (PlayerTransform != null)
                _playerController = PlayerTransform.GetComponent<Player.PlayerController>();

            PickNewPatrolPoint();

            if (Core.TimeAndMoonManager.Instance != null)
            {
                Core.TimeAndMoonManager.Instance.OnThreeAMRitual += BeginBloodRitual;
            }
        }

        private void OnDestroy()
        {
            if (Core.TimeAndMoonManager.Instance != null)
            {
                Core.TimeAndMoonManager.Instance.OnThreeAMRitual -= BeginBloodRitual;
            }
        }

        private void Update()
        {
            if (Core.GameManager.Instance != null && Core.GameManager.Instance.CurrentState != Core.GameState.Playing)
                return;

            if (_stunTimer > 0f)
            {
                _stunTimer -= Time.deltaTime;
                return;
            }

            _attackCooldown -= Time.deltaTime;

            if (CurrentState == SorcererState.RitualChanneling)
            {
                UpdateBloodRitual();
                return;
            }

            SensePlayerVibrations();
            UpdateStateMachine();
        }

        private void SensePlayerVibrations()
        {
            if (PlayerTransform == null || _playerController == null) return;

            float dist = Vector3.Distance(transform.position, PlayerTransform.position);
            float effectiveRadius = BaseSenseRadius + PowerLevel * 1.4f;
            float noise = _playerController.CurrentNoiseLevel;

            if (dist <= effectiveRadius && noise >= SenseThreshold)
            {
                float proximityFactor = 1f - Mathf.Clamp01(dist / effectiveRadius);
                float gain = (0.35f + noise * 0.45f) * (0.4f + proximityFactor) * Time.deltaTime * 2.5f;
                SenseConfidence = Mathf.Clamp01(SenseConfidence + gain);
                _lastSensedPosition = PlayerTransform.position;

                if (SenseConfidence >= ChaseThreshold)
                    CurrentState = SorcererState.Chase;
                else if (CurrentState == SorcererState.Patrol)
                    CurrentState = SorcererState.Investigate;
            }
            else
            {
                SenseConfidence = Mathf.Max(0f, SenseConfidence - ConfidenceDecayPerSecond * Time.deltaTime);
                if (SenseConfidence <= 0.05f && CurrentState != SorcererState.Patrol)
                {
                    CurrentState = SorcererState.Patrol;
                    PickNewPatrolPoint();
                }
            }
        }

        /// <summary>
        /// Alerts the sorcerer immediately to loud events (breaking windows, Jinn distraction, etc.).
        /// </summary>
        public void AlertBySound(Vector3 soundPosition, float urgency = 0.85f)
        {
            if (CurrentState == SorcererState.RitualChanneling) return;
            _lastSensedPosition = soundPosition;
            SenseConfidence = Mathf.Max(SenseConfidence, Mathf.Clamp01(urgency));
            CurrentState = SenseConfidence >= ChaseThreshold ? SorcererState.Chase : SorcererState.Investigate;
        }

        /// <summary>
        /// Called when a player's Jinn soldier intercepts or stuns the Blind Sorcerer.
        /// </summary>
        public void StunByJinnSoldier(float seconds)
        {
            _stunTimer = Mathf.Max(_stunTimer, seconds);
            Core.GameManager.Instance?.Notify("أحد جنودك من الجن عطّل الساحر الأعمى مؤقتاً!");
        }

        private void UpdateStateMachine()
        {
            switch (CurrentState)
            {
                case SorcererState.Patrol:
                    MoveToward(_patrolTarget, PatrolSpeed);
                    if (HorizontalDistance(transform.position, _patrolTarget) < 0.8f)
                        PickNewPatrolPoint();
                    break;

                case SorcererState.Investigate:
                    MoveToward(_lastSensedPosition, InvestigateSpeed + PowerLevel * 0.08f);
                    if (HorizontalDistance(transform.position, _lastSensedPosition) < 0.7f)
                    {
                        SenseConfidence *= 0.4f;
                        if (SenseConfidence < 0.1f)
                        {
                            CurrentState = SorcererState.Patrol;
                            PickNewPatrolPoint();
                        }
                    }
                    break;

                case SorcererState.Chase:
                    MoveToward(_lastSensedPosition, ChaseSpeed + PowerLevel * 0.14f);
                    break;
            }

            if (PlayerTransform != null &&
                HorizontalDistance(transform.position, PlayerTransform.position) <= AttackRange &&
                _attackCooldown <= 0f)
            {
                _attackCooldown = Mathf.Max(0.9f, 1.6f - PowerLevel * 0.05f);
                Core.GameManager.Instance?.DamagePlayer(BaseDamage + PowerLevel * 5f, "الساحر الأعمى استشعر وجودك وضربك!");
            }
        }

        private void BeginBloodRitual(int day)
        {
            _pendingRitualDay = day;
            _ritualTimer = RitualDurationSeconds;
            _ritualTickTimer = 3f;
            CurrentState = SorcererState.RitualChanneling;

            if (RitualCenterPoint != null)
                transform.position = RitualCenterPoint.position;

            if (RitualAuraLight != null)
            {
                RitualAuraLight.enabled = true;
                RitualAuraLight.color = new Color(0.9f, 0.05f, 0.05f);
                RitualAuraLight.intensity = 4f;
            }
        }

        private void UpdateBloodRitual()
        {
            _ritualTimer -= Time.deltaTime;
            _ritualTickTimer -= Time.deltaTime;

            if (RitualAuraLight != null)
            {
                RitualAuraLight.intensity = 3.0f + Mathf.Sin(Time.time * 8f) * 1.5f;
            }

            // Periodic dark pulse during the ritual
            if (_ritualTickTimer <= 0f)
            {
                _ritualTickTimer = 3.5f;
                SpawnRitualJinn();
            }

            if (_ritualTimer <= 0f)
            {
                PowerLevel++;
                if (RitualAuraLight != null) RitualAuraLight.enabled = false;
                CurrentState = SorcererState.Patrol;
                PickNewPatrolPoint();
                Core.GameManager.Instance?.Notify($"اكتملت طقوس الساعة 3:00 (اليوم {_pendingRitualDay})! ارتفعت قوة الساحر الأعمى إلى المستوى {PowerLevel}.");
            }
        }

        private void SpawnRitualJinn()
        {
            if (JinnPrefab == null || RitualCenterPoint == null) return;
            Vector3 offset = new Vector3(Random.Range(-2.5f, 2.5f), 0f, Random.Range(-2.5f, 2.5f));
            var spawned = Instantiate(JinnPrefab, RitualCenterPoint.position + offset, Quaternion.identity);
            var jinn = spawned.GetComponent<JinnAI>();
            if (jinn != null)
            {
                jinn.PlayerTransform = PlayerTransform;
                jinn.MaxHealth += PowerLevel * 12f;
                jinn.AttackDamage += PowerLevel * 2f;
            }
        }

        private void PickNewPatrolPoint()
        {
            Vector3 origin = RitualCenterPoint != null ? RitualCenterPoint.position : transform.position;
            Vector2 rnd = Random.insideUnitCircle * PatrolRadius;
            _patrolTarget = new Vector3(origin.x + rnd.x, transform.position.y, origin.z + rnd.y);
        }

        private void MoveToward(Vector3 target, float speed)
        {
            Vector3 dir = target - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) return;

            transform.position += dir.normalized * speed * Time.deltaTime;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir.normalized), Time.deltaTime * 5f);
        }

        private float HorizontalDistance(Vector3 a, Vector3 b)
        {
            a.y = 0f;
            b.y = 0f;
            return Vector3.Distance(a, b);
        }
    }
}
