using UnityEngine;
using Fusionverse.Data.Managers;

namespace Fusionverse.Meta
{
    public class ProgressionManager : MonoBehaviour
    {
        public static ProgressionManager Instance { get; private set; }

        private const int BASE_XP_REQUIREMENT = 1000;
        private const float XP_MULTIPLIER = 1.2f;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public void AddXP(int amount)
        {
            var profile = DataManager.Instance.CurrentProfile;
            profile.xp += amount;
            
            int xpRequired = GetXPRequiredForLevel(profile.level);
            
            if (profile.xp >= xpRequired)
            {
                LevelUp();
            }

            DataManager.Instance.SaveProfile();
        }

        private void LevelUp()
        {
            var profile = DataManager.Instance.CurrentProfile;
            
            // Deduct required XP and increment level
            profile.xp -= GetXPRequiredForLevel(profile.level);
            profile.level++;
            
            Debug.Log($"LEVEL UP! Player is now Level {profile.level}");
            
            // Check world unlocks based on level
            CheckWorldUnlocks(profile.level);
            
            // If they had massive XP, check if they level up again
            if (profile.xp >= GetXPRequiredForLevel(profile.level))
            {
                LevelUp();
            }
        }

        public int GetXPRequiredForLevel(int targetLevel)
        {
            return Mathf.FloorToInt(BASE_XP_REQUIREMENT * Mathf.Pow(XP_MULTIPLIER, targetLevel - 1));
        }

        private void CheckWorldUnlocks(int currentLevel)
        {
            if (currentLevel == 10) Debug.Log("Unlocked World 2: Volcano Kingdom");
            if (currentLevel == 20) Debug.Log("Unlocked World 3: Frozen Peaks");
            // Expand based on PRD worlds...
        }
    }
}
