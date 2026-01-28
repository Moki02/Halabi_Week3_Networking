using UnityEngine;
using UnityEditor;
using Fusion;
using System.IO;

namespace Com.MyCompany.MyGame.Editor
{
    [InitializeOnLoad]
    public class FixMissingNetworkTransform
    {
        static FixMissingNetworkTransform()
        {
            EditorApplication.delayCall += CheckAndFixPlayerPrefab;
        }

        private static void CheckAndFixPlayerPrefab()
        {
            // Ensure the path matches your project structure
            string prefabPath = "Assets/Prefab/Player.prefab";
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);

            if (prefab == null)
            {
                // Silent return or warning if strict. 
                // Using warning here since the user specifically wants this script to run.
                // But preventing spam in case they haven't made the folder yet.
                // Debug.LogWarning($"[Fix] Could not find Player prefab at {prefabPath}");
                return;
            }

            if (prefab.GetComponent<NetworkTransform>() == null)
            {
                Debug.Log($"[FixMissingNetworkTransform] NetworkTransform missing on {prefab.name}. Adding it now...");

                prefab.AddComponent<NetworkTransform>();

                EditorUtility.SetDirty(prefab);
                AssetDatabase.SaveAssets();
                
                Debug.Log($"[FixMissingNetworkTransform] Successfully added NetworkTransform to {prefab.name} and saved.");
            }
        }
    }
}
