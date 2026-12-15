using System;
using System.Collections.Generic;
using UnityEngine;

public static class CompatibilityMaterialResolver
{
    private static readonly Dictionary<int, Material> Cache =
        new Dictionary<int, Material>();

    private static readonly string[] BaseProperties =
    {
        "_BaseMap",
        "_MainTex",
        "_BaseColorMap",
        "_AlbedoMap"
    };

    public static Material Resolve(Material source)
    {
        if (source == null)
            return null;

        int id = source.GetInstanceID();

        if (Cache.TryGetValue(id, out var cached))
            return cached;

        var shader = Resources.Load<Shader>("NativeLit");

        if (shader == null || !shader.isSupported)
        {
            Debug.LogError("RESOLVER_SHADER_UNAVAILABLE");
            return null;
        }

        Texture baseMap = null;
        string selectedProperty = null;

        var availableProperties = source.GetTexturePropertyNames();

        Debug.Log("RESOLVER_PROPERTIES: " + source.name +
            " = " + string.Join(", ", availableProperties));

        foreach (string property in BaseProperties)
        {
            if (Array.IndexOf(availableProperties, property) < 0)
                continue;

            var texture = source.GetTexture(property);

            if (texture == null)
                continue;

            baseMap = texture;
            selectedProperty = property;
            break;
        }


        if (baseMap == null)
        {
            Debug.Log("RESOLVER_NO_TEXTURE: " + source.name);
            return null;
        }

        var material = new Material(shader);
        material.name = "Native_" + source.name;

        material.SetColor("_Color", Color.white);

        if (baseMap != null)
        {
            material.SetTexture("_MainTex", baseMap);

            material.SetTextureScale(
                "_MainTex",
                source.GetTextureScale(selectedProperty));

            material.SetTextureOffset(
                "_MainTex",
                source.GetTextureOffset(selectedProperty));
        }


        string[] normalProperties =
        {
            "_BumpMap",
            "_NormalMap",
            "_NormalTex"
        };

        foreach (string property in normalProperties)
        {
            if (Array.IndexOf(availableProperties, property) < 0)
                continue;

            var normalMap = source.GetTexture(property);

            if (normalMap == null)
                continue;

            material.SetTexture("_BumpMap", normalMap);

            material.SetTextureScale(
                "_BumpMap",
                source.GetTextureScale(property));

            material.SetTextureOffset(
                "_BumpMap",
                source.GetTextureOffset(property));

            material.SetFloat("_UseNormalMap", 1f);
            material.SetFloat("_NormalStrength", 1f);

            Debug.Log("RESOLVED_NORMAL_MAP: " + normalMap.name);
            break;
        }

        string sourceName = source.name.ToLowerInvariant();

        bool alphaClip =
            sourceName.Contains("eyebrow") ||
            sourceName.Contains("eyelash") ||
            sourceName.Contains("transparent") ||
            sourceName.Contains("bristle") ||
            sourceName.Contains("beard");

        material.SetFloat("_UseAlphaClip", alphaClip ? 1f : 0f);
        material.SetFloat("_Cutoff", 0.5f);
        material.SetFloat("_Ambient", 0.55f);
        material.SetFloat("_LightIntensity", 0.85f);

        if (alphaClip)
        {
            material.renderQueue = 2450;
            material.SetOverrideTag(
                "RenderType", "TransparentCutout");
        }

        Debug.Log("RESOLVED_ALPHA_CLIP: " +
            source.name + " = " + alphaClip);

        Cache[id] = material;

        Debug.Log("RESOLVED_MATERIAL: " + source.name);

        Debug.Log("RESOLVED_TEXTURE: " +
            (baseMap != null ? baseMap.name : "NONE"));

        return material;
    }

    public static void Apply(GameObject instance,
        Material fallback = null)
    {
        int applied = 0;

        foreach (var renderer in
            instance.GetComponentsInChildren<Renderer>(true))
        {
            var materials = renderer.sharedMaterials;

            for (int i = 0; i < materials.Length; i++)
            {
                var source = materials[i];

                var replacement = Resolve(source);

                if (replacement == null ||
                    replacement.GetTexture("_MainTex") == null ||
                    replacement.GetTexture("_MainTex") ==
                        Texture2D.whiteTexture)
                {
                    replacement = Resolve(fallback);
                }

                if (replacement == null)
                    continue;

                materials[i] = replacement;
                applied++;
            }

            renderer.sharedMaterials = materials;
        }

        Debug.Log("RESOLVER_APPLIED_SLOTS: " + applied);
        Debug.Log("RESOLVER_CACHE_SIZE: " + Cache.Count);
    }
}
