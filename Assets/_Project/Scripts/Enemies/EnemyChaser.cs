using UnityEngine;

namespace ArenaSurvivor
{
    /// <summary>Basic melee pursuit archetype; requires CharacterController and Health.</summary>
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(Health))]
    [DisallowMultipleComponent]
    public sealed class EnemyChaser : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField, Min(0f)] private float moveSpeed = 3f;
        [SerializeField, Min(0f)] private float contactDamage = 10f;
        [SerializeField, Min(0.1f)] private float attackInterval = 1f;
        [SerializeField, Min(0f)] private float attackRange = 1.35f;
        [SerializeField, Min(0f)] private float gravity = 25f;

        private CharacterController controller;
        private Health health;
        private float verticalVelocity;
        private float nextAttackTime;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            health = GetComponent<Health>();
            health.Died += HandleDeath;
        }

        public void SetTarget(Transform newTarget) { target = newTarget; }

        private void Update()
        {
            if (!health.IsAlive || target == null || !controller.enabled) return;

            Vector3 delta = target.position - transform.position;
            delta.y = 0f;
            float distance = delta.magnitude;
            Vector3 horizontalVelocity = Vector3.zero;

            if (distance > attackRange && distance > 0.001f)
            {
                Vector3 direction = delta / distance;
                horizontalVelocity = direction * moveSpeed;
                transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
            }

            if (controller.isGrounded && verticalVelocity < 0f)
                verticalVelocity = -2f;
            verticalVelocity -= gravity * Time.deltaTime;

            Vector3 frameVelocity = horizontalVelocity + Vector3.up * verticalVelocity;
            controller.Move(frameVelocity * Time.deltaTime);

            if (distance <= attackRange && Time.time >= nextAttackTime)
            {
                IDamageable damageable = target.GetComponentInParent<IDamageable>();
                if (damageable != null && damageable.IsAlive)
                    damageable.TakeDamage(contactDamage);

                nextAttackTime = Time.time + attackInterval;
            }
        }

        private void HandleDeath()
        {
            enabled = false;
            if (controller != null) controller.enabled = false;
        }

        private void OnDestroy()
        {
            if (health != null) health.Died -= HandleDeath;
        }
    }
}
