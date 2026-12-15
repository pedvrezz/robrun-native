# Typed Asset Inspection

TypedAssetInspector uses Unity LoadAllAssets operations
for selected object types.

Supported diagnostic categories include meshes,
textures, materials, game objects, animation clips
and avatars.

The initial standalone beard bundle experiment
returned no valid objects through these operations.

Serialized metadata analysis nevertheless identified
mesh and material entries in the same container.

Dependency-aware testing remains necessary.
