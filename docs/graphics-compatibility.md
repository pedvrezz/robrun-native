# Native Graphics Compatibility

## Test Environment

- OS: Ubuntu 26.04.1
- Architecture: x86-64
- CPU: Intel Core i7-7600U
- GPU: Intel HD Graphics 620
- Mesa: 26.2.4
- Unity: 6000.3.29f1
- Scripting backend: IL2CPP

## Graphics APIs

| API | Result |
| --- | --- |
| OpenGL 4.6 Core | Passed |
| Vulkan 1.1 | Passed |
| Hardware acceleration | Confirmed |
| Software rendering | Not required |

## AssetBundle Compatibility

- Bundles tested: 365
- Bundles loaded: 365
- Failed: 0
- Timeouts: 0
- Asset entries: 11907
- Scene entries: 18

These results confirm bundle loading and asset enumeration,
not full compatibility with every individual asset.

## Model Rendering

| Model | Renderers | Result |
| --- | --- | --- |
| Bag01 | 5 | Passed |
| Handcuffs_02_LODS | 4 | Passed |
| ManRig | 22 | Partial |

The character preview uses four selected LOD0 meshes
and three independently resolved materials.

## Compatibility Shader

The NativeLab/CompatibleLit shader provides a native
replacement for unsupported original shaders.

Current features:

- Base texture sampling
- Directional lighting
- Material resolution and caching
- Texture scale and offset preservation
- Configurable fallback materials
- OpenGL and Vulkan rendering

## Known Limitations

- Original Kefir shaders are unsupported in the tested runtime.
- Material association is not fully automated.
- Character rendering has visual imperfections.
- Full PBR shading is not implemented.
- Animation compatibility remains untested.
- Scene rendering remains untested.
- Original gameplay and online services are not implemented.

## Project Scope

This is an experimental native Linux asset compatibility
project, not a complete playable port.

Original game assets are loaded locally and are not
distributed with this repository.
