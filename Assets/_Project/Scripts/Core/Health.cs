using System;
using UnityEngine;

namespace ArenaSurvivor
{
    /// <summary>Reusable health component. Death is raised once; healing never revives a dead actor.</summary>
    [DisallowMultipleComponent]
    public sealed class Health : MonoBehaviour, IDamageable
    {
        [SerializeField, Min(1f)] private float maximumHealth = 100f;
        [SerializeField] private bool destroyOnDeath;

        public float CurrentHealth { get; private set; }
        public float MaximumHealth => maximumHealth;
        public bool IsAlive { get; private set; }
        public event Action<float, float> HealthChanged;
        public event Action Died;

        private void Awake()
        {
            maximumHealth = Mathf.Max(1f, maximumHealth);
            CurrentHealth = maximumHealth;
            IsAlive = true;
        }

        public void TakeDamage(float amount)
        {
            if (!IsAlive || amount <= 0f || float.IsNaN(amount) || float.IsInfinity(amount)) return;
            SetHealth(CurrentHealth - amount);
            if (CurrentHealth <= 0f)
            {
                IsAlive = false;
                Died?.Invoke();
                if (destroyOnDeath) Destroy(gameObject);
            }
        }

        public void Heal(float amount)
        {
            if (!IsAlive || amount <= 0f || float.IsNaN(amount) || float.IsInfinity(amount)) return;
            SetHealth(CurrentHealth + amount);
        }

        private void SetHealth(float value)
        {
            CurrentHealth = Mathf.Clamp(value, 0f, maximumHealth);
            HealthChanged?.Invoke(CurrentHealth, maximumHealth);
        }
    }
}
