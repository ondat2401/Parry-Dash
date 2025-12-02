using UnityEditor;
using UnityEngine;
using System.IO;
using System.Linq;
using OTD.Managers;

public class DatNameGenerator : EditorWindow
{
    [MenuItem("Tools/DatLegacy/Name Generators")]
    public static void ShowWindow()
    {
        GetWindow<DatNameGenerator>("Name Generators");
    }

    private Vector2 scroll;

    private void OnGUI()
    {
        GUILayout.Label("Name Generators", EditorStyles.boldLabel);
        GUILayout.Space(10);

        scroll = GUILayout.BeginScrollView(scroll);

        if (GUILayout.Button("Generate GUIName", GUILayout.Height(30)))
            GenerateGUIName();

        if (GUILayout.Button("Generate AudioName", GUILayout.Height(30)))
            GenerateAudioName();

        if (GUILayout.Button("Generate PoolObjectName", GUILayout.Height(30)))
            GeneratePoolName();

        GUILayout.EndScrollView();
    }

    // ------------------------------------------------------------
    // 1. GUIName Generator
    private void GenerateGUIName()
    {
        var guiTypes = typeof(GUIBase).Assembly.GetTypes()
            .Where(t => t.IsSubclassOf(typeof(GUIBase)) && !t.IsAbstract)
            .ToList();

        string folder = "Assets/_Project/NameTemp";
        string path = Path.Combine(folder, "GUIName.cs");

        if (!Directory.Exists(folder))
            Directory.CreateDirectory(folder);

        using (StreamWriter writer = new(path, false))
        {
            writer.WriteLine("// AUTO-GENERATED FILE. DO NOT EDIT MANUALLY!");
            writer.WriteLine("public static class GUIName");
            writer.WriteLine("{");
            foreach (var type in guiTypes)
                writer.WriteLine($"    public const string {type.Name} = \"{type.Name}\";");
            writer.WriteLine("}");
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"✅ GUIName.cs generated at {path}");
    }

    // ------------------------------------------------------------
    // 2. AudioName Generator
    private void GenerateAudioName()
    {
        string searchFolder = "Assets/_Project/Audios";
        string saveFolder =  "Assets/_Project/NameTemp";
        string savePath = Path.Combine(saveFolder, "AudioName.cs");

        if (!Directory.Exists(saveFolder))
            Directory.CreateDirectory(saveFolder);

        string[] guids = AssetDatabase.FindAssets("t:AudioClip", new[] { searchFolder });
        var clipNames = guids
            .Select(AssetDatabase.GUIDToAssetPath)
            .Select(Path.GetFileNameWithoutExtension)
            .Distinct()
            .ToList();

        using (StreamWriter writer = new(savePath, false))
        {
            writer.WriteLine("// AUTO-GENERATED FILE. DO NOT EDIT MANUALLY!");
            writer.WriteLine("public static class AudioName");
            writer.WriteLine("{");
            foreach (var name in clipNames)
            {
                string constName = MakeValidIdentifier(name);
                writer.WriteLine($"    public const string {constName} = \"{name}\";");
            }
            writer.WriteLine("}");
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"✅ AudioName.cs generated at {savePath}");
    }

    // ------------------------------------------------------------
    // 3. PoolName Generator (Tạo từ prefab trong thư mục)
   private static void GeneratePoolName()
    {
        string searchFolder = "Assets/_Project/Prefabs";
        string saveFolder =  "Assets/_Project/NameTemp";
        string savePath = Path.Combine(saveFolder, "PoolName.cs");

        if (!Directory.Exists(saveFolder))
            Directory.CreateDirectory(saveFolder);

        string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { searchFolder });

        var prefabClassNames = guids
            .Select(AssetDatabase.GUIDToAssetPath)
            .Select(path => AssetDatabase.LoadAssetAtPath<GameObject>(path))
            .Where(prefab => prefab != null)
            .Select(prefab =>
            {
                var poolingObj = prefab.GetComponent<PoolingObject>();
                return poolingObj != null ? poolingObj.GetType().Name : null;
            })
            .Where(name => !string.IsNullOrEmpty(name))
            .Distinct()
            .ToList();

        using (StreamWriter writer = new(savePath, false))
        {
            writer.WriteLine("// AUTO-GENERATED FILE. DO NOT EDIT MANUALLY!");
            writer.WriteLine("public static class PoolName");
            writer.WriteLine("{");
            foreach (var className in prefabClassNames)
            {
                string constName = MakeValidIdentifier(className);
                writer.WriteLine($"    public const string {constName} = \"{className}\";");
            }
            writer.WriteLine("}");
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"✅ PoolName.cs generated at {savePath}");
    }

    // ------------------------------------------------------------
    private static string MakeValidIdentifier(string name)
    {
        string valid = new string(name.Select(c => char.IsLetterOrDigit(c) ? c : '_').ToArray());
        if (char.IsDigit(valid[0])) valid = "_" + valid;
        return valid;
    }
}
