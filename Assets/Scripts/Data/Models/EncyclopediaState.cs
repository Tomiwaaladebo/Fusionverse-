using System;
using System.Collections.Generic;

namespace Fusionverse.Data.Models
{
    [Serializable]
    public class EncyclopediaState
    {
        // Dictionary-like behavior, using a list for simple Unity JSON serialization
        public List<ElementDiscovery> discoveredElements = new List<ElementDiscovery>();
    }

    [Serializable]
    public class ElementDiscovery
    {
        public string elementId;
        public bool discovered;
        public long discoveryDateTimestamp;
        public int discoveryCount;
        public bool isEvolved;
    }
}
