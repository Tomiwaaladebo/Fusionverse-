using UnityEngine;
using UnityEngine.UI;
using TMPro; // Standard for text in Unity uGUI

namespace Fusionverse.UI.HUD
{
    public class GameHUDController : MonoBehaviour
    {
        [Header("Top Bar")]
        [SerializeField] private TextMeshProUGUI levelNameText;
        [SerializeField] private TextMeshProUGUI currencyText;
        [SerializeField] private Slider objectiveProgressBar;
        [SerializeField] private TextMeshProUGUI objectiveProgressText;

        [Header("Bottom Dock (Boosters)")]
        [SerializeField] private Button hintButton;
        [SerializeField] private Button swapButton;
        [SerializeField] private Button shuffleButton;
        [SerializeField] private Button catalystButton;
        [SerializeField] private Button chainReactorButton;

        private void Start()
        {
            SetupButtons();
        }

        public void UpdateHUD(string levelName, int coins, int currentObjective, int maxObjective)
        {
            if (levelNameText != null) levelNameText.text = levelName;
            if (currencyText != null) currencyText.text = coins.ToString();
            
            if (objectiveProgressBar != null)
            {
                // Smooth transition could be added here
                objectiveProgressBar.maxValue = maxObjective;
                objectiveProgressBar.value = currentObjective;
            }

            if (objectiveProgressText != null)
            {
                objectiveProgressText.text = $"{currentObjective} / {maxObjective}";
            }
        }

        private void SetupButtons()
        {
            hintButton?.onClick.AddListener(() => Debug.Log("Hint used"));
            swapButton?.onClick.AddListener(() => Debug.Log("Swap used"));
            shuffleButton?.onClick.AddListener(() => Debug.Log("Shuffle used"));
            catalystButton?.onClick.AddListener(() => Debug.Log("Catalyst used"));
            chainReactorButton?.onClick.AddListener(() => Debug.Log("Chain Reactor used"));
        }
    }
}
