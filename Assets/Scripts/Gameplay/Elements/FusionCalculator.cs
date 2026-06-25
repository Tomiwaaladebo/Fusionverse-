using UnityEngine;
using System.Collections.Generic;

namespace Fusionverse.Gameplay.Elements
{
    public class FusionCalculator : MonoBehaviour
    {
        // Represents a single reaction rule from Reactions.json
        [System.Serializable]
        public struct ReactionRule
        {
            public string inputA;
            public string inputB;
            public string result;
            public int xpReward;
            public int coinReward;
        }

        [SerializeField] private TextAsset reactionsJsonData;
        private List<ReactionRule> _reactionRules = new List<ReactionRule>();

        private void Start()
        {
            LoadReactions();
        }

        private void LoadReactions()
        {
            if (reactionsJsonData == null)
            {
                Debug.LogWarning("Reactions JSON not assigned. Load it from Resources/Data in actual implementation.");
                return;
            }

            // Requires a wrapper class to parse JSON arrays in Unity
            // _reactionRules = JsonUtility.FromJson<Wrapper>(reactionsJsonData.text).reactions;
        }

        /// <summary>
        /// Checks if two adjacent elements can fuse.
        /// </summary>
        /// <returns>The resulting element ID if successful, otherwise null.</returns>
        public string CheckFusion(string idA, string idB)
        {
            foreach (var rule in _reactionRules)
            {
                if ((rule.inputA == idA && rule.inputB == idB) || 
                    (rule.inputA == idB && rule.inputB == idA))
                {
                    return rule.result;
                }
            }
            
            return null; // No valid fusion
        }
    }
}
