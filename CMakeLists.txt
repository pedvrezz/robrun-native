cmake_minimum_required(VERSION 3.20)

project(robrun-native VERSION 0.1.0 LANGUAGES CXX)

set(CMAKE_CXX_STANDARD 20)
set(CMAKE_CXX_STANDARD_REQUIRED ON)
set(CMAKE_CXX_EXTENSIONS OFF)

add_executable(robrun-inspect src/inspect.cpp)

target_compile_options(robrun-inspect PRIVATE
    -Wall
    -Wextra
    -Wpedantic
)
