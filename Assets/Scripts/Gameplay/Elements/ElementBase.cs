using UnityEngine;

namespace Fusionverse.Gameplay.Elements
{
    // Represents a single element tile on the board
    public class ElementBase : MonoBehaviour
    {
        public string ElementId { get; private set; }
        public string ElementName { get; private set; }
        public int Tier { get; private set; }
        
        public int GridX { get; set; }
        public int GridY { get; set; }

        public void Initialize(string id, string name, int tier)
        {
            ElementId = id;
            ElementName = name;
            Tier = tier;
        }
        
        // Placeholder for visual updates
        public void UpdateVisuals()
        {
            // Set sprite, colors, particle effects based on ElementId
        }
    }
}
