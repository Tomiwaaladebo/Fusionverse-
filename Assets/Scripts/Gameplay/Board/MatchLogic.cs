using UnityEngine;
using System.Collections.Generic;
using Fusionverse.Gameplay.Elements;

namespace Fusionverse.Gameplay.Board
{
    public class MatchLogic : MonoBehaviour
    {
        // Placeholder algorithm for Match-3 detection
        // In a real implementation, this would take the grid data structure as input

        public List<ElementBase> FindMatches(ElementBase[,] grid, int width, int height)
        {
            List<ElementBase> matchedElements = new List<ElementBase>();

            // Horizontal scan
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width - 2; x++)
                {
                    ElementBase e1 = grid[x, y];
                    ElementBase e2 = grid[x + 1, y];
                    ElementBase e3 = grid[x + 2, y];

                    if (e1 != null && e2 != null && e3 != null)
                    {
                        if (e1.ElementId == e2.ElementId && e2.ElementId == e3.ElementId)
                        {
                            if (!matchedElements.Contains(e1)) matchedElements.Add(e1);
                            if (!matchedElements.Contains(e2)) matchedElements.Add(e2);
                            if (!matchedElements.Contains(e3)) matchedElements.Add(e3);
                        }
                    }
                }
            }

            // Vertical scan
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height - 2; y++)
                {
                    ElementBase e1 = grid[x, y];
                    ElementBase e2 = grid[x, y + 1];
                    ElementBase e3 = grid[x, y + 2];

                    if (e1 != null && e2 != null && e3 != null)
                    {
                        if (e1.ElementId == e2.ElementId && e2.ElementId == e3.ElementId)
                        {
                            if (!matchedElements.Contains(e1)) matchedElements.Add(e1);
                            if (!matchedElements.Contains(e2)) matchedElements.Add(e2);
                            if (!matchedElements.Contains(e3)) matchedElements.Add(e3);
                        }
                    }
                }
            }

            return matchedElements;
        }
    }
}
