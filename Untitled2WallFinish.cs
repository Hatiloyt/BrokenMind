using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteAlways]
public class Untitled2WallFinish : MonoBehaviour
{
    [SerializeField] private Mesh[] modelMeshes;
    [SerializeField] private Shader plasterShader;
    [SerializeField] private Material plasterMaterial;
    private readonly List<GameObject> overlays = new List<GameObject>();

    private void OnEnable()
    {
        Rebuild();
    }

    public void Rebuild()
    {
        Clear();
        if (modelMeshes == null || plasterMaterial == null) return;
        var candidates = new HashSet<Mesh>(modelMeshes);
        foreach (MeshFilter filter in FindObjectsByType<MeshFilter>(FindObjectsInactive.Include))
        {
            if (filter.gameObject.scene != gameObject.scene ||
                filter.sharedMesh == null || !candidates.Contains(filter.sharedMesh) ||
                filter.gameObject.name == OverlayName)
                continue;
            GameObject overlay = CreateOverlay(filter, plasterMaterial);
            if (overlay != null) overlays.Add(overlay);
        }
    }

    public const string OverlayName = "Untitled 2 - Wall Plaster";

    public static GameObject CreateOverlay(MeshFilter source, Material material)
    {
        MeshRenderer original = source.GetComponent<MeshRenderer>();
        if (original == null || source.sharedMesh == null || material == null) return null;
        if (source.transform.Find(OverlayName) != null) return null;

        GameObject overlay = new GameObject(OverlayName);
        overlay.hideFlags = HideFlags.DontSave;
        overlay.transform.SetParent(source.transform, false);
        MeshFilter filter = overlay.AddComponent<MeshFilter>();
        filter.sharedMesh = source.sharedMesh;
        MeshRenderer renderer = overlay.AddComponent<MeshRenderer>();
        Material[] slots = new Material[source.sharedMesh.subMeshCount];
        for (int i = 0; i < slots.Length; i++) slots[i] = material;
        renderer.sharedMaterials = slots;
        renderer.shadowCastingMode = ShadowCastingMode.Off;
        renderer.receiveShadows = true;
        renderer.enabled = original.enabled;
        return overlay;
    }

    private void Clear()
    {
        foreach (GameObject overlay in overlays)
        {
            if (overlay == null) continue;
            if (Application.isPlaying) Destroy(overlay);
            else DestroyImmediate(overlay);
        }
        overlays.Clear();
    }

    private void OnDisable() { Clear(); }
}
