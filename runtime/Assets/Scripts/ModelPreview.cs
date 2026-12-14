using UnityEngine;

public static class ModelPreview
{
    public static bool Show(AssetBundle bundle, string path)
    {

        var source = System.Environment.GetEnvironmentVariable("BUNDLE_PATH");
        var directory = System.IO.Path.GetDirectoryName(source);
        var shaderPath = System.IO.Path.Combine(
            directory, "shaders_assets_all.bundle");

        var shaders = AssetBundle.LoadFromFile(shaderPath);

        Debug.Log("SHADER_BUNDLE: " +
            (shaders != null ? "OK" : "FAILED"));

        var materialPath =
            "Assets/Content/Character/Misc/Bags/Material/" +
            "Bag01_type01_paint01.mat";

        var originalMaterial =
            bundle.LoadAsset<Material>(materialPath);

        Debug.Log("ORIGINAL_MATERIAL: " +
            (originalMaterial != null ? originalMaterial.name : "NULL"));

        if (originalMaterial != null)
        {
            var shader = originalMaterial.shader;

            Debug.Log("ORIGINAL_SHADER: " +
                (shader != null ? shader.name : "NULL"));

            if (shader != null)
                Debug.Log("ORIGINAL_SHADER_SUPPORTED: " +
                    shader.isSupported);

            foreach (string property in
                originalMaterial.GetTexturePropertyNames())
            {
                var texture = originalMaterial.GetTexture(property);

                Debug.Log("TEXTURE: " + property + " = " +
                    (texture != null ? texture.name : "NULL"));
            }
        }

        var model = bundle.LoadAsset<GameObject>(path);


        if (model == null)
        {
            Debug.LogError("MODEL_LOAD_FAILED");
            return false;
        }

        Debug.Log("MODEL_LOAD_SUCCESS: " + model.name);

        var instance = Object.Instantiate(model);
        var renderers = instance.GetComponentsInChildren<Renderer>(true);

        Debug.Log("Renderers: " + renderers.Length);

        if (renderers.Length == 0)
        {
            Debug.LogError("NO_RENDERERS");
            return false;
        }


        var compatibleShader = Resources.Load<Shader>("NativeLit");

        Debug.Log("COMPAT_SHADER: " +
            (compatibleShader != null ? compatibleShader.name : "NULL"));

        if (compatibleShader != null)
        {
            Debug.Log("COMPAT_SUPPORTED: " +
                compatibleShader.isSupported);
        }

        var baseMap = bundle.LoadAsset<Texture2D>(
            "Assets/Content/Character/Misc/Bags/Material/" +
            "Bag01_type01_paint01_BaseMap.png");

        Debug.Log("COMPAT_TEXTURE: " +
            (baseMap != null ? baseMap.name : "NULL"));

        if (compatibleShader != null &&
            compatibleShader.isSupported &&
            baseMap != null)
        {
            var compatibleMaterial = new Material(compatibleShader);

            compatibleMaterial.SetTexture("_MainTex", baseMap);
            compatibleMaterial.SetColor("_Color", Color.white);

            foreach (var renderer in renderers)
            {
                var materials = renderer.sharedMaterials;

                for (int i = 0; i < materials.Length; i++)
                    materials[i] = compatibleMaterial;

                renderer.sharedMaterials = materials;
            }

            Debug.Log("COMPAT_MATERIAL_APPLIED: " + renderers.Length);
            Debug.Log("TEXTURE_SIZE: " +
                baseMap.width + "x" + baseMap.height);
        }

        Bounds bounds = renderers[0].bounds;

        foreach (var renderer in renderers)
        {
            bounds.Encapsulate(renderer.bounds);

            foreach (var material in renderer.sharedMaterials)
            {
                if (material == null)
                    continue;

                Debug.Log("Material: " + material.name);

                if (material.shader != null)
                {
                    Debug.Log("Shader: " + material.shader.name);
                    Debug.Log("Shader supported: " +
                        material.shader.isSupported);
                }
            }
        }

        float size = Mathf.Max(bounds.size.magnitude, 0.1f);

        var cameraObject = new GameObject("PreviewCamera");
        var camera = cameraObject.AddComponent<Camera>();

        camera.clearFlags = CameraClearFlags.SolidColor;
        camera.backgroundColor = new Color(0.15f, 0.15f, 0.18f);
        camera.nearClipPlane = size * 0.01f;
        camera.farClipPlane = size * 100f;

        cameraObject.transform.position =
            bounds.center + new Vector3(1f, 0.6f, -1.5f) * size;

        cameraObject.transform.LookAt(bounds.center);

        var lightObject = new GameObject("PreviewLight");
        var light = lightObject.AddComponent<Light>();

        light.type = LightType.Directional;
        light.intensity = 2f;

        lightObject.transform.rotation =
            Quaternion.Euler(45f, -30f, 0f);

        Debug.Log("MODEL_PREVIEW_READY");
        Debug.Log("Model bounds: " + bounds.size);

        return true;
    }
}
