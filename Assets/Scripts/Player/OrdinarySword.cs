using UnityEngine;

namespace SevenFloorsHorror.Player
{
    /// <summary>
    /// Completely ordinary sword — no supernatural powers.
    /// Damage scales only with the player's Solo Leveling-style stats from the System phone.
    /// Defeating a Jinn converts it into the player's soldier.
    /// </summary>
    public class OrdinarySword : MonoBehaviour
    {
        [Header("Sword Stats (Ordinary Blade)")]
        public float BaseDamage = 12f;
        public float AttackRange = 2.6f;
        public float AttackCooldown = 0.65f;
        public LayerMask HitMask = ~0;

        private float _lastAttackTime;

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F) || Input.GetMouseButtonDown(0))
            {
                TryAttack();
            }
        }

        public void TryAttack()
        {
            if (Time.time - _lastAttackTime < AttackCooldown) return;
            _lastAttackTime = Time.time;

            float bonus = Core.GameManager.Instance != null && Core.GameManager.Instance.SystemPhone != null
                ? Core.GameManager.Instance.SystemPhone.StrengthLevel * 4f
                : 0f;

            float totalDamage = BaseDamage + bonus;
            Vector3 origin = transform.position + Vector3.up * 1.1f;

            // Check Jinn hits
            if (Physics.SphereCast(origin, 0.6f, transform.forward, out RaycastHit hit, AttackRange, HitMask))
            {
                var jinn = hit.collider.GetComponent<Enemies.JinnAI>();
                if (jinn != null && !jinn.IsPlayerSoldier)
                {
                    jinn.TakeDamage(totalDamage);
                    return;
                }

                var window = hit.collider.GetComponent<World.BreakableWindow>();
                if (window != null)
                {
                    window.BreakWindow();
                }
            }
        }
    }
}
