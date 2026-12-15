using System;
using UnityEngine;

public static class AssetTypeInspector
{
    public static void Inspect(AssetBundle bundle)
    {
        string filter =
            Environment.GetEnvironmentVariable("ASSET_FILTER");

        int inspected = 0;
        int objects = 0;
        int failed = 0;
        int empty = 0;

        Debug.Log("ASSET_INSPECTION_BEGIN: " + bundle.name);

        foreach (string path in bundle.GetAllAssetNames())
        {
            if (!string.IsNullOrEmpty(filter) &&
                path.IndexOf(
                    filter,
                    StringComparison.OrdinalIgnoreCase) < 0)
                continue;

            inspected++;

            Debug.Log("INSPECT_ASSET_PATH: " + path);

            try
            {
                var assets =
                    bundle.LoadAssetWithSubAssets<UnityEngine.Object>(
                        path);

                if (assets == null || assets.Length == 0)
                {
                    empty++;
                    Debug.LogWarning("INSPECT_ASSET_EMPTY: " + path);
                    continue;
                }

                foreach (var asset in assets)
                {
                    if (asset == null)
                        continue;

                    objects++;

                    Debug.Log(
                        "INSPECT_OBJECT: " + asset.name +
                        " | Type: " + asset.GetType().FullName);

                    InspectObject(asset);
                }
            }
            catch (Exception error)
            {
                failed++;

                Debug.LogWarning(
                    "INSPECT_ASSET_FAILED: " + path +
                    " | " + error.Message);
            }
        }

        Debug.Log("INSPECT_PATH_COUNT: " + inspected);
        Debug.Log("INSPECT_OBJECT_COUNT: " + objects);
        Debug.Log("INSPECT_EMPTY_COUNT: " + empty);
        Debug.Log("INSPECT_FAILED_COUNT: " + failed);
        Debug.Log("ASSET_INSPECTION_COMPLETE");
    }

    private static void InspectObject(UnityEngine.Object asset)
    {
        if (asset is Mesh mesh)
        {
            InspectMesh(mesh);
        }
        else if (asset is GameObject gameObject)
        {
            InspectGameObject(gameObject);
        }
        else if (asset is Texture2D texture)
        {
            Debug.Log(
                "INSPECT_TEXTURE: " + texture.name +
                " | Size: " + texture.width +
                "x" + texture.height +
                " | Format: " + texture.format +
                " | GraphicsFormat: " + texture.graphicsFormat +
                " | Mipmaps: " + texture.mipmapCount +
                " | Readable: " + texture.isReadable);
        }
        else if (asset is Material material)
        {
            Debug.Log(
                "INSPECT_MATERIAL: " + material.name +
                " | Shader: " +
                (material.shader != null
                    ? material.shader.name
                    : "NONE"));

            foreach (string property in
                material.GetTexturePropertyNames())
            {
                var materialTexture = material.GetTexture(property);

                if (materialTexture != null)
                {
                    Debug.Log(
                        "INSPECT_MATERIAL_TEXTURE: " +
                        property + " = " + materialTexture.name);
                }
            }
        }
        else if (asset is AnimationClip clip)
        {
            Debug.Log(
                "INSPECT_ANIMATION: " + clip.name +
                " | Duration: " + clip.length +
                " | FrameRate: " + clip.frameRate +
                " | Legacy: " + clip.legacy +
                " | HumanMotion: " + clip.humanMotion);
        }
        else if (asset is Avatar avatar)
        {
            Debug.Log(
                "INSPECT_AVATAR: " + avatar.name +
                " | Valid: " + avatar.isValid +
                " | Human: " + avatar.isHuman);
        }
        else if (asset is ScriptableObject)
        {
            Debug.Log(
                "INSPECT_SCRIPTABLE_OBJECT: " +
                asset.name +
                " | Type: " + asset.GetType().FullName);
        }
    }

    private static void InspectMesh(Mesh mesh)
    {
        if (mesh == null)
            return;

        Debug.Log(
            "INSPECT_MESH: " + mesh.name +
            " | Vertices: " + mesh.vertexCount +
            " | SubMeshes: " + mesh.subMeshCount +
            " | BlendShapes: " + mesh.blendShapeCount +
            " | Readable: " + mesh.isReadable);

        Debug.Log(
            "INSPECT_MESH_BOUNDS: " +
            mesh.name + " = " + mesh.bounds.size);

        if (mesh.isReadable)
        {
            Debug.Log(
                "INSPECT_MESH_BINDPOSES: " +
                mesh.name + " = " + mesh.bindposes.Length);
        }

        for (int i = 0; i < mesh.blendShapeCount; i++)
        {
            Debug.Log(
                "INSPECT_BLENDSHAPE: " + mesh.name +
                " | " + mesh.GetBlendShapeName(i));
        }
    }

    private static void InspectGameObject(GameObject root)
    {
        var transforms =
            root.GetComponentsInChildren<Transform>(true);

        var skinned =
            root.GetComponentsInChildren<SkinnedMeshRenderer>(true);

        var filters =
            root.GetComponentsInChildren<MeshFilter>(true);

        var animators =
            root.GetComponentsInChildren<Animator>(true);

        Debug.Log(
            "INSPECT_GAMEOBJECT: " + root.name +
            " | Transforms: " + transforms.Length +
            " | SkinnedRenderers: " + skinned.Length +
            " | MeshFilters: " + filters.Length +
            " | Animators: " + animators.Length);

        foreach (var renderer in skinned)
        {
            Debug.Log(
                "INSPECT_SKINNED_RENDERER: " + renderer.name +
                " | Bones: " + renderer.bones.Length +
                " | RootBone: " +
                (renderer.rootBone != null
                    ? renderer.rootBone.name
                    : "NONE"));

            InspectMesh(renderer.sharedMesh);

            foreach (var material in renderer.sharedMaterials)
            {
                Debug.Log(
                    "INSPECT_RENDERER_MATERIAL: " +
                    renderer.name + " = " +
                    (material != null
                        ? material.name
                        : "NONE"));
            }
        }

        foreach (var filter in filters)
        {
            Debug.Log("INSPECT_MESH_FILTER: " + filter.name);
            InspectMesh(filter.sharedMesh);
        }

        foreach (var animator in animators)
        {
            Debug.Log(
                "INSPECT_ANIMATOR: " + animator.name +
                " | Avatar: " +
                (animator.avatar != null
                    ? animator.avatar.name
                    : "NONE"));
        }
    }
}
