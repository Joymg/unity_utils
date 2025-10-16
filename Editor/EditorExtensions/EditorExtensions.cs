using UnityEditor;
using UnityEngine;

namespace joymg.UnityUtils.Editor
{
    public static class EditorExtensions
    {
        /// <summary>
        /// Pings and selects the specified asset in the Unity Editor.
        /// </summary>
        /// <param name="asset">The asset to ping and select.</param>
        public static void PingAndSelect(this Object asset) {
            Selection.activeObject = asset;
            EditorGUIUtility.PingObject(asset);
        }
    }
}