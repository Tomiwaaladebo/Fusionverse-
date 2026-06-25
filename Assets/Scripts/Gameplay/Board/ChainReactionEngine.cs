using UnityEngine;

namespace Fusionverse.Gameplay.Board
{
    public class ChainReactionEngine : MonoBehaviour
    {
        public static ChainReactionEngine Instance { get; private set; }

        private int currentChainLength = 0;
        private float currentMultiplier = 1.0f;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public void RegisterReaction()
        {
            currentChainLength++;
            CalculateMultiplier();
            
            Debug.Log($"Chain Reaction! Length: {currentChainLength} | Multiplier: {currentMultiplier}x");
            
            // Optionally, trigger specific visual feedback based on chain length
            if (currentChainLength >= 5)
            {
                Core.VFXManager.Instance?.TriggerScreenShake(0.5f, 0.5f);
            }
        }

        public void ResetChain()
        {
            if (currentChainLength > 1)
            {
                Debug.Log($"Chain Ended. Final Length: {currentChainLength}");
            }
            currentChainLength = 0;
            currentMultiplier = 1.0f;
        }

        public float GetCurrentMultiplier()
        {
            return currentMultiplier;
        }

        private void CalculateMultiplier()
        {
            // Logic based on GDD combo multipliers table
            if (currentChainLength >= 20) currentMultiplier = 10.0f;
            else if (currentChainLength >= 10) currentMultiplier = 5.0f;
            else if (currentChainLength >= 5) currentMultiplier = 2.0f;
            else if (currentChainLength >= 3) currentMultiplier = 1.5f;
            else if (currentChainLength >= 2) currentMultiplier = 1.2f;
            else currentMultiplier = 1.0f;
        }
    }
}
