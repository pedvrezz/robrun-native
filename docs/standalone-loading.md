# Standalone Bundle Loading

Standalone mode opens a local Unity asset bundle using
AssetBundle.LoadFromFile.

The runtime enumerates public asset names and scene paths.

Example:

    env -u BUNDLE_MANIFEST BUNDLE_PATH="/path/to/local.bundle" ./NativeProbe.x86_64 -batchmode -nographics -logFile standalone.log

Standalone loading provides the baseline for
dependency-aware compatibility experiments.

Successful container loading does not guarantee
complete object compatibility.
