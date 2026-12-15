# Build Troubleshooting

A previous AssetTypeInspector build failed with
CSharp compiler error CS0136.

A conflicting local texture variable declaration
was corrected by renaming the material texture variable.

The subsequent IL2CPP build completed successfully.

Build verification should include the process exit code,
compiler diagnostics and generated GameAssembly.so timestamp.

The presence of an older executable alone does not
demonstrate that a new build succeeded.
