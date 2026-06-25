using System;

namespace Fusionverse.Data.Models
{
    [Serializable]
    public class PlayerProfile
    {
        public string playerId;
        public string username;
        public int xp;
        public int level;
        public int coins;
        public int gems;
        public long lastLoginTimestamp;
        
        // Example simple settings object
        public SettingsData settings;
    }

    [Serializable]
    public class SettingsData
    {
        public float musicVolume = 1f;
        public float sfxVolume = 1f;
        public bool hapticEnabled = true;
    }
}
