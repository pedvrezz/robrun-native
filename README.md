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
