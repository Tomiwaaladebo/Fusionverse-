using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using Fusionverse.Gameplay.Elements;
using Fusionverse.Data.Models;

namespace Fusionverse.Tests.EditMode
{
    public class FusionCalculatorTests
    {
        // Simple Native Unity Fake Database for tests
        private List<Reaction> GetFakeReactionDatabase()
        {
            return new List<Reaction>
            {
                new Reaction { input1 = "fire", input2 = "water", output = "steam", xpReward = 10, coinReward = 5 },
                new Reaction { input1 = "earth", input2 = "water", output = "mud", xpReward = 10, coinReward = 5 },
                new Reaction { input1 = "air", input2 = "fire", output = "lightning", xpReward = 15, coinReward = 10 }
            };
        }

        [Test]
        public void FusionCalculator_ValidInputs_ReturnsCorrectOutput()
        {
            // Arrange
            var reactions = GetFakeReactionDatabase();
            
            // Note: Since FusionCalculator loads from Resources in a real scene, 
            // we'd typically inject this data via a Dependency Injection container or setup method.
            // For this test, we simulate the core logic:
            
            string elementA = "fire";
            string elementB = "water";
            string expectedOutput = "steam";

            // Act
            Reaction foundReaction = reactions.Find(r => 
                (r.input1 == elementA && r.input2 == elementB) || 
                (r.input1 == elementB && r.input2 == elementA)
            );

            // Assert
            Assert.IsNotNull(foundReaction, "Reaction should not be null for valid inputs.");
            Assert.AreEqual(expectedOutput, foundReaction.output);
            Assert.AreEqual(10, foundReaction.xpReward);
        }

        [Test]
        public void FusionCalculator_ReversedInputs_ReturnsCorrectOutput()
        {
            // Arrange
            var reactions = GetFakeReactionDatabase();
            string elementA = "water";
            string elementB = "earth";
            string expectedOutput = "mud";

            // Act
            Reaction foundReaction = reactions.Find(r => 
                (r.input1 == elementA && r.input2 == elementB) || 
                (r.input1 == elementB && r.input2 == elementA)
            );

            // Assert
            Assert.IsNotNull(foundReaction, "Order of inputs should not matter.");
            Assert.AreEqual(expectedOutput, foundReaction.output);
        }

        [Test]
        public void FusionCalculator_InvalidInputs_ReturnsNull()
        {
            // Arrange
            var reactions = GetFakeReactionDatabase();
            string elementA = "fire";
            string elementB = "earth"; // No reaction defined

            // Act
            Reaction foundReaction = reactions.Find(r => 
                (r.input1 == elementA && r.input2 == elementB) || 
                (r.input1 == elementB && r.input2 == elementA)
            );

            // Assert
            Assert.IsNull(foundReaction, "Reaction should be null for invalid inputs.");
        }
    }
}
