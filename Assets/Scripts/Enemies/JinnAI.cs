using UnityEngine;

namespace SevenFloorsHorror.Enemies
{
    public enum JinnSoldierCommand
    {
        Follow,
        Defend,   // Intercepts & stuns Blind Sorcerer or enemy Jinn
        Scout,    // Moves ahead to detect nearby surreal doors/threats
        Distract  // Creates noise to lure the Blind Sorcerer away from the player
    }

    /// <summary>
    /// Deepened Jinn servant AI:
    /// - Enemy Jinn possess overwhelming supernatural power until exposed to the Blood-Red Moon (every 7th night).
    /// - Once killed with the player's ordinary sword, converts into a loyal Jinn soldier accepting commands:
    ///   Follow, Defend, Scout, Distract.
    /// </summary>
    public class JinnAI : MonoBehaviour
    {
        [Header("Jinn Stats")]
        public float MaxHealth = 120f;
        public float CurrentHealth { get; private set; }
        public float MoveSpeed = 3.2f;
        public float AttackDamage = 25f;
        public bool IsWeakenedByBloodMoon { get; private set; }
        public bool IsPlayerSoldier { get; private set; }
        public JinnSoldierCommand CurrentCommand { get; private set; } = JinnSoldierCommand.Follow;

        [Header("References")]
        public Transform PlayerTransform;
        public Renderer VisualRenderer;

        private float _attackCooldown;
        private float _commandCooldown;
        private Vector3 _commandTarget;

        private void Start()
        {
            CurrentHealth = MaxHealth;
            if (VisualRenderer == null)
                VisualRenderer = GetComponentInChildren<Renderer>();
        }

        private void Update()
        {
            if (Core.GameManager.Instance != null && Core.GameManager.Instance.CurrentState != Core.GameState.Playing)
                return;

            _attackCooldown -= Time.deltaTime;
            _commandCooldown -= Time.deltaTime;

            if (IsPlayerSoldier)
            {
                UpdateSoldierBehavior();
            }
            else
            {
                HuntPlayer();
            }
        }

        public void IssueCommand(JinnSoldierCommand command)
        {
            if (!IsPlayerSoldier) return;
            CurrentCommand = command;

            if (command == JinnSoldierCommand.Distract && PlayerTransform != null)
            {
                _commandTarget = PlayerTransform.position + PlayerTransform.forward * 10f;
                _commandCooldown = 4f;
                Core.GameManager.Instance?.Notify("أرسلت جندياً من الجن لإصدار ضجيج وتشتيت الساحر الأعمى!");
            }
            else if (command == JinnSoldierCommand.Scout && PlayerTransform != null)
            {
                _commandTarget = PlayerTransform.position + PlayerTransform.forward * 8f;
                Core.GameManager.Instance?.Notify("جندي الجن يستكشف الأبواب أمامك...");
            }
            else if (command == JinnSoldierCommand.Defend)
            {
                Core.GameManager.Instance?.Notify("جندي الجن في وضع الدفاع وحمايتك!");
            }
        }

        public void ExposeToBloodMoon()
        {
            if (IsPlayerSoldier || IsWeakenedByBloodMoon) return;
            IsWeakenedByBloodMoon = true;
            CurrentHealth = Mathf.Min(CurrentHealth, MaxHealth * 0.45f);
            if (VisualRenderer != null)
                VisualRenderer.material.color = new Color(0.95f, 0.35f, 0.35f);

            Core.GameManager.Instance?.Notify("ضوء القمر الأحمر الدموي أضعف الجن! اهجم بسيفك الآن!");
        }

        public void TakeDamage(float amount)
        {
            if (IsPlayerSoldier) return;

            // Jinn have overwhelming supernatural power unless weakened by the Blood-Red Moon
            float effectiveDamage = IsWeakenedByBloodMoon ? amount * 2.2f : amount * 0.2f;
            CurrentHealth -= effectiveDamage;

            if (CurrentHealth <= 0f)
            {
                ConvertToPlayerSoldier();
            }
        }

