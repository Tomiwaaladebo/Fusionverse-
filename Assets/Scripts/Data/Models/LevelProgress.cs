using System;

namespace Fusionverse.Data.Models
{
    [Serializable]
    public class LevelProgress
    {
        public int levelId;
        public int starsEarned; // 0-3
        public int bestScore;
        public string status; // e.g., "locked", "unlocked", "completed"
        public long completionTimestamp;
    }
}
