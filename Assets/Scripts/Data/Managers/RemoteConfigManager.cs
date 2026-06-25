using UnityEngine;
using System.Threading.Tasks;
using System;
// using Firebase.RemoteConfig; // Uncomment when Firebase is imported
// using Firebase.Extensions;

namespace Fusionverse.Data.Managers
{
    public class RemoteConfigManager : MonoBehaviour
    {
        public static RemoteConfigManager Instance { get; private set; }

        public event Action OnConfigFetched;

        // Fallback default values
        public float GlobalDifficultyMultiplier { get; private set; } = 1.0f;
        public string ActiveEventName { get; private set; } = "none";

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                FetchConfigAsync();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// Fetches the remote config silently in the background.
        /// Does not block the loading screen.
        /// </summary>
        private void FetchConfigAsync()
        {
            Debug.Log("Starting background fetch for Remote Config...");
            
            /*
            FirebaseRemoteConfig.DefaultInstance.FetchAsync(TimeSpan.Zero).ContinueWithOnMainThread(fetchTask =>
            {
                if (fetchTask.IsCompleted)
                {
                    FirebaseRemoteConfig.DefaultInstance.ActivateAsync().ContinueWithOnMainThread(activateTask =>
                    {
                        Debug.Log("Remote Config activated successfully.");
                        
                        // Parse values
                        GlobalDifficultyMultiplier = (float)FirebaseRemoteConfig.DefaultInstance.GetValue("global_difficulty_multiplier").DoubleValue;
                        ActiveEventName = FirebaseRemoteConfig.DefaultInstance.GetValue("active_event_name").StringValue;
                        
                        OnConfigFetched?.Invoke();
                    });
                }
                else
                {
                    Debug.LogWarning("Failed to fetch Remote Config. Using default values.");
                }
            });
            */
            
            // Simulation of successful fetch for offline testing
            Invoke(nameof(SimulateFetchSuccess), 2.0f);
        }

        private void SimulateFetchSuccess()
        {
            Debug.Log("Mock Remote Config fetched. (Background sync complete)");
            OnConfigFetched?.Invoke();
        }
    }
}