        private void ConvertToPlayerSoldier()
        {
            IsPlayerSoldier = true;
            CurrentHealth = MaxHealth;
            CurrentCommand = JinnSoldierCommand.Follow;
            if (VisualRenderer != null)
                VisualRenderer.material.color = new Color(0.2f, 0.85f, 1.0f);

            Core.GameManager.Instance?.SystemPhone?.RegisterJinnSoldier();
            Core.GameManager.Instance?.Notify("قتلت جنياً بسيفك العادي! أصبح الآن جندياً تحت أمرك!");
        }

        private void HuntPlayer()
        {
            if (PlayerTransform == null) return;
            Vector3 dir = PlayerTransform.position - transform.position;
            dir.y = 0f;

            if (dir.magnitude > 1.7f && dir.magnitude < 16f)
            {
                MoveToward(PlayerTransform.position, MoveSpeed);
            }
            else if (dir.magnitude <= 1.7f && _attackCooldown <= 0f)
            {
                _attackCooldown = 1.4f;
                float dmg = IsWeakenedByBloodMoon ? AttackDamage * 0.45f : AttackDamage;
                Core.GameManager.Instance?.DamagePlayer(dmg, "هاجمك أحد خدم الجن ذوي القدرات الخارقة!");
            }
        }

        private void UpdateSoldierBehavior()
        {
            if (PlayerTransform == null) return;

            switch (CurrentCommand)
            {
                case JinnSoldierCommand.Follow:
                    Vector3 followPos = PlayerTransform.position - PlayerTransform.forward * 2.2f + PlayerTransform.right * 1.4f;
                    if (Vector3.Distance(transform.position, followPos) > 0.7f)
                        MoveToward(followPos, MoveSpeed * 1.15f);
                    break;

                case JinnSoldierCommand.Defend:
                    var sorcerer = FindObjectOfType<BlindSorcererAI>();
                    if (sorcerer != null && Vector3.Distance(PlayerTransform.position, sorcerer.transform.position) < 9f)
                    {
                        MoveToward(sorcerer.transform.position, MoveSpeed * 1.4f);
                        if (Vector3.Distance(transform.position, sorcerer.transform.position) < 2.2f && _attackCooldown <= 0f)
                        {
                            _attackCooldown = 5.0f;
                            sorcerer.StunByJinnSoldier(3.5f);
                        }
                    }
                    else
                    {
                        Vector3 guardPos = PlayerTransform.position + PlayerTransform.forward * 1.8f;
                        if (Vector3.Distance(transform.position, guardPos) > 0.6f)
                            MoveToward(guardPos, MoveSpeed * 1.15f);
                    }
                    break;

                case JinnSoldierCommand.Scout:
                    MoveToward(_commandTarget, MoveSpeed * 1.3f);
                    if (Vector3.Distance(transform.position, _commandTarget) < 1.0f && _attackCooldown <= 0f)
                    {
                        _attackCooldown = 3.0f;
                        var door = FindNearestDoor();
                        if (door != null)
                            Core.GameManager.Instance?.Notify($"استكشاف الجندي: أقرب باب هو [{door.DoorType}].");
                        CurrentCommand = JinnSoldierCommand.Follow;
                    }
                    break;

                case JinnSoldierCommand.Distract:
                    MoveToward(_commandTarget, MoveSpeed * 1.45f);
                    if (Vector3.Distance(transform.position, _commandTarget) < 1.2f && _commandCooldown <= 0f)
                    {
                        var blindSorcerer = FindObjectOfType<BlindSorcererAI>();
                        if (blindSorcerer != null)
                            blindSorcerer.AlertBySound(_commandTarget, 0.95f);
                        CurrentCommand = JinnSoldierCommand.Follow;
                    }
                    break;
            }
        }

        private World.SurrealDoor FindNearestDoor()
        {
            var doors = FindObjectsOfType<World.SurrealDoor>();
            World.SurrealDoor nearest = null;
            float best = float.MaxValue;
            foreach (var d in doors)
            {
                float dist = Vector3.Distance(transform.position, d.transform.position);
                if (dist < best)
                {
                    best = dist;
                    nearest = d;
                }
            }
            return nearest;
        }

        private void MoveToward(Vector3 target, float speed)
        {
            Vector3 dir = target - transform.position;
            dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) return;
            transform.position += dir.normalized * speed * Time.deltaTime;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir.normalized), Time.deltaTime * 6f);
        }
    }
}
