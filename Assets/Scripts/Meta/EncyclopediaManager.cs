using UnityEngine;
using System;
using Fusionverse.Data.Managers;
using Fusionverse.Data.Models;
using System.Linq;

namespace Fusionverse.Meta
{
    public class EncyclopediaManager : MonoBehaviour
    {
        public static EncyclopediaManager Instance { get; private set; }

        public event Action<ElementDiscovery> OnElementDiscovered;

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

        public void RegisterDiscovery(string elementId)
        {
            var encyclopedia = DataManager.Instance.Encyclopedia;
            var discovery = encyclopedia.discoveredElements.FirstOrDefault(e => e.elementId == elementId);

            if (discovery == null)
            {
                // New Discovery!
                discovery = new ElementDiscovery
                {
                    elementId = elementId,
                    discovered = true,
                    discoveryDateTimestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                    discoveryCount = 1,
                    isEvolved = false
                };
                encyclopedia.discoveredElements.Add(discovery);
                
                Debug.Log($"NEW DISCOVERY: {elementId}");
                OnElementDiscovered?.Invoke(discovery);

                // Add XP and Coins for first discovery
                DataManager.Instance.CurrentProfile.xp += 50;
                DataManager.Instance.CurrentProfile.coins += 100;
                DataManager.Instance.SaveProfile();
            }
            else
            {
                // Already discovered, just increment counter
                discovery.discoveryCount++;
            }

            DataManager.Instance.SaveEncyclopedia();
        }

        public bool IsDiscovered(string elementId)
        {
            if (DataManager.Instance == null || DataManager.Instance.Encyclopedia == null) return false;
            return DataManager.Instance.Encyclopedia.discoveredElements.Any(e => e.elementId == elementId);
        }
    }
}
