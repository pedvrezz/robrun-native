using UnityEngine;

public static class ModelPreview
{
    public static bool Show(AssetBundle bundle, string path)
    {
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
