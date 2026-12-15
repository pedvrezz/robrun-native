# robrun-native

Experimental native Linux support for ROB RUN.

## Status

Early development. The installation inspector is available.
No playable build yet.

## Requirements

- Linux x86_64
- C++20 compiler
- CMake 3.20+
- Ninja

## Build

    cmake -S . -B build -G Ninja
    cmake --build build

## Usage

    ./build/robrun-inspect /path/to/robrun

## Scope

Native Linux executable without Wine or Proton.

## Disclaimer

Independent project, not affiliated with Kefir.
No proprietary game files are distributed.


## Technical Documentation

- [Project Scope](docs/project-scope.md)
- [Development Environment](docs/development-environment.md)
- [Native Build Pipeline](docs/native-build.md)
- [Runtime Configuration](docs/runtime-configuration.md)
- [Standalone Bundle Loading](docs/standalone-loading.md)
- [Bundle Container Compatibility](docs/bundle-compatibility.md)
- [UnityFS Analysis](docs/unityfs-analysis.md)
- [Native Compatibility Shader](docs/native-shader.md)
- [Normal Mapping](docs/normal-mapping.md)
- [Alpha Clipping](docs/alpha-clipping.md)
- [Material Resolution](docs/material-resolution.md)
- [Material Diagnostics](docs/material-diagnostics.md)
- [Asset Type Inspection](docs/asset-type-inspection.md)
- [Typed Asset Inspection](docs/typed-asset-inspection.md)
- [Serialized Asset Architecture](docs/serialized-assets.md)
- [Global Resource Inventory](docs/asset-inventory.md)
- [Character Resource Catalog](docs/character-catalog.md)
- [Character Rigs](docs/character-rigs.md)
- [Character Appearance](docs/character-appearance.md)
- [Scalp Visibility Experiment](docs/scalp-visibility.md)
- [Bundle Dependencies](docs/bundle-dependencies.md)
- [Dependency Graph](docs/dependency-graph.md)
- [Circular Dependencies](docs/dependency-cycles.md)
- [Dependency Load Manifests](docs/load-manifests.md)
- [Native Bundle Loader](docs/native-bundle-loader.md)
- [Dependency Loader Validation](docs/dependency-loader-validation.md)
- [Shader Reference Resolution](docs/shader-reference-resolution.md)
- [Known Limitations](docs/known-limitations.md)
- [Build Troubleshooting](docs/build-troubleshooting.md)
- [Python Analysis Environment](docs/python-analysis.md)
- [Analysis Pipeline](docs/analysis-pipeline.md)

- [Development changelog](CHANGELOG.md)
- [Development roadmap](docs/roadmap.md)
