using System;
using UnityEditor;
using UnityEngine;

// Editor tooling for FXSettings
[CustomEditor(typeof(FXSettings))]
public class FXSettingsEditor : Editor
{
    private const string AssetPath = "Assets/Resources/" + FXSettings.ResourcePath + ".asset";
    //
    private static readonly string[] DefaultHitClipPaths;

    [InitializeOnLoadMethod]
    private static void EnsureAssetOnLoad()
    {
        EditorApplication.delayCall += () => GetOrCreateAsset();
    }

    private static FXSettings GetOrCreateAsset()
    {
        FXSettings asset = AssetDatabase.LoadAssetAtPath<FXSettings>(AssetPath);
        if (asset == null)
        {
            if (!AssetDatabase.IsValidFolder("Assets/Resources"))
            {
                AssetDatabase.CreateFolder("Assets", "Resources");
            }
            asset = CreateInstance<FXSettings>();
            AssetDatabase.CreateAsset(asset, AssetPath);
            AssetDatabase.SaveAssets();
            Debug.Log("Created " + AssetPath);
        }

        if (asset.hitSound.clips == null || asset.hitSound.clips.Length == 0) {
            var clips = new System.Collections.Generic.List<AudioClip>();
            foreach (string path in DefaultHitClipPaths) {
                AudioClip clip = AssetDatabase.LoadAssetAtPath<AudioClip>(path);
                if (clip != null) clips.Add(clip);
            }
            if (clips.Count > 0)
            {
                asset.hitSound.clips = clips.ToArray();
                EditorUtility.SetDirty(asset);
                AssetDatabase.SaveAssets();
            }
        }
        FXParticlePrefabs.EnsureDefaults(asset);
        return asset;
    }

    [MenuItem("Tools/FX/Select FX Settings")]
    private static void SelectSettings()
    {
        Selection.activeObject = GetOrCreateAsset();
        EditorGUIUtility.PingObject(Selection.activeObject);
    }

    public override void OnInspectorGUI()
    {
        FXSettings s = (FXSettings)target;

        if (!s.masterEnabled)
        {
            EditorGUILayout.HelpBox("All FX are disabled (Master Enabled is off).", MessageType.Warning);
        }

        DrawDefaultInspector();

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Test", EditorStyles.boldLabel);
        if (!Application.isPlaying)
        {
            EditorGUILayout.HelpBox("Enter Play mode to fire events from here. Changes made during Play mode are kept.", MessageType.Info);
            return;
        }

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        EditorGUILayout.BeginHorizontal();

        int i = 0;
        foreach (FXEvent e in Enum.GetValues(typeof(FXEvent)))
        {
            if (GUILayout.Button(e.ToString())) FX.Play(e, player, UnityEngine.Random.insideUnitCircle.normalized);
            if (++i % 3 == 0) { EditorGUILayout.EndHorizontal(); EditorGUILayout.BeginHorizontal(); }
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.LabelField("Current trauma", ScreenShake.Trauma.ToString("0.00"));
        Repaint();
    }
}
