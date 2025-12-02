using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System.IO;
using OTD.Utils.DebugTools;

public class ResizeTexture : EditorWindow
{
    [SerializeField] List<Texture2D> ListTexture = new List<Texture2D>();
    [SerializeField] List<Texture2D> ListPasteTo = new List<Texture2D>();

    private Texture2D texture2;
    private Editor editor;

    private string scanFolder = "Assets/_Project"; // default scan folder

    [MenuItem("Tools/DatLegacy/Resize Texture")]
    public static void ShowWindow()
    {
        GetWindow(typeof(ResizeTexture));
    }

    private void OnGUI()
{
    GUILayout.Label("Resize Texture", EditorStyles.boldLabel);
    if (!editor) { editor = Editor.CreateEditor(this); }
    if (editor) { editor.OnInspectorGUI(); }

    GUILayout.Space(10);

    GUILayout.Label("Scan Folder: " + scanFolder, EditorStyles.helpBox);
    EditorGUILayout.BeginHorizontal("box");
    GUILayout.FlexibleSpace(); // push content to center

    if (GUILayout.Button("Select Folder To Scan", GUILayout.Height(30), GUILayout.Width(200)))
    {
        string selected = EditorUtility.OpenFolderPanel("Select Folder", "Assets", "");
        if (!string.IsNullOrEmpty(selected))
        {
            // Convert absolute path -> relative path
            if (selected.StartsWith(Application.dataPath))
            {
                scanFolder = "Assets" + selected.Substring(Application.dataPath.Length);
            }
            else
            {
                EditorUtility.DisplayDialog("Invalid Folder", "Please select a folder inside Assets/", "OK");
            }
        }
    }

    if (GUILayout.Button("Find Unoptimized Textures", GUILayout.Height(30), GUILayout.Width(200)))
    {
        FindUnoptimizedTextures();
    }
    GUILayout.FlexibleSpace(); // keep centered
    EditorGUILayout.EndHorizontal();

    EditorGUILayout.BeginHorizontal("box");
    GUILayout.FlexibleSpace(); // push content to center
    if (GUILayout.Button("Clear", GUILayout.Height(30), GUILayout.Width(200)))
    {
        Clear();
    }

    if (GUILayout.Button("Clear Backup Textures", GUILayout.Height(30), GUILayout.Width(200)))
    {
        ClearBackupTextures();
    }
    GUILayout.FlexibleSpace(); // keep centered
    EditorGUILayout.EndHorizontal();

    EditorGUILayout.BeginVertical("box");
    if (GUILayout.Button("Create Texture", GUILayout.Height(30)))
    {
        CreateTexture();
    }
    GUI.color = Color.white;
    EditorGUILayout.EndVertical();
}

private void ClearBackupTextures()
{
    string backupFolder = "Assets/BackupTexture";
    if (Directory.Exists(backupFolder))
    {
        string[] files = Directory.GetFiles(backupFolder);
        foreach (string file in files)
        {
            if (!file.EndsWith(".meta"))
                File.Delete(file);
        }

        AssetDatabase.Refresh();
        SDebug.Log("Cleared all backup textures in: " + backupFolder);
    }
    else
    {
        SDebug.LogWarning("Backup folder does not exist: " + backupFolder);
    }
}


    private void OnInspectorUpdate()
    {
        Repaint();
    }

    private void FindUnoptimizedTextures()
    {
        ListTexture.Clear();
        string[] guids = AssetDatabase.FindAssets("t:Texture2D", new[] { scanFolder });

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null && (importer.npotScale != TextureImporterNPOTScale.None || !importer.crunchedCompression))
            {
                Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
                if (tex != null)
                    ListTexture.Add(tex);
            }
        }

        SDebug.Log("Found " + ListTexture.Count + " textures need resize/compression in " + scanFolder);
    }

    private void CreateTexture()
    {
        foreach (Texture2D texture in ListTexture)
        {
            string path = AssetDatabase.GetAssetPath(texture);
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;

            if (importer != null)
            {
                if (importer.isReadable == false)
                {
                    importer.isReadable = true;
                    AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                }

                int width = texture.width;
                int height = texture.height;

                while (width % 4 != 0) width++;
                while (height % 4 != 0) height++;

                texture2 = new Texture2D(width, height, TextureFormat.ARGB32, false);
                DrawNewOne(texture, texture2);

                // Backup original
                string backupFolder = "Assets/BackupTexture";
                if (!Directory.Exists(backupFolder))
                    Directory.CreateDirectory(backupFolder);

                string backupPath = Path.Combine(backupFolder, Path.GetFileName(path));
                AssetDatabase.CopyAsset(path, backupPath);

                // Overwrite original
                File.WriteAllBytes(path, texture2.EncodeToPNG());

                // Apply crunch compression
                importer.textureType = TextureImporterType.Sprite;
                importer.textureCompression = TextureImporterCompression.Compressed;
                importer.crunchedCompression = true;
                importer.compressionQuality = 100;
                importer.SaveAndReimport();
            }
        }

        AssetDatabase.Refresh();
    }

    private void DrawNewOne(Texture2D texture1, Texture2D texture2)
    {
        Color32[] color1 = texture1.GetPixels32();
        Color32[] color2 = texture2.GetPixels32();
        Color32 colorX = new Color32(0, 0, 0, 0); // transparent pixel

        int rowIndext = 0;
        int rowCount = 1;
        int diff = texture2.width - texture1.width;

        for (int i = 0; i < color2.Length; i++)
        {
            if (i - diff * rowIndext < texture1.width * rowCount)
            {
                if (i - diff * rowIndext < color1.Length)
                    color2[i] = color1[i - diff * rowIndext];
                else
                    color2[i] = colorX;
            }
            else
            {
                if (i < texture2.width * rowCount)
                    color2[i] = colorX;
            }

            if ((i + 1) % texture2.width == 0 && i > 0)
            {
                rowIndext++;
                rowCount++;
            }
        }

        texture2.SetPixels32(color2);
        texture2.Apply();
    }

    public void Clear()
    {
        ListTexture.Clear();
        ListPasteTo.Clear();
    }
}
