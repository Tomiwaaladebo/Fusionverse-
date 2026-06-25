using UnityEngine;
using UnityEditor;
using System.IO;

namespace Fusionverse.EditorTools
{
    public class FusionDebuggerWindow : EditorWindow
    {
        private string inputA = "fire";
        private string inputB = "water";
        private string resultText = "";

        [MenuItem("Fusionverse/Fusion Debugger")]
        public static void ShowWindow()
        {
            GetWindow<FusionDebuggerWindow>("Fusion Debugger");
        }

        private void OnGUI()
        {
            GUILayout.Label("Test Fusion Reactions", EditorStyles.boldLabel);
            
            inputA = EditorGUILayout.TextField("Input A", inputA);
            inputB = EditorGUILayout.TextField("Input B", inputB);

            if (GUILayout.Button("Test Fusion"))
            {
                TestFusion();
            }

            GUILayout.Space(20);
            if (!string.IsNullOrEmpty(resultText))
            {
                GUILayout.Label($"Result: {resultText}", EditorStyles.largeLabel);
            }
        }

        private void TestFusion()
        {
            string path = Path.Combine(Application.dataPath, "Resources/Data/Reactions.json");
            
            if (!File.Exists(path))
            {
                resultText = "Error: Reactions.json not found.";
                return;
            }

            string json = File.ReadAllText(path);
            
            // Because Unity's JsonUtility cannot directly parse arrays without a wrapper,
            // we will simulate finding the result with a basic string search for this debug stub.
            // A more robust solution would involve deserializing the full Reactions schema.
            
            if (json.Contains($"\"inputA\": \"{inputA}\"") && json.Contains($"\"inputB\": \"{inputB}\""))
            {
                resultText = "FUSION SUCCESS (Found in JSON)";
            }
            else
            {
                resultText = "NO REACTION";
            }
        }
    }
}
