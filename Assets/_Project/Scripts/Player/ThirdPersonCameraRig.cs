using UnityEngine;

namespace ArenaSurvivor
{
    /// <summary>Late-updated follow camera. Assign target and tune offset in the Inspector.</summary>
    [DisallowMultipleComponent]
    public sealed class ThirdPersonCameraRig : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 offset = new Vector3(0f, 8f, -7f);
        [SerializeField, Min(0.01f)] private float positionSharpness = 8f;
        [SerializeField, Min(0.01f)] private float lookHeight = 1.2f;

        public void SetTarget(Transform newTarget) { target = newTarget; }

        private void LateUpdate()
        {
            if (target == null) return;
            Vector3 desired = target.position + offset;
            float blend = 1f - Mathf.Exp(-positionSharpness * Time.deltaTime);
            transform.position = Vector3.Lerp(transform.position, desired, blend);
            transform.LookAt(target.position + Vector3.up * lookHeight);
        }
    }
}
