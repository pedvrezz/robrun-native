# Architecture

## Original build

- Unity 6000.3.29f1
- IL2CPP
- Windows x86_64
- PE32+ binaries
- Unity Addressables
- Direct3D dependencies

## Dependencies

- Audiokinetic Wwise
- Epic Online Services
- Steamworks
- ENet
- SQLite
- Zstandard
- WebP
- Intel TBB
- Unity Burst

## Native Linux target

The project targets ELF x86_64 executables without Wine
or Proton.

The main limitation is the lack of original game source
code. Windows binaries cannot be rebuilt using the
Linux IL2CPP toolchain directly.

Official online service and anti-cheat integration
requires developer support.

## Development environment

- GCC 15
- Clang 21
- CMake 4
- Ninja
- Vulkan 1.4
- SDL3
