using System;
using System.Collections.Generic;

namespace Fusionverse.Data.Models
{
    [Serializable]
    public class BoardConfig
    {
        public int width = 7;
        public int height = 7;
        public string pattern = "square";
    }

    [Serializable]
    public class LevelBlueprint
    {
        public int levelId;
        public BoardConfig boardConfig = new BoardConfig();
        public string objectiveType = "collect";
        public string objectiveTarget = "fire";
        public int objectiveAmount = 15;
        public int moveLimit = 20;
        public string difficultyTier = "tutorial";
        public List<string> availableElements = new List<string>() { "fire", "water", "earth", "air" };
    }
}
