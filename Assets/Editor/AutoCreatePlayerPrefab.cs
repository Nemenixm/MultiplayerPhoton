#if UNITY_EDITOR
using System.IO;
using ReactorDuo;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Creates a real editable Resources/Player.prefab on first import.
/// The offline game also has a fallback if Unity hasn't generated it yet.
/// </summary>
[InitializeOnLoad]
public static class AutoCreatePlayerPrefab
{
    private const string PathToPrefab = "Assets/Resources/Player.prefab";

    static AutoCreatePlayerPrefab()
    {
        EditorApplication.delayCall += EnsurePrefab;
    }

    [MenuItem("Reactor Duo/Crear prefab Player para Photon (si falta)")]
    public static void EnsurePrefab()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;
        if (AssetDatabase.LoadAssetAtPath<GameObject>(PathToPrefab) != null) return;
        if (!Directory.Exists("Assets/Resources")) Directory.CreateDirectory("Assets/Resources");

        GameObject prefabObject = new GameObject("Player");
        Rigidbody2D rb = prefabObject.AddComponent<Rigidbody2D>();
        rb.gravityScale = 2.8f;
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        BoxCollider2D box = prefabObject.AddComponent<BoxCollider2D>();
        box.size = new Vector2(0.68f, 1.06f);
        prefabObject.AddComponent<PlayerCharacter>();

        PrefabUtility.SaveAsPrefabAsset(prefabObject, PathToPrefab);
        Object.DestroyImmediate(prefabObject);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("[Reactor Duo] Player.prefab creado. Para Photon: agrega PhotonView y sincronizacion de Transform.");
    }
}
#endif
