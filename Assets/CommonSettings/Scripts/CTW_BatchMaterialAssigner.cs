using UnityEngine;
using UnityEditor;

public class CTW_BatchMaterialAssigner : EditorWindow
{
    public Material singleTargetMaterial;
    public DefaultAsset targetPrefabFolder;

    [MenuItem("Tools/ApplyShaderAll/Batch Assign Material To Folder")]
    public static void ShowWindow()
    {
        CTW_BatchMaterialAssigner window = GetWindow<CTW_BatchMaterialAssigner>("Batch Material");
        window.minSize = new Vector2(400, 250);
    }

    private void OnGUI()
    {
        GUILayout.Space(10);
        EditorGUILayout.LabelField("MODE: BATCH ASSIGN SINGLE MATERIAL", EditorStyles.boldLabel);
        EditorGUILayout.HelpBox("Assign ONE specific material to ALL Prefabs within a target folder. Ideal for applying a shared atlas texture to a full prop set.", MessageType.Info);

        GUILayout.Space(10);
        singleTargetMaterial = (Material)EditorGUILayout.ObjectField("Target Material", singleTargetMaterial, typeof(Material), false);
        targetPrefabFolder = (DefaultAsset)EditorGUILayout.ObjectField("Target Prefab Folder", targetPrefabFolder, typeof(DefaultAsset), false);

        GUILayout.Space(20);
        if (GUILayout.Button("Execute: Assign Single Material", GUILayout.Height(40)))
        {
            ExecuteAssignSingleMaterialToFolder();
        }
    }

    private void ExecuteAssignSingleMaterialToFolder()
    {
        if (singleTargetMaterial == null || targetPrefabFolder == null)
        {
            EditorUtility.DisplayDialog("Missing Input", "Please assign both a Target Material and a Target Prefab Folder.", "OK");
            return;
        }

        string folderPath = AssetDatabase.GetAssetPath(targetPrefabFolder);
        string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { folderPath });

        if (prefabGuids.Length == 0)
        {
            EditorUtility.DisplayDialog("No Prefabs Found", "No Prefabs were found in the specified target folder.", "OK");
            return;
        }

        int successCount = 0;

        foreach (string guid in prefabGuids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);

            // Mở rãnh Prefab để chỉnh sửa sâu bên trong
            GameObject root = PrefabUtility.LoadPrefabContents(assetPath);
            bool modified = false;

            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            foreach (Renderer ren in renderers)
            {
                Material[] newMats = new Material[ren.sharedMaterials.Length];
                for (int i = 0; i < newMats.Length; i++)
                {
                    newMats[i] = singleTargetMaterial;
                }
                ren.sharedMaterials = newMats;
                modified = true;
            }

            if (modified)
            {
                // Lưu lại và đóng Prefab
                PrefabUtility.SaveAsPrefabAsset(root, assetPath);
                successCount++;
            }
            PrefabUtility.UnloadPrefabContents(root);
        }

        AssetDatabase.Refresh();
        EditorUtility.DisplayDialog("Process Complete", $"Successfully assigned '{singleTargetMaterial.name}' to {successCount} prefabs.", "OK");
    }
}