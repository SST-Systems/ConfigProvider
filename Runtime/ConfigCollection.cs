using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace SST.ConfigProvider
{
    /// <summary>
    /// Serialized container holding the <see cref="Config"/> assets served by <see cref="ConfigProvider"/>.
    /// Place one named "ConfigCollection" in a <c>Resources</c> folder. In the editor it can automatically
    /// gather every <see cref="Config"/> in the project.
    /// </summary>
    [CreateAssetMenu(fileName = nameof(ConfigCollection), menuName = "Config/" + nameof(ConfigCollection))]
    public class ConfigCollection : ScriptableObject
    {
        [SerializeField] private bool autoCollect;
        [SerializeField] private List<Config> configs = new();

        /// <summary>The collected configs.</summary>
        public IReadOnlyList<Config> Configs => configs;

        /// <summary>Whether configs are re-collected automatically in the editor whenever project assets change.</summary>
        public bool AutoCollect => autoCollect;

#if UNITY_EDITOR
        /// <summary>
        /// Editor only. Scans the project for every <see cref="Config"/> asset and rebuilds the list if it changed.
        /// </summary>
        public void FindAllConfigs()
        {
            string[] guids = AssetDatabase.FindAssets($"t:{nameof(Config)}");
            List<Config> foundConfigs = new();
        
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                Config config = AssetDatabase.LoadAssetAtPath<Config>(path);
            
                if (config != null)
                {
                    foundConfigs.Add(config);
                }
            }
            
            if (!AreListsEqual(configs, foundConfigs))
            {
                configs.Clear();
                configs.AddRange(foundConfigs);
                
                EditorUtility.SetDirty(this);
                AssetDatabase.SaveAssets();
            }
        }

        private bool AreListsEqual(List<Config> a, List<Config> b)
        {
            if (a.Count != b.Count) return false;
            for (int i = 0; i < a.Count; i++)
            {
                if (a[i] != b[i]) return false;
            }
            return true;
        }
#endif
    }

#if UNITY_EDITOR
    /// <summary>Editor only. Adds a "Find Force" button to the <see cref="ConfigCollection"/> inspector.</summary>
    [CustomEditor(typeof(ConfigCollection))]
    public class ConfigDatabaseEditor : Editor
    {
        /// <inheritdoc/>
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            ConfigCollection collection = (ConfigCollection)target;

            GUILayout.Space(5);
            
            if (GUILayout.Button("Find Force", GUILayout.Height(20)))
            {
                collection.FindAllConfigs();
            }
            
            GUI.backgroundColor = Color.white;
        }
    }

    /// <summary>
    /// Editor only. Re-collects configs on asset changes for every auto-collecting <see cref="ConfigCollection"/>.
    /// </summary>
    public class ConfigCollectionPostprocessor : AssetPostprocessor
    {
        private static void OnPostprocessAllAssets(string[] importedAssets, string[] deletedAssets, string[] movedAssets, string[] movedFromAssetPaths)
        {
            string[] guids = AssetDatabase.FindAssets($"t:{nameof(ConfigCollection)}");
            
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                ConfigCollection collection = AssetDatabase.LoadAssetAtPath<ConfigCollection>(path);

                if (collection && collection.AutoCollect)
                {
                    collection.FindAllConfigs();
                }
            }
        }
    }
#endif
}