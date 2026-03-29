using UnityEngine;

/// <summary>
/// Builds a greybox material that works regardless of render pipeline.
/// Eliminates any dependency on the hidden state of the default primitive material.
/// </summary>
public static class GreyboxMaterials
{
    static Shader s_cachedShader;

    static Shader GetOrFindShader()
    {
        if (s_cachedShader != null)
            return s_cachedShader;

        // Try pipelines in order of likelihood; first hit wins.
        string[] candidates = new string[]
        {
            // URP (most common in recent Unity versions)
            "Universal Render Pipeline/Lit",

            // HDRP
            "HDRP/Lit",

            // Built-in (legacy)
            "Standard",
            "Standard (Specular setup)",
            "Legacy Shaders/Diffuse",
        };

        foreach (var name in candidates)
        {
            var s = Shader.Find(name);
            if (s != null && s.isSupported)
            {
                s_cachedShader = s;
                Debug.Log($"[GreyboxMaterials] Using shader: {s.name}");
                return s;
            }
        }

        return null;
    }

    public static void ApplyColorToMaterial(Material mat, Color color)
    {
        if (mat == null) return;
        if (mat.HasProperty("_Color"))
            mat.SetColor("_Color", color);
        if (mat.HasProperty("_BaseColor"))
            mat.SetColor("_BaseColor", color);
        if (mat.HasProperty("Tint"))
            mat.SetColor("Tint", color);
    }

    public static Material CreateOpaque(Color color)
    {
        var sh = GetOrFindShader();
        if (sh == null)
        {
            Debug.LogError("[GreyboxMaterials] No supported shader found. "
                + "Go to Window > Rendering > URP/HDRP Wizard and ensure a pipeline is configured, "
                + "or install a render pipeline package.");
            return null;
        }

        var mat = new Material(sh);

        // Set colour on all common colour properties.
        ApplyColorToMaterial(mat, color);

        // Tune surface to look like flat greybox (low gloss/smoothness).
        if (mat.HasProperty("_Glossiness"))
            mat.SetFloat("_Glossiness", 0.1f);
        if (mat.HasProperty("_Smoothness"))
            mat.SetFloat("_Smoothness", 0.1f);

        // URP Lit: ensure surface is opaque.
        if (mat.HasProperty("_Surface"))
            mat.SetFloat("_Surface", 0);

        return mat;
    }

    /// <summary>
    /// Assign a solid-colour opaque material to a Renderer.
    /// </summary>
    public static void ApplyToRenderer(Renderer r, Color color)
    {
        if (r == null) return;
        var mat = CreateOpaque(color);
        if (mat != null)
            r.sharedMaterial = mat;
    }
}
