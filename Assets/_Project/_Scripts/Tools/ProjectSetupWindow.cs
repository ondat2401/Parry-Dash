using UnityEditor;
using UnityEngine;
using System.IO;
using OTD.Utils.DebugTools;

public class ProjectSetupWindow : EditorWindow
{
    [MenuItem("Tools/DatLegacy/Project Setup")]
    public static void ShowWindow()
    {
        GetWindow<ProjectSetupWindow>("Project Setup");
    }

    private void OnGUI()
    {
        GUILayout.Label("Project Setup Tool", EditorStyles.boldLabel);

        if (GUILayout.Button("Create Folder Structure"))
        {
            CreateFolders();
        }

        if (GUILayout.Button("Apply Default Settings"))
        {
            ApplySettings();
        }
    }

    private void CreateFolders()
    {
        string[] folders = new string[]
        {
            "Assets/_Project",
            "Assets/_Project/_Configs",

            "Assets/_Project/_Scripts",
            "Assets/_Project/_Scripts/GameConfigs",
            "Assets/_Project/_Scripts/Managers",
            "Assets/_Project/_Scripts/Utils",
            "Assets/_Project/_Scripts/GUI",
            "Assets/_Project/_Scripts/Tools",

            "Assets/_Project/Textures",
            "Assets/_Project/Textures/GUI",
            "Assets/_Project/Textures/Common",

            "Assets/_Project/Prefabs",
            "Assets/_Project/Prefabs/Gameplay",
            "Assets/_Project/Prefabs/GUI",

            "Assets/_Project/Animations",
            "Assets/_Project/Audios",

            "Assets/_Project/Audios/SFX",
            "Assets/_Project/Audios/BGM",
            "Assets/_Project/Fonts"
        };

        foreach (var folder in folders)
        {
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
                SDebug.Log("Created: " + folder);
            }
        }
        AssetDatabase.Refresh();
        MoveThisScriptToTools();
    }

    private void ApplySettings()
    {
        // Example: set default time scale
        Time.timeScale = 1f;

        // Example: set quality to Medium
        QualitySettings.SetQualityLevel(2);

        // Example: set default camera background
        Camera.main.backgroundColor = Color.gray;

        // Naming scheme: GameObject_1
        EditorSettings.gameObjectNamingScheme = EditorSettings.NamingScheme.Underscore;

        SDebug.Log("Default settings applied!");
    }
    private void MoveThisScriptToTools()
    {
        // Find this script file
        string[] guids = AssetDatabase.FindAssets("ProjectSetupWindow t:Script");
        if (guids.Length > 0)
        {
            string scriptPath = AssetDatabase.GUIDToAssetPath(guids[0]);
            string targetPath = "Assets/_Project/_Scripts/Tools/ProjectSetupWindow.cs";

            if (scriptPath != targetPath)
            {
                AssetDatabase.MoveAsset(scriptPath, targetPath);
                SDebug.Log($"Moved ProjectSetupWindow.cs to {targetPath}");
            }
        }
    }
}
