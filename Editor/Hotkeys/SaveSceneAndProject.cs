using UnityEditor;
using UnityEngine;

namespace joymg.UnityUtils.Editor.Hotkeys
{
    public static class SaveSceneAndProject
    {
        [MenuItem("File/Save Scene And Project %#&s")]
        public static void MethodSaveSceneAndProject()
        {
            EditorApplication.ExecuteMenuItem("File/Save");
            EditorApplication.ExecuteMenuItem("File/Save Project");
            Debug.Log($"Saved scene and project");
        }
    }
}

