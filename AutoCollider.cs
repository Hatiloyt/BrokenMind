using UnityEngine;

public class AutoCollider : MonoBehaviour
{
    [ContextMenu("Generate Colliders")]
    public void GenerateColliders()
    {
        MeshFilter[] meshes = GetComponentsInChildren<MeshFilter>();

        int count = 0;

        foreach (MeshFilter meshFilter in meshes)
        {
            if (meshFilter.GetComponent<Collider>() != null)
                continue;

            if (meshFilter.sharedMesh == null)
                continue;

            MeshCollider collider =
                meshFilter.gameObject.AddComponent<MeshCollider>();

            collider.sharedMesh = meshFilter.sharedMesh;
            collider.convex = false;

            count++;
        }

        Debug.Log(count + " Collider erstellt!");
    }
}