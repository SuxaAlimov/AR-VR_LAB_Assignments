using UnityEditor;
using UnityEngine;

internal sealed class Lab2CratePrefabImport : AssetPostprocessor
{
    private const string ModelPath = "Assets/Models/Lab2Crate.fbx";
    private const string PrefabPath = "Assets/Prefabs/Lab2Crate.prefab";

    private static void OnPostprocessAllAssets(
        string[] importedAssets, string[] deletedAssets,
        string[] movedAssets, string[] movedFromAssetPaths, bool didDomainReload)
    {
        if (!didDomainReload &&
            System.Array.IndexOf(importedAssets, ModelPath) < 0 &&
            System.Array.IndexOf(importedAssets, PrefabPath) < 0)
        {
            return;
        }

        EditorApplication.delayCall -= AssignImportedMesh;
        EditorApplication.delayCall += AssignImportedMesh;
    }

    private static void AssignImportedMesh()
    {
        var model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
        if (model == null || prefab == null ||
            !prefab.TryGetComponent<MeshFilter>(out var prefabFilter))
        {
            return;
        }

        var modelFilter = model.GetComponentInChildren<MeshFilter>(true);
        if (modelFilter == null || modelFilter.sharedMesh == null ||
            prefabFilter.sharedMesh == modelFilter.sharedMesh)
        {
            return;
        }

        var contents = PrefabUtility.LoadPrefabContents(PrefabPath);
        try
        {
            contents.GetComponent<MeshFilter>().sharedMesh = modelFilter.sharedMesh;
            PrefabUtility.SaveAsPrefabAsset(contents, PrefabPath);
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(contents);
        }
    }
}
