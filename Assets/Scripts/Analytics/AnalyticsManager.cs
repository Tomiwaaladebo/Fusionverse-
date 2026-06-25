using UnityEngine;
// using Firebase.Analytics; // Uncomment when Firebase is imported

namespace Fusionverse.Analytics
{
    public class AnalyticsManager : MonoBehaviour
    {
        public static AnalyticsManager Instance { get; private set; }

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

        public void LogLevelStarted(int levelId)
        {
            Debug.Log($"Analytics: Level Started - {levelId}");
            /*
            Parameter[] parameters = {
                new Parameter("level_id", levelId)
            };
            FirebaseAnalytics.LogEvent("level_started", parameters);
            */
        }

        public void LogLevelCompleted(int levelId, int score, int stars)
        {
            Debug.Log($"Analytics: Level Completed - {levelId} | Score: {score} | Stars: {stars}");
            /*
            Parameter[] parameters = {
                new Parameter("level_id", levelId),
                new Parameter("score", score),
                new Parameter("stars_earned", stars)
            };
            FirebaseAnalytics.LogEvent("level_completed", parameters);
            */
        }

        public void LogLevelFailed(int levelId, int movesRemaining, int objectiveRemaining)
        {
            Debug.Log($"Analytics: Level Failed - {levelId} | Obj Remaining: {objectiveRemaining}");
            /*
            Parameter[] parameters = {
                new Parameter("level_id", levelId),
                new Parameter("moves_remaining", movesRemaining),
                new Parameter("objective_remaining", objectiveRemaining)
            };
            FirebaseAnalytics.LogEvent("level_failed", parameters);
            */
        }

        public void LogElementDiscovered(string elementId)
        {
            Debug.Log($"Analytics: Element Discovered - {elementId}");
            /*
            Parameter[] parameters = {
                new Parameter("element_id", elementId)
            };
            FirebaseAnalytics.LogEvent("element_discovered", parameters);
            */
        }

        public void LogAdWatched(string adType, string placement)
        {
            Debug.Log($"Analytics: Ad Watched - Type: {adType} | Placement: {placement}");
            /*
            Parameter[] parameters = {
                new Parameter("ad_type", adType), // "rewarded" or "interstitial"
                new Parameter("placement", placement) // e.g. "double_coins", "extra_moves"
            };
            FirebaseAnalytics.LogEvent("ad_watched", parameters);
            */
        }
    }
}
