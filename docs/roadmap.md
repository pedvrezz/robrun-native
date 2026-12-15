# Development Roadmap

## Phase 1 - Native Runtime

- [x] Inspect original installation
- [x] Identify Unity engine version
- [x] Configure Linux IL2CPP build
- [x] Build native x86-64 executable
- [x] Validate OpenGL initialization
- [x] Validate Vulkan initialization

## Phase 2 - Asset Compatibility

- [x] Inspect UnityFS bundle headers
- [x] Load all 365 AssetBundles
- [x] Enumerate 11907 asset entries
- [x] Identify 18 scene entries
- [x] Load individual 3D models
- [ ] Implement global asset index
- [ ] Implement dependency resolution
- [ ] Integrate Addressables catalog

## Phase 3 - Graphics Compatibility

- [x] Implement native compatibility shader
- [x] Implement material resolver
- [x] Implement material caching
- [x] Render original base textures
- [x] Validate OpenGL and Vulkan rendering
- [x] Implement interactive orbital camera
- [ ] Validate normal map support
- [ ] Validate alpha cutout support
- [ ] Implement MSA texture handling
- [ ] Implement PBR materials
- [ ] Implement dynamic shadows
- [ ] Implement water and vegetation shaders

## Phase 4 - Character System

- [x] Inspect character hierarchy
- [x] Identify skeletal structure
- [x] Load skinned meshes
- [x] Assemble basic male character
- [x] Resolve individual character materials
- [ ] Refine head and facial materials
- [ ] Assemble female character
- [ ] Implement hair and beard rendering
- [ ] Implement clothing and accessories
- [ ] Validate animation compatibility
- [ ] Implement animation controller
- [ ] Implement character movement

## Phase 5 - Vehicles

- [ ] Inspect vehicle prefabs
- [ ] Resolve vehicle materials
- [ ] Render vehicle models
- [ ] Investigate physics components
- [ ] Implement experimental vehicle controls

## Phase 6 - World and Scenes

- [ ] Inspect scene dependencies
- [ ] Load isolated scenes
- [ ] Resolve environment materials
- [ ] Render terrain and buildings
- [ ] Implement collision handling
- [ ] Implement scene streaming
- [ ] Optimize memory consumption

## Phase 7 - Runtime Systems

- [ ] Investigate audio compatibility
- [ ] Implement experimental user interface
- [ ] Implement input abstraction
- [ ] Implement runtime configuration
- [ ] Profile CPU and GPU performance
- [ ] Test additional Linux hardware

## Project Boundaries

The current project is an experimental native Linux
asset compatibility runtime.

Original gameplay, networking, authentication and
anti-cheat integration are outside the current
validated implementation.

A complete native port would require access to the
original game source and cooperation from its developers.

Original game assets and proprietary binaries are
not distributed with this repository.


## Dependency-Aware Runtime Milestone

Completed:

- Serialized bundle metadata indexing.
- External CAB reference resolution.
- Dependency graph construction.
- Strongly connected component analysis.
- Generation of 365 validated load manifests.
- Native dependency loader implementation.
- Successful six-bundle inspection.
- Resolution of original shader references.

Next steps:

- Validate dependency-aware beard and hair loading.
- Investigate alternative character head resources.
- Validate eyebrow appearance rendering.
- Test loader failure paths and resource cleanup.
- Expand automated regression coverage.
- Improve laboratory build reproducibility.
