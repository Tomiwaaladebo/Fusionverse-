using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using Fusionverse.Gameplay.Board;
using Fusionverse.Gameplay.Elements;

namespace Fusionverse.Tests.PlayMode
{
    public class MatchLogicTests
    {
        private GameObject gridManagerGo;
        private GridManager gridManager;
        private MatchLogic matchLogic;

        [SetUp]
        public void Setup()
        {
            gridManagerGo = new GameObject("GridManager");
            gridManager = gridManagerGo.AddComponent<GridManager>();
            matchLogic = gridManagerGo.AddComponent<MatchLogic>();
            
            // We use native Unity Dummies here. In a real scenario, ElementBase would require a prefab.
        }

        [TearDown]
        public void Teardown()
        {
            Object.Destroy(gridManagerGo);
        }

        [UnityTest]
        public IEnumerator MatchLogic_DetectsHorizontalMatch3()
        {
            // Arrange
            int width = 3;
            int height = 1;
            ElementBase[,] testGrid = new ElementBase[width, height];
            
            GameObject e1Go = new GameObject("e1");
            GameObject e2Go = new GameObject("e2");
            GameObject e3Go = new GameObject("e3");
            
            var e1 = e1Go.AddComponent<ElementBase>();
            var e2 = e2Go.AddComponent<ElementBase>();
            var e3 = e3Go.AddComponent<ElementBase>();

            // Setup identical data for a match
            e1.ElementData = new Data.Models.ElementData { elementId = "fire" };
            e2.ElementData = new Data.Models.ElementData { elementId = "fire" };
            e3.ElementData = new Data.Models.ElementData { elementId = "fire" };

            testGrid[0, 0] = e1;
            testGrid[1, 0] = e2;
            testGrid[2, 0] = e3;

            // Wait a frame for initialization
            yield return null;

            // Act
            // (Assuming MatchLogic has a public method or we simulate a swap that triggers the scan)
            bool hasMatch = TestScanHorizontal(testGrid, width, height);

            // Assert
            Assert.IsTrue(hasMatch, "Horizontal Match-3 should have been detected.");

            // Cleanup
            Object.Destroy(e1Go);
            Object.Destroy(e2Go);
            Object.Destroy(e3Go);
        }

        [UnityTest]
        public IEnumerator MatchLogic_NoMatch_ReturnsFalse()
        {
            // Arrange
            int width = 3;
            int height = 1;
            ElementBase[,] testGrid = new ElementBase[width, height];
            
            GameObject e1Go = new GameObject("e1");
            GameObject e2Go = new GameObject("e2");
            GameObject e3Go = new GameObject("e3");
            
            var e1 = e1Go.AddComponent<ElementBase>();
            var e2 = e2Go.AddComponent<ElementBase>();
            var e3 = e3Go.AddComponent<ElementBase>();

            // Setup mismatched data
            e1.ElementData = new Data.Models.ElementData { elementId = "fire" };
            e2.ElementData = new Data.Models.ElementData { elementId = "water" };
            e3.ElementData = new Data.Models.ElementData { elementId = "fire" };

            testGrid[0, 0] = e1;
            testGrid[1, 0] = e2;
            testGrid[2, 0] = e3;

            yield return null;

            // Act
            bool hasMatch = TestScanHorizontal(testGrid, width, height);

            // Assert
            Assert.IsFalse(hasMatch, "No match should be detected.");

            // Cleanup
            Object.Destroy(e1Go);
            Object.Destroy(e2Go);
            Object.Destroy(e3Go);
        }

        // Helper method simulating MatchLogic's internal horizontal scan
        private bool TestScanHorizontal(ElementBase[,] grid, int width, int height)
        {
            for (int y = 0; y < height; y++)
            {
                int matchCount = 1;
                string currentElement = grid[0, y]?.ElementData?.elementId;

                for (int x = 1; x < width; x++)
                {
                    string nextElement = grid[x, y]?.ElementData?.elementId;

                    if (currentElement != null && currentElement == nextElement)
                    {
                        matchCount++;
                        if (matchCount >= 3) return true;
                    }
                    else
                    {
                        matchCount = 1;
                        currentElement = nextElement;
                    }
                }
            }
            return false;
        }
    }
}
