using System;
using UnityEngine;

public static class CharacterAssembler
{
    private const string Root =
        "Assets/Content/Character/Man/Materials/";

    public static void Assemble(
        GameObject instance, AssetBundle bundle)
    {
        var appearance = CharacterAppearance.FromEnvironment();
        appearance.Log();

        var body = bundle.LoadAsset<Material>(
            Root + "Bodies/Bodies_01_05/" +
            "m_body02_type01_paint01.mat");

        var head = bundle.LoadAsset<Material>(
            Root + "Heads/m_head01.mat");

        var eyebrows = bundle.LoadAsset<Material>(
            Root + "Heads/m_head01_eyebrow01.mat");

        var renderers =
            instance.GetComponentsInChildren<SkinnedMeshRenderer>(true);

        int visible = 0;
        int hidden = 0;

        foreach (var renderer in renderers)
        {
            string name = renderer.name;
            Material source = null;

            renderer.enabled = false;

            if (name == "m_body02_lod0")
                source = body;

            else if (name == "m_head01_lod0")
                source = head;

            else if (name == "m_head01_bald_lod0")
            {
                if (Environment.GetEnvironmentVariable("DISABLE_BALD") == "1")
                    Debug.Log("CHARACTER_PART_DISABLED: " + name);
                else
                    source = head;
            }

            else if (name == "m_head01_eyebrows01_lod0")
                source = eyebrows;

            if (source == null)
            {
                hidden++;
                continue;
            }

            var material =
                CompatibilityMaterialResolver.Resolve(source);

            if (material == null)
            {
                Debug.LogWarning(
                    "CHARACTER_MATERIAL_FAILED: " + name);

                hidden++;
                continue;
            }

            if (name == "m_head01_eyebrows01_lod0")
            {
                material = new Material(material);
                material.name = material.name + "_Appearance";

                material.SetColor(
                    "_Color", appearance.EyebrowColor);

                Debug.Log("CHARACTER_TINT_APPLIED: " +
                    name + " = " + appearance.EyebrowColor);
            }

            renderer.sharedMaterial = material;
            renderer.enabled = true;

            visible++;

            Debug.Log("CHARACTER_PART: " + name);
            Debug.Log("CHARACTER_MATERIAL: " + material.name);
        }

        Debug.Log("CHARACTER_VISIBLE_PARTS: " + visible);
        Debug.Log("CHARACTER_HIDDEN_PARTS: " + hidden);
        Debug.Log("CHARACTER_ASSEMBLY_COMPLETE");
    }
}
