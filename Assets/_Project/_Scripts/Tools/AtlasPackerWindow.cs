using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using OTD.Utils.DebugTools;
// Place this file in an Editor folder (e.g. Assets/Editor/AtlasPackerWindow.cs)
// Usage: Window -> Atlas Packer
public class AtlasPackerWindow : EditorWindow
{
    private List<Texture2D> textures = new List<Texture2D>();
    private Vector2 scrollPos;
    private int padding = 2;
    private int maxSize = 2048;
    private string atlasName = "texture_atlas";
    private string saveFolder = "Assets";

    [MenuItem("Tools/DatLegacy/Atlas Packer")]
    public static void ShowWindow()
    {
        AtlasPackerWindow w = GetWindow<AtlasPackerWindow>("Atlas Packer");
        w.minSize = new Vector2(350, 200);
    }

    void OnGUI()
    {
        EditorGUILayout.LabelField("Texture Atlas Packer", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        EditorGUILayout.BeginHorizontal();
        atlasName = EditorGUILayout.TextField("Atlas filename:", atlasName);
        if (GUILayout.Button("Choose Folder", GUILayout.MaxWidth(120)))
        {
            string path = EditorUtility.OpenFolderPanel("Select save folder", Application.dataPath, "");
            if (!string.IsNullOrEmpty(path))
            {
                if (path.StartsWith(Application.dataPath))
                    saveFolder = "Assets" + path.Substring(Application.dataPath.Length);
                else
                    EditorUtility.DisplayDialog("Invalid folder", "Please choose a subfolder inside this project's Assets folder.", "OK");
            }
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.LabelField("Save to: " + saveFolder);

        padding = EditorGUILayout.IntField("Padding (px)", padding);
        maxSize = EditorGUILayout.IntField("Max Atlas Size", maxSize);

        EditorGUILayout.Space();

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Add Selected Textures"))
        {
            AddSelectionTextures();
        }
        if (GUILayout.Button("Clear List"))
        {
            textures.Clear();
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space();

        // list of textures
        EditorGUILayout.LabelField("Textures to pack:");
        scrollPos = EditorGUILayout.BeginScrollView(scrollPos, GUILayout.Height(160));
        for (int i = 0; i < textures.Count; i++)
        {
            EditorGUILayout.BeginHorizontal();
            textures[i] = (Texture2D)EditorGUILayout.ObjectField(textures[i], typeof(Texture2D), false);
            if (GUILayout.Button("-") )
            {
                textures.RemoveAt(i);
                i--; continue;
            }
            EditorGUILayout.EndHorizontal();
        }
        EditorGUILayout.EndScrollView();

        EditorGUILayout.Space();

        if (GUILayout.Button("Pack Atlas"))
        {
            if (textures.Count == 0)
            {
                EditorUtility.DisplayDialog("No textures", "Please add at least one texture to pack.", "OK");
            }
            else
            {
                PackAndSaveAtlas();
            }
        }

        EditorGUILayout.Space();
        EditorGUILayout.HelpBox("Notes: Textures will be read via GPU copy so source textures don't need to be readable. Resulting atlas is saved as a PNG inside the selected Assets folder and reimported as multiple sprites named after the source textures.", MessageType.Info);
    }

    void AddSelectionTextures()
    {
        Object[] sel = Selection.GetFiltered(typeof(Texture2D), SelectionMode.Assets);
        int added = 0;
        foreach (Object o in sel)
        {
            Texture2D t = o as Texture2D;
            if (t != null && !textures.Contains(t))
            {
                textures.Add(t);
                added++;
            }
        }
        if (added == 0)
            EditorUtility.DisplayDialog("No textures found", "Select textures in the Project window then click 'Add Selected Textures'.", "OK");
    }

    void PackAndSaveAtlas()
    {
        try
        {
            // Make readable copies (via RenderTexture) to avoid 'isReadable' issues
            Texture2D[] copies = new Texture2D[textures.Count];
            for (int i = 0; i < textures.Count; i++)
            {
                if (textures[i] == null)
                {
                    EditorUtility.DisplayDialog("Null texture", "One of the textures in the list is null. Remove it.", "OK");
                    return;
                }
                copies[i] = MakeTextureReadableCopy(textures[i]);
            }

            // Create atlas using PackTextures on a temporary texture
            Texture2D atlas = new Texture2D(2, 2, TextureFormat.RGBA32, false);
            Rect[] rects = atlas.PackTextures(copies, padding, maxSize);

            // Encode PNG
            byte[] png = atlas.EncodeToPNG();

            // Save
            string path = saveFolder.TrimEnd('/') + "/" + atlasName + ".png";
            System.IO.File.WriteAllBytes(path, png);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

            // Reimported texture path relative to Assets
            string assetPath = path;

            // Set importer to Sprite Multiple and set sprite meta data
            TextureImporter ti = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (ti == null)
            {
                SDebug.LogError("Failed to get TextureImporter for " + assetPath);
                AssetDatabase.Refresh();
                return;
            }

            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Multiple;

            // Need to know atlas size - force a synchronous load
            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport | ImportAssetOptions.ForceUpdate);
            Texture2D atlasLoaded = AssetDatabase.LoadAssetAtPath<Texture2D>(assetPath);
            int atlasW = atlasLoaded.width;
            int atlasH = atlasLoaded.height;

            SpriteMetaData[] metas = new SpriteMetaData[rects.Length];
            for (int i = 0; i < rects.Length; i++)
            {
                Rect r = rects[i];
                int x = Mathf.RoundToInt(r.x * atlasW);
                int y = Mathf.RoundToInt(r.y * atlasH);
                int w = Mathf.RoundToInt(r.width * atlasW);
                int h = Mathf.RoundToInt(r.height * atlasH);

                y = atlasH - y - h;

                SpriteMetaData meta = new SpriteMetaData();
                meta.name = textures[i].name;
                meta.rect = new Rect(x, y, w, h);
                meta.pivot = new Vector2(0.5f, 0.5f);
                meta.alignment = (int)SpriteAlignment.Center;
                metas[i] = meta;
            }

            ti.spritesheet = metas;
            ti.SaveAndReimport();

            AssetDatabase.Refresh();

            EditorUtility.DisplayDialog("Atlas Created", "Atlas saved to: " + assetPath + "\nSprites: " + metas.Length, "OK");
        }
        catch (System.Exception ex)
        {
            Debug.LogException(ex);
            EditorUtility.DisplayDialog("Error", "An error occurred during atlas packing: " + ex.Message, "OK");
        }
    }

    Texture2D MakeTextureReadableCopy(Texture2D src)
    {
        int w = src.width;
        int h = src.height;
        RenderTexture rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.Default, RenderTextureReadWrite.Linear);
        Graphics.Blit(src, rt);
        RenderTexture prev = RenderTexture.active;
        RenderTexture.active = rt;
        Texture2D readable = new Texture2D(w, h, TextureFormat.RGBA32, false);
        readable.ReadPixels(new Rect(0, 0, w, h), 0, 0);
        readable.Apply();
        RenderTexture.active = prev;
        RenderTexture.ReleaseTemporary(rt);
        return readable;
    }
}
