#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.ProBuilder;

/// <summary>
/// Editor-only utility: uses ProBuilder to build the arena geometry,
/// then saves it as a prefab so it can be instantiated at runtime.
/// Run via: Unity menu  "Tools > Build Arena Prefab"
/// After building, drag the generated prefab into the GameSceneBootstrap slot.
/// </summary>
public class ArenaBuilder : EditorWindow
{
    [MenuItem("Tools/Build Arena Prefab")]
    public static void BuildArenaPrefab()
    {
        const float arenaWidth   = 44f;
        const float arenaDepth   = 36f;
        const float wallHeight   = 22f;
        const float wallThickness = 2f;

        // ── Create root ──────────────────────────────
        var arenaGo = new GameObject("Arena_Built");
        Undo.RegisterCreatedObjectUndo(arenaGo, "Build Arena Prefab");

        float cx     = arenaWidth * 0.5f;
        float cz     = arenaDepth * 0.5f;
        float yCenter = wallHeight * 0.5f;

        // ── Floor ───────────────────────────────────
        var floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
        floor.name = "Floor";
        floor.transform.SetParent(arenaGo.transform);
        floor.transform.position = new Vector3(cx, 0f, cz);
        floor.transform.localScale = new Vector3(arenaWidth / 10f, 1f, arenaDepth / 10f);
        FloorMaterial(floor);

        // ── Perimeter Walls ──────────────────────────
        Color wallColor = new Color(0.88f, 0.88f, 0.92f);
        BuildWall("Wall_North", new Vector3(cx, yCenter, arenaDepth + wallThickness * 0.5f),
            new Vector3(arenaWidth + wallThickness * 2f, wallHeight, wallThickness), wallColor, arenaGo.transform);
        BuildWall("Wall_South", new Vector3(cx, yCenter, -wallThickness * 0.5f),
            new Vector3(arenaWidth + wallThickness * 2f, wallHeight, wallThickness), wallColor, arenaGo.transform);
        BuildWall("Wall_East", new Vector3(arenaWidth + wallThickness * 0.5f, yCenter, cz),
            new Vector3(wallThickness, wallHeight, arenaDepth + wallThickness * 2f), wallColor, arenaGo.transform);
        BuildWall("Wall_West", new Vector3(-wallThickness * 0.5f, yCenter, cz),
            new Vector3(wallThickness, wallHeight, arenaDepth + wallThickness * 2f), wallColor, arenaGo.transform);

        // ── Obstacles ────────────────────────────────
        Vector3[] obstacleCenters = {
            new Vector3(14f, 1.5f, 10f),
            new Vector3(22f, 1.5f,  8f),
            new Vector3(30f, 1.5f, 14f),
            new Vector3(18f, 1.5f, 22f),
            new Vector3(28f, 1.5f, 24f),
            new Vector3(35f, 1.5f, 12f),
        };
        foreach (var c in obstacleCenters)
            BuildWall("Obstacle", c, new Vector3(3.2f, 3f, 3.2f), Color.white, arenaGo.transform);

        // ── Save prefab ─────────────────────────────
        string prefabPath = "Assets/Prefabs/Arena_Prebuilt.prefab";
        var dir = System.IO.Path.GetDirectoryName(prefabPath);
        if (!System.IO.Directory.Exists(dir))
            System.IO.Directory.CreateDirectory(dir);

        var prefab = PrefabUtility.SaveAsPrefabAsset(arenaGo, prefabPath);
        DestroyImmediate(arenaGo);

        if (prefab != null)
            Debug.Log($"[ArenaBuilder] Arena prefab saved to: {prefabPath}");
        else
            Debug.LogError("[ArenaBuilder] Failed to save prefab. Make sure Assets/Prefabs folder exists.");
    }

    static void BuildWall(string name, Vector3 position, Vector3 scale, Color color, Transform parent)
    {
        // ProBuilder 5.x: use ShapeGenerator (the old static class "ProBuilder" no longer exists)
        var mesh = ShapeGenerator.CreateShape(ShapeType.Cube, PivotLocation.Center);
        mesh.gameObject.name = name;
        mesh.transform.SetParent(parent);
        mesh.transform.position = position;
        mesh.transform.localScale = scale;

        var cols = mesh.GetColors();
        for (int i = 0; i < cols.Length; i++)
            cols[i] = color;
        mesh.colors = cols;
        mesh.Refresh();

        // ProBuilder default shader often shows magenta in Play if pipeline / includes mismatch — force a known-good shader.
        GreyboxMaterials.ApplyToRenderer(mesh.GetComponent<Renderer>(), color);

        if (mesh.gameObject.GetComponent<MeshCollider>() == null)
            mesh.gameObject.AddComponent<MeshCollider>();

        Undo.RegisterCreatedObjectUndo(mesh.gameObject, $"Create {name}");
    }

    static void FloorMaterial(GameObject floor)
    {
        GreyboxMaterials.ApplyToRenderer(floor.GetComponent<Renderer>(), new Color(0.48f, 0.48f, 0.52f));
    }
}
#endif
