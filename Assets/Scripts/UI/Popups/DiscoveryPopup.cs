using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using Fusionverse.Data.Models;

namespace Fusionverse.UI.Popups
{
    public class DiscoveryPopup : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI elementNameText;
        [SerializeField] private TextMeshProUGUI rewardText;
        [SerializeField] private Image elementImage;
        [SerializeField] private GameObject popupPanel;
        
        // Configuration
        [SerializeField] private float autoDismissTime = 3f;

        private Coroutine dismissCoroutine;

        private void Awake()
        {
            if (popupPanel != null) popupPanel.SetActive(false);
        }

        public void ShowDiscovery(ElementDiscovery discovery)
        {
            if (popupPanel == null) return;

            // Pause game logic here (e.g., Time.timeScale = 0 or custom logic)
            Debug.Log("Game Paused for Discovery.");

            elementNameText.text = discovery.elementId.ToUpper();
            rewardText.text = "+50 XP\n+100 Coins";
            
            popupPanel.SetActive(true);

            if (dismissCoroutine != null) StopCoroutine(dismissCoroutine);
            dismissCoroutine = StartCoroutine(AutoDismissRoutine());
        }

        private IEnumerator AutoDismissRoutine()
        {
            // Real time so it works even if Time.timeScale == 0
            yield return new WaitForSecondsRealtime(autoDismissTime);
            Dismiss();
        }

        public void Dismiss()
        {
            if (dismissCoroutine != null) StopCoroutine(dismissCoroutine);
            
            if (popupPanel != null) popupPanel.SetActive(false);
            
            // Resume game logic here
            Debug.Log("Game Resumed.");
        }
    }
}
