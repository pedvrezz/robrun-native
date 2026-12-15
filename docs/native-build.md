# Native Build Pipeline

The laboratory uses Unity batch mode to produce native
Linux IL2CPP executables.

The build entry point is LinuxBuild.Build.

Example build command:

    Unity -batchmode -nographics -quit -job-worker-count 2 -projectPath "$PWD" -buildTarget Linux64 -executeMethod LinuxBuild.Build -logFile build.log

Expected build artifacts:

- NativeProbe.x86_64
- GameAssembly.so

Successful builds must return exit code zero.

The matching Unity editor, Linux IL2CPP build support,
compatible system libraries and configured laboratory
project are required.

The repository contains runtime source files, but is not
yet a fully self-contained Unity project.

The dependency-aware runtime build completed successfully
on December 15, 2026.
