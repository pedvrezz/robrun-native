# Dependency Loader Validation

Experiment date: December 15, 2026.

Environment: Unity 6000.3.29f1 Linux IL2CPP.

| Metric | Result |
|---|---:|
| Dependency groups | 5 |
| Loaded bundles | 6 |
| Container loading time | 4 ms |
| Inspected asset paths | 291 |
| Returned objects | 422 |
| Empty asset paths | 0 |
| Captured inspection failures | 0 |
| Unloaded bundles | 6 |
| Process exit code | 0 |

Object distribution:

- 236 meshes
- 104 textures
- 48 game objects
- 32 materials
- 2 avatars

The experiment successfully opened a circular dependency group.

Measured container loading time excludes asset inspection
and is not a general performance benchmark.
