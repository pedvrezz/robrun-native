using UnityEngine;

public static class ModelPreview
{
    public static bool Show(
        AssetBundle bundle,
        string path,
        NativeBundleLoader dependencyLoader = null)
    {

        var source = System.Environment.GetEnvironmentVariable("BUNDLE_PATH");
        var directory = System.IO.Path.GetDirectoryName(source);
        var shaderPath = System.IO.Path.Combine(
            directory, "shaders_assets_all.bundle");

        AssetBundle shaders = null;

        if (dependencyLoader != null)
        {
            shaders = dependencyLoader.GetBundle(
                "shaders_assets_all.bundle");

            if (shaders != null)
                Debug.Log("SHADER_BUNDLE: REUSED");
        }

        if (shaders == null)
        {
            shaders = AssetBundle.LoadFromFile(shaderPath);

            Debug.Log("SHADER_BUNDLE: " +
                (shaders != null ? "OK" : "FAILED"));
        }

        var materialPath =
            System.Environment.GetEnvironmentVariable("MATERIAL_PATH");

        Material originalMaterial = null;

        if (!string.IsNullOrEmpty(materialPath))
        {
            originalMaterial =
                bundle.LoadAsset<Material>(materialPath);
        }

        Debug.Log("FALLBACK_MATERIAL_PATH: " +
            (materialPath ?? "AUTO"));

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

        if (System.Environment.GetEnvironmentVariable(
            "INSPECT_CHARACTER") == "1")
        {
            CharacterInspector.Inspect(instance);
        }

        var renderers = instance.GetComponentsInChildren<Renderer>(true);

        Debug.Log("Renderers: " + renderers.Length);

        if (renderers.Length == 0)
        {
            Debug.LogError("NO_RENDERERS");
            return false;
        }



        if (System.Environment.GetEnvironmentVariable(
            "ASSEMBLE_CHARACTER") == "1")
        {
            CharacterAssembler.Assemble(instance, bundle);
        }
        else
        {
            CompatibilityMaterialResolver.Apply(
                instance, originalMaterial);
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

        var orbit = cameraObject.AddComponent<OrbitCamera>();
        orbit.Initialize(bounds);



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
