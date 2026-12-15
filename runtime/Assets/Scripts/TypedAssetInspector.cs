using System;
using UnityEngine;

public static class TypedAssetInspector
{
    public static void Inspect(AssetBundle bundle)
    {
        Debug.Log("TYPED_INSPECTION_BEGIN: " + bundle.name);

        InspectType<Mesh>(bundle);
        InspectType<Texture2D>(bundle);
        InspectType<Material>(bundle);
        InspectType<GameObject>(bundle);
        InspectType<AnimationClip>(bundle);
        InspectType<Avatar>(bundle);

        Debug.Log("TYPED_INSPECTION_COMPLETE");
    }

    private static void InspectType<T>(AssetBundle bundle)
        where T : UnityEngine.Object
    {
        string typeName = typeof(T).Name;

        try
        {
            T[] assets = bundle.LoadAllAssets<T>();

            int valid = 0;

            foreach (T asset in assets)
            {
                if (asset == null)
                    continue;

                valid++;

                Debug.Log(
                    "TYPED_OBJECT: " + typeName +
                    " | " + asset.name);

                if (asset is Mesh mesh)
                {
                    Debug.Log(
                        "TYPED_MESH: " + mesh.name +
                        " | Vertices: " + mesh.vertexCount +
                        " | SubMeshes: " + mesh.subMeshCount +
                        " | BlendShapes: " + mesh.blendShapeCount +
                        " | Readable: " + mesh.isReadable);
                }
                else if (asset is Texture2D texture)
                {
                    Debug.Log(
                        "TYPED_TEXTURE: " + texture.name +
                        " | Size: " + texture.width +
                        "x" + texture.height +
                        " | Format: " + texture.format);
                }
                else if (asset is Material material)
                {
                    Debug.Log(
                        "TYPED_MATERIAL: " + material.name +
                        " | Shader: " +
                        (material.shader != null
                            ? material.shader.name
                            : "NONE"));
                }
            }

            Debug.Log(
                "TYPED_COUNT: " + typeName +
                " | Returned: " + assets.Length +
                " | Valid: " + valid);
        }
        catch (Exception error)
        {
            Debug.LogWarning(
                "TYPED_INSPECTION_FAILED: " +
                typeName + " | " + error.Message);
        }
    }
}
