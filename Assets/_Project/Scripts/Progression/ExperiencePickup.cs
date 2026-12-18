using UnityEngine;

namespace ArenaSurvivor
{
    /// <summary>One-shot trigger pickup that awards run XP to a PlayerProgression component.</summary>
    [RequireComponent(typeof(Collider))]
    [DisallowMultipleComponent]
    public sealed class ExperiencePickup : MonoBehaviour
    {
        [SerializeField, Min(1)] private int experienceAmount = 1;
        [SerializeField] private bool destroyOnCollect = true;

        private bool collected;

        private void Awake()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        private void Reset()
        {
            Collider pickupCollider = GetComponent<Collider>();
            pickupCollider.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (collected) return;

            PlayerProgression progression = other.GetComponentInParent<PlayerProgression>();
            if (progression == null) return;

            collected = true;
            progression.AddExperience(experienceAmount);
            if (destroyOnCollect)
                Destroy(gameObject);
            else
                gameObject.SetActive(false);
        }
    }
}
