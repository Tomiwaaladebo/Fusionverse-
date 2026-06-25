using UnityEngine;
using System.IO;
using Fusionverse.Data.Models;

namespace Fusionverse.Data.Managers
{
    public class DataManager : MonoBehaviour
    {
        public static DataManager Instance { get; private set; }

        public PlayerProfile CurrentProfile { get; private set; }
        public EncyclopediaState Encyclopedia { get; private set; }

        private string profilePath;
        private string encyclopediaPath;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                
                profilePath = Path.Combine(Application.persistentDataPath, "profile.json");
                encyclopediaPath = Path.Combine(Application.persistentDataPath, "encyclopedia.json");
                
                LoadLocalData();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void LoadLocalData()
        {
            // Load Profile
            if (File.Exists(profilePath))
            {
                string json = File.ReadAllText(profilePath);
                CurrentProfile = JsonUtility.FromJson<PlayerProfile>(json);
            }
            else
            {
                CurrentProfile = new PlayerProfile { playerId = System.Guid.NewGuid().ToString(), xp = 0, level = 1, coins = 0, gems = 0 };
                SaveProfile();
            }

            // Load Encyclopedia
            if (File.Exists(encyclopediaPath))
            {
                string json = File.ReadAllText(encyclopediaPath);
                Encyclopedia = JsonUtility.FromJson<EncyclopediaState>(json);
            }
            else
            {
                Encyclopedia = new EncyclopediaState();
                SaveEncyclopedia();
            }
            
            Debug.Log("Local data loaded.");
        }

        public void SaveProfile()
        {
            string json = JsonUtility.ToJson(CurrentProfile, true);
            File.WriteAllText(profilePath, json);
            CloudSync.Instance?.SyncProfile(CurrentProfile);
        }

        public void SaveEncyclopedia()
        {
            string json = JsonUtility.ToJson(Encyclopedia, true);
            File.WriteAllText(encyclopediaPath, json);
            CloudSync.Instance?.SyncEncyclopedia(Encyclopedia);
        }
    }
}
