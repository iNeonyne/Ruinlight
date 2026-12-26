using System.Collections.Generic;
using Eclipsia.Data;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Eclipsia.Editor
{
    /// <summary>Editor entry points so no manual scene setup is ever needed.</summary>
    public static class GreyboxEditorTools
    {
        private const string ScenePath = "Assets/Scenes/GreyboxGate1A.unity";

        [MenuItem("Eclipsia/Greybox/Open Gate 1A Scene")]
        public static void OpenGate1AScene()
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        }

        [MenuItem("Eclipsia/Greybox/Validate Gate 1A Level Graph")]
        public static void ValidateGate1A()
        {
            LevelDef level = Gate1ALevel.Build();
            List<string> errors = LevelGraphValidator.Validate(level);
            if (errors.Count == 0)
                Debug.Log("[Gate1A] Level graph validation PASS (" + level.Zones.Count
                          + " zones, " + level.Props.Count + " props).");
            for (int i = 0; i < errors.Count; i++)
                Debug.LogError("[Gate1A] " + errors[i]);
        }
    }
}
