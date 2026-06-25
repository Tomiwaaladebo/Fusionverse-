using UnityEngine;
using UnityEngine.UIElements;
using Fusionverse.Meta;
using Fusionverse.Data.Models;

namespace Fusionverse.UI.MetaUI
{
    public class EncyclopediaUIController : MonoBehaviour
    {
        [SerializeField] private UIDocument uiDocument;
        
        private VisualElement root;
        private ScrollView elementsScrollView;
        private Label progressLabel;

        private void OnEnable()
        {
            if (uiDocument != null)
            {
                root = uiDocument.rootVisualElement;
                if (root != null)
                {
                    elementsScrollView = root.Q<ScrollView>("ElementsScrollView");
                    progressLabel = root.Q<Label>("ProgressLabel");
                }

                // Subscribe to discovery events to update UI in real-time
                if (EncyclopediaManager.Instance != null)
                {
                    EncyclopediaManager.Instance.OnElementDiscovered += HandleNewDiscovery;
                }

                RefreshUI();
            }
        }

        private void OnDisable()
        {
            if (EncyclopediaManager.Instance != null)
            {
                EncyclopediaManager.Instance.OnElementDiscovered -= HandleNewDiscovery;
            }
        }

        private void HandleNewDiscovery(ElementDiscovery newDiscovery)
        {
            RefreshUI();
            // Could also trigger a specific "New Discovery" popup animation here
        }

        public void RefreshUI()
        {
            if (elementsScrollView == null || progressLabel == null || Fusionverse.Data.Managers.DataManager.Instance == null) return;

            elementsScrollView.Clear();

            var discoveredElements = Fusionverse.Data.Managers.DataManager.Instance.Encyclopedia.discoveredElements;
            
            progressLabel.text = $"Discovered: {discoveredElements.Count}";

            foreach (var discovery in discoveredElements)
            {
                // Create a basic UI element for each discovered item
                // In a real project, we would load a VisualTreeAsset template
                var elementBox = new Box();
                elementBox.AddToClassList("encyclopedia-item");
                
                var nameLabel = new Label(discovery.elementId.ToUpper());
                elementBox.Add(nameLabel);
                
                var countLabel = new Label($"Created: {discovery.discoveryCount} times");
                elementBox.Add(countLabel);

                elementsScrollView.Add(elementBox);
            }
        }
    }
}
