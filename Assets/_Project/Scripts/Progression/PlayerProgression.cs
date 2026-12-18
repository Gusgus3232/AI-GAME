using System;
using UnityEngine;

namespace ArenaSurvivor
{
    /// <summary>Run-scoped XP and level state. Persistent currency is intentionally handled separately.</summary>
    [DisallowMultipleComponent]
    public sealed class PlayerProgression : MonoBehaviour
    {
        [SerializeField, Min(1)] private int startingLevel = 1;
        [SerializeField, Min(1)] private int baseExperienceToNextLevel = 10;
        [SerializeField, Min(1f)] private float experienceGrowth = 1.25f;

        public int Level { get; private set; }
        public int CurrentExperience { get; private set; }
        public int ExperienceToNextLevel { get; private set; }
        public event Action<int> LevelChanged;
        public event Action<int, int> ExperienceChanged;

        private void Awake()
        {
            Level = Mathf.Max(1, startingLevel);
            CurrentExperience = 0;
            ExperienceToNextLevel = CalculateRequirement(Level);
        }

        public void AddExperience(int amount)
        {
            if (amount <= 0) return;

            long remaining = amount;
            while (remaining > 0 && Level < int.MaxValue)
            {
                int needed = ExperienceToNextLevel - CurrentExperience;
                if (remaining < needed)
                {
                    CurrentExperience += (int)remaining;
                    remaining = 0;
                }
                else
                {
                    remaining -= needed;
                    Level++;
                    CurrentExperience = 0;
                    ExperienceToNextLevel = CalculateRequirement(Level);
                    LevelChanged?.Invoke(Level);
                }
            }

            ExperienceChanged?.Invoke(CurrentExperience, ExperienceToNextLevel);
        }

        private int CalculateRequirement(int level)
        {
            double requirement = baseExperienceToNextLevel * Math.Pow(Math.Max(1f, experienceGrowth), level - 1);
            return requirement >= int.MaxValue ? int.MaxValue : Math.Max(1, (int)Math.Ceiling(requirement));
        }
    }
}
