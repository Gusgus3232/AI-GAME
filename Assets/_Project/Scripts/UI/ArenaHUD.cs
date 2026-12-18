using UnityEngine;
using UnityEngine.UI;

namespace ArenaSurvivor
{
    /// <summary>Lightweight runtime HUD for the greybox vertical slice.</summary>
    [DisallowMultipleComponent]
    public sealed class ArenaHUD : MonoBehaviour
    {
        [SerializeField] private Health playerHealth;
        [SerializeField] private PlayerProgression progression;
        [SerializeField] private ArenaWaveSpawner waveSpawner;
        [SerializeField] private PlayerMotor playerMotor;
        [SerializeField] private Text statusText;
        [SerializeField] private Text waveText;
        [SerializeField] private Text helpText;

        private bool deathShown;

        public void Configure(Health health, PlayerProgression playerProgression,
            ArenaWaveSpawner spawner, PlayerMotor motor, Text status, Text wave, Text help)
        {
            playerHealth = health;
            progression = playerProgression;
            waveSpawner = spawner;
            playerMotor = motor;
            statusText = status;
            waveText = wave;
            helpText = help;
        }

        private void Update()
        {
            if (playerHealth == null || progression == null || waveSpawner == null) return;

            if (statusText != null)
            {
                statusText.text = $"HP  {Mathf.CeilToInt(playerHealth.CurrentHealth)} / {Mathf.CeilToInt(playerHealth.MaximumHealth)}"
                    + $"\nLEVEL  {progression.Level}   XP  {progression.CurrentExperience} / {progression.ExperienceToNextLevel}";
            }

            if (waveText != null)
            {
                string phase = waveSpawner.IsBetweenWaves ? "NEXT WAVE INCOMING" : "SURVIVE";
                waveText.text = $"WAVE  {waveSpawner.CurrentWave}\n{phase}   ENEMIES  {waveSpawner.AliveEnemies + waveSpawner.RemainingToSpawn}";
            }

            if (!playerHealth.IsAlive && !deathShown)
            {
                deathShown = true;
                if (playerMotor != null) playerMotor.enabled = false;
                waveSpawner.enabled = false;
                if (helpText != null) helpText.text = "YOU DIED  •  CLOSE PLAY MODE TO RESET";
            }
        }
    }
}
