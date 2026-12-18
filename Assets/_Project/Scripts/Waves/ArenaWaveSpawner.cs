using UnityEngine;

namespace ArenaSurvivor
{
    /// <summary>Run-time wave loop for the first playable arena slice.</summary>
    [DisallowMultipleComponent]
    public sealed class ArenaWaveSpawner : MonoBehaviour
    {
        [SerializeField] private Transform player;
        [SerializeField] private GameObject enemyPrefab;
        [SerializeField] private GameObject experiencePickupPrefab;
        [SerializeField, Min(3f)] private float spawnRadius = 13f;
        [SerializeField, Min(0.1f)] private float firstWaveDelay = 2f;
        [SerializeField, Min(0.1f)] private float waveBreak = 3f;
        [SerializeField, Min(0.1f)] private float baseSpawnInterval = 1.15f;

        public int CurrentWave { get; private set; }
        public int AliveEnemies { get; private set; }
        public int RemainingToSpawn { get; private set; }
        public bool IsBetweenWaves => RemainingToSpawn == 0 && AliveEnemies == 0;

        private float spawnTimer;
        private float breakTimer;
        private bool firstWaveStarted;

        private void Start()
        {
            spawnTimer = Mathf.Max(0.1f, firstWaveDelay);
        }

        private void Update()
        {
            if (player == null || enemyPrefab == null) return;

            if (!firstWaveStarted)
            {
                spawnTimer -= Time.deltaTime;
                if (spawnTimer <= 0f) BeginNextWave();
                return;
            }

            if (RemainingToSpawn > 0)
            {
                spawnTimer -= Time.deltaTime;
                if (spawnTimer <= 0f) SpawnOneEnemy();
                return;
            }

            if (AliveEnemies == 0)
            {
                breakTimer -= Time.deltaTime;
                if (breakTimer <= 0f) BeginNextWave();
            }
        }

        private void BeginNextWave()
        {
            firstWaveStarted = true;
            CurrentWave++;
            RemainingToSpawn = Mathf.Min(3 + (CurrentWave - 1) * 2, 30);
            spawnTimer = 0.25f;
        }

        private void SpawnOneEnemy()
        {
            if (enemyPrefab == null || player == null) return;

            Vector2 direction = Random.insideUnitCircle.normalized;
            if (direction.sqrMagnitude < 0.01f) direction = Vector2.right;
            Vector3 spawnPosition = player.position + new Vector3(direction.x, 0f, direction.y) * spawnRadius;

            GameObject enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
            EnemyChaser chaser = enemy.GetComponent<EnemyChaser>();
            Health health = enemy.GetComponent<Health>();
            if (chaser == null || health == null)
            {
                Debug.LogError("Enemy prefab requires EnemyChaser and Health components.", enemy);
                Destroy(enemy);
                RemainingToSpawn--;
                return;
            }

            chaser.SetTarget(player);
            AliveEnemies++;
            health.Died += () => HandleEnemyDeath(enemy, spawnPosition);
            RemainingToSpawn--;
            spawnTimer = Mathf.Max(0.35f, baseSpawnInterval - (CurrentWave - 1) * 0.035f);
        }

        private void HandleEnemyDeath(GameObject enemy, Vector3 deathPosition)
        {
            AliveEnemies = Mathf.Max(0, AliveEnemies - 1);
            if (experiencePickupPrefab != null)
            {
                Vector3 pickupPosition = deathPosition + Vector3.up * 0.45f;
                Instantiate(experiencePickupPrefab, pickupPosition, Quaternion.identity);
            }
            if (enemy != null) Destroy(enemy, 1.25f);

            if (RemainingToSpawn == 0 && AliveEnemies == 0)
                breakTimer = waveBreak;
        }

        public void SetPlayer(Transform target) { player = target; }
    }
}
