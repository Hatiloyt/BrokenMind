
using UnityEngine;

public class ChairInteraction : MonoBehaviour
{
    [Header("Automatic Sitting")]
    [Range(0.1f, 0.9f)]
    public float sittingHeightPercent = 0.45f;

    public float sittingHeightOffset = 0.05f;

    [Header("Outline")]
    public Renderer[] outlineRenderers;
    public Material outlineMaterial;

    private Material[][] originalMaterials;
    private bool isHighlighted;

    // Automatische Sitzposition
    public Vector3 GetSitPosition()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>();

        if (renderers.Length == 0)
            return transform.position;

        Bounds bounds = renderers[0].bounds;

        foreach (Renderer rend in renderers)
        {
            if (rend != null)
                bounds.Encapsulate(rend.bounds);
        }

        float seatHeight = Mathf.Lerp(
            bounds.min.y,
            bounds.max.y,
            sittingHeightPercent
        );

        return new Vector3(
            bounds.center.x,
            seatHeight + sittingHeightOffset,
            bounds.center.z
        );
    }

    private void Awake()
    {
        if (outlineRenderers == null || outlineRenderers.Length == 0)
            outlineRenderers = GetComponentsInChildren<Renderer>();

        originalMaterials = new Material[outlineRenderers.Length][];

        for (int i = 0; i < outlineRenderers.Length; i++)
        {
            if (outlineRenderers[i] != null)
                originalMaterials[i] = outlineRenderers[i].sharedMaterials;
        }
    }

    public void SetHighlight(bool active)
    {
        if (isHighlighted == active)
            return;

        isHighlighted = active;

        for (int i = 0; i < outlineRenderers.Length; i++)
        {
            Renderer rend = outlineRenderers[i];

            if (rend == null || originalMaterials[i] == null)
                continue;

            if (active && outlineMaterial != null)
            {
                Material[] materials =
                    new Material[originalMaterials[i].Length + 1];

                originalMaterials[i].CopyTo(materials, 0);

                materials[materials.Length - 1] = outlineMaterial;

                rend.materials = materials;
            }
            else
            {
                rend.sharedMaterials = originalMaterials[i];
            }
        }
    }

    private void OnDisable()
    {
        if (isHighlighted)
        {
            isHighlighted = false;

            for (int i = 0; i < outlineRenderers.Length; i++)
            {
                if (outlineRenderers[i] != null &&
                    originalMaterials[i] != null)
                {
                    outlineRenderers[i].sharedMaterials =
                        originalMaterials[i];
                }
            }
        }
    }
}

