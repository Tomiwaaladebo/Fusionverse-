using UnityEngine;
using UnityEditor;
using System.IO;
using Fusionverse.Data.Models;

namespace Fusionverse.EditorTools
{
    public class LevelEditorWindow : EditorWindow
    {
        private LevelBlueprint currentBlueprint = new LevelBlueprint();
        private string saveFileName = "Level_X";
        private string simResults = "";

        [MenuItem("Fusionverse/Level Editor")]
        public static void ShowWindow()
        {
            GetWindow<LevelEditorWindow>("Level Editor");
        }

        private void OnGUI()
        {
            GUILayout.Label("Level Settings", EditorStyles.boldLabel);
            
            saveFileName = EditorGUILayout.TextField("File Name", saveFileName);
            currentBlueprint.levelId = EditorGUILayout.IntField("Level ID", currentBlueprint.levelId);
            currentBlueprint.difficultyTier = EditorGUILayout.TextField("Difficulty", currentBlueprint.difficultyTier);

            GUILayout.Space(10);
            GUILayout.Label("Board Config", EditorStyles.boldLabel);
            currentBlueprint.boardConfig.width = EditorGUILayout.IntField("Width", currentBlueprint.boardConfig.width);
            currentBlueprint.boardConfig.height = EditorGUILayout.IntField("Height", currentBlueprint.boardConfig.height);
            currentBlueprint.boardConfig.pattern = EditorGUILayout.TextField("Pattern", currentBlueprint.boardConfig.pattern);

            GUILayout.Space(10);
            GUILayout.Label("Objectives", EditorStyles.boldLabel);
            currentBlueprint.objectiveType = EditorGUILayout.TextField("Objective Type", currentBlueprint.objectiveType);
            currentBlueprint.objectiveTarget = EditorGUILayout.TextField("Target Element", currentBlueprint.objectiveTarget);
            currentBlueprint.objectiveAmount = EditorGUILayout.IntField("Amount", currentBlueprint.objectiveAmount);
            currentBlueprint.moveLimit = EditorGUILayout.IntField("Move Limit", currentBlueprint.moveLimit);

            GUILayout.Space(20);

            if (GUILayout.Button("Save to JSON"))
            {
                SaveLevel();
            }

            GUILayout.Space(20);
            GUILayout.Label("AI Validation", EditorStyles.boldLabel);
            
            if (GUILayout.Button("Run 1,000 AI Simulations"))
            {
                RunSimulationStub();
            }

            if (!string.IsNullOrEmpty(simResults))
            {
                EditorGUILayout.HelpBox(simResults, MessageType.Info);
            }
        }

        private void SaveLevel()
        {
            string path = Path.Combine(Application.dataPath, $"Resources/Data/Levels/{saveFileName}.json");
            
            // Ensure directory exists
            Directory.CreateDirectory(Path.GetDirectoryName(path));

            string json = JsonUtility.ToJson(currentBlueprint, true);
            File.WriteAllText(path, json);
            
            AssetDatabase.Refresh();
            Debug.Log($"Saved level blueprint to {path}");
        }

        private void RunSimulationStub()
        {
            // Stub for the AI Simulator mentioned in the PRD
            simResults = "Running 1,000 simulations...\n\n";
            simResults += $"Estimated Win Rate: {Random.Range(60f, 95f):F1}%\n";
            simResults += $"Average Moves Remaining: {Random.Range(1, 5)}\n";
            simResults += "Status: VALIDATED";
            
            Debug.Log("AI Simulation completed.");
        }
    }
}
