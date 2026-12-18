using UnityEngine;

namespace ArenaSurvivor
{
    /// <summary>Starter automated single-target weapon. Uses a reusable overlap buffer.</summary>
    [DisallowMultipleComponent]
    public sealed class AutoTargetWeapon : MonoBehaviour
    {
        [SerializeField] private Transform firingOrigin;
        [SerializeField] private LayerMask targetLayers = ~0;
        [SerializeField, Min(0.1f)] private float range = 9f;
        [SerializeField, Min(0.01f)] private float shotsPerSecond = 1f;
        [SerializeField, Min(0f)] private float damage = 12f;
        [SerializeField, Min(1)] private int overlapCapacity = 32;

        private Collider[] overlaps;
        private float nextShotTime;

        private void Awake()
        {
            overlaps = new Collider[Mathf.Clamp(overlapCapacity, 1, 256)];
            if (firingOrigin == null) firingOrigin = transform;
        }

        private void Update()
        {
            if (Time.time < nextShotTime) return;
            IDamageable target = FindNearestTarget();
            if (target == null) return;
            target.TakeDamage(damage);
            nextShotTime = Time.time + 1f / Mathf.Max(0.1f, shotsPerSecond);
        }

        private IDamageable FindNearestTarget()
        {
            int count = Physics.OverlapSphereNonAlloc(firingOrigin.position, range, overlaps, targetLayers, QueryTriggerInteraction.Ignore);
            IDamageable best = null;
            float bestDistance = range * range;
            for (int i = 0; i < count; i++)
            {
                Collider hit = overlaps[i];
                if (hit == null) continue;
                IDamageable candidate = hit.GetComponentInParent<IDamageable>();
                if (candidate == null || !candidate.IsAlive) continue;
                // Never acquire a damageable component on this weapon's own actor.
                if (candidate is Component candidateComponent && candidateComponent.transform.root == transform.root) continue;
                float sqrDistance = (candidate is Component component)
                    ? (component.transform.position - firingOrigin.position).sqrMagnitude
                    : (hit.transform.position - firingOrigin.position).sqrMagnitude;
                if (sqrDistance < bestDistance)
                {
                    bestDistance = sqrDistance;
                    best = candidate;
                }
            }
            return best;
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(firingOrigin != null ? firingOrigin.position : transform.position, range);
        }
#endif
    }
}
