using UnityEngine;

public static class CharacterInspector
{
    public static void Inspect(GameObject instance)
    {
        var transforms =
            instance.GetComponentsInChildren<Transform>(true);

        var skinned =
            instance.GetComponentsInChildren<SkinnedMeshRenderer>(true);

        var filters =
            instance.GetComponentsInChildren<MeshFilter>(true);

        var animators =
            instance.GetComponentsInChildren<Animator>(true);

        Debug.Log("CHARACTER_ROOT: " + instance.name);
        Debug.Log("CHARACTER_TRANSFORMS: " + transforms.Length);
        Debug.Log("CHARACTER_SKINNED: " + skinned.Length);
        Debug.Log("CHARACTER_MESH_FILTERS: " + filters.Length);
        Debug.Log("CHARACTER_ANIMATORS: " + animators.Length);

        foreach (var renderer in skinned)
        {
            var mesh = renderer.sharedMesh;

            Debug.Log("SKINNED_RENDERER: " + renderer.name);
            Debug.Log("SKINNED_MESH: " +
                (mesh != null ? mesh.name : "NULL"));

            Debug.Log("SKINNED_BONES: " + renderer.bones.Length);

            Debug.Log("ROOT_BONE: " +
                (renderer.rootBone != null
                    ? renderer.rootBone.name : "NULL"));

            Debug.Log("RENDERER_ACTIVE: " +
                renderer.gameObject.activeInHierarchy);

            if (mesh != null)
            {
                Debug.Log("MESH_VERTICES: " + mesh.vertexCount);
                Debug.Log("MESH_SUBMESHES: " + mesh.subMeshCount);
                Debug.Log("MESH_BLENDSHAPES: " + mesh.blendShapeCount);
            }
        }

        foreach (var filter in filters)
        {
            var mesh = filter.sharedMesh;

            Debug.Log("STATIC_MESH: " + filter.name +
                " = " + (mesh != null ? mesh.name : "NULL"));
        }

        foreach (var animator in animators)
        {
            Debug.Log("ANIMATOR: " + animator.name);
            Debug.Log("ANIMATOR_HUMANOID: " + animator.isHuman);
            Debug.Log("ANIMATOR_AVATAR: " +
                (animator.avatar != null
                    ? animator.avatar.name : "NULL"));
        }

        foreach (var group in
            instance.GetComponentsInChildren<LODGroup>(true))
        {
            Debug.Log("LOD_GROUP: " + group.name);
            Debug.Log("LOD_LEVELS: " + group.lodCount);
        }

        Debug.Log("CHARACTER_INSPECTION_COMPLETE");
    }
}
