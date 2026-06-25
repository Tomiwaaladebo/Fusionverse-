using UnityEngine;
using Fusionverse.Data.Models;
using System.Threading.Tasks;
// using Firebase.Firestore;

namespace Fusionverse.Data.Managers
{
    public class CloudSync : MonoBehaviour
    {
        public static CloudSync Instance { get; private set; }

        // private FirebaseFirestore db;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                
                // InitializeFirestore();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        /*
        private void InitializeFirestore()
        {
            db = FirebaseFirestore.DefaultInstance;
        }
        */

        public void SyncProfile(PlayerProfile profile)
        {
            Debug.Log($"Syncing PlayerProfile ({profile.playerId}) to Firebase Firestore...");
            // if (db == null) return;
            // DocumentReference docRef = db.Collection("users").Document(profile.playerId);
            // docRef.SetAsync(profile).ContinueWithOnMainThread(task => {
            //     Debug.Log("Profile synced successfully.");
            // });
        }

        public void SyncEncyclopedia(EncyclopediaState state)
        {
            Debug.Log("Syncing EncyclopediaState to Firebase Firestore...");
            // In a real implementation we would grab the playerId and sync a subcollection or dedicated document
            // DocumentReference docRef = db.Collection("encyclopedias").Document(DataManager.Instance.CurrentProfile.playerId);
            // docRef.SetAsync(state);
        }
    }
}
