using UnityEngine;
using Fusionverse.Gameplay.Board;
using System.Collections.Generic;
using Fusionverse.Gameplay.Elements;

namespace Fusionverse.Gameplay.Boosters
{
    public class BoosterManager : MonoBehaviour
    {
        public static BoosterManager Instance { get; private set; }

        // Needs reference to GridManager to manipulate board
        [SerializeField] private GridManager gridManager;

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

        public void UseSwapBooster(ElementBase element1, ElementBase element2)
        {
            Debug.Log("Using Swap Booster...");
            // Swap logic: ignore adjacency rules and force position swap
            // Element1.GridX <-> Element2.GridX, etc.
        }

        public void UseShuffleBooster()
        {
            Debug.Log("Using Shuffle Booster...");
            // Logic to randomly reorganize the _grid array in GridManager 
            // ensuring no immediate matches are formed upon shuffling.
        }

        public void UseHintBooster()
        {
            Debug.Log("Using Hint Booster...");
            // Logic to scan the board for possible valid Match-3s or Fusions
            // Highlight the suggested tiles visually.
        }
    }
}
