using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Fusionverse.UI.Popups
{
    public class LevelResultsPopup : MonoBehaviour
    {
        [Header("Containers")]
        [SerializeField] private GameObject victoryPanel;
        [SerializeField] private GameObject failurePanel;

        [Header("Victory Components")]
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private Button doubleCoinsAdButton;
        [SerializeField] private Button continueButton;

        [Header("Failure Components")]
        [SerializeField] private Button extraMovesAdButton;
        [SerializeField] private Button retryButton;

        private void Awake()
        {
            HideAll();
            SetupListeners();
        }

        public void ShowVictory(int score)
        {
            HideAll();
            victoryPanel.SetActive(true);
            scoreText.text = $"Score: {score}";
        }

        public void ShowFailure()
        {
            HideAll();
            failurePanel.SetActive(true);
        }

        private void HideAll()
        {
            if (victoryPanel != null) victoryPanel.SetActive(false);
            if (failurePanel != null) failurePanel.SetActive(false);
        }

        private void SetupListeners()
        {
            // Victory Actions
            doubleCoinsAdButton?.onClick.AddListener(() => 
            {
                Debug.Log("Playing Rewarded Ad: Double Coins...");
                // Add GoogleMobileAds hook here
            });

            continueButton?.onClick.AddListener(() => 
            {
                Debug.Log("Returning to World Map...");
            });

            // Failure Actions
            extraMovesAdButton?.onClick.AddListener(() => 
            {
                Debug.Log("Playing Rewarded Ad: Extra Moves...");
                HideAll();
                // Add logic to grant moves and resume game
            });

            retryButton?.onClick.AddListener(() => 
            {
                Debug.Log("Retrying Level...");
                // Add logic to restart scene
            });
        }
    }
}
