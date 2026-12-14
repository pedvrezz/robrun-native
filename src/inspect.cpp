#include <filesystem>
#include <iostream>

namespace fs = std::filesystem;

int main(int argc, char** argv)
{
    if (argc != 2) {
        std::cerr << "Usage: robrun-inspect <game-directory>\n";
        return 1;
    }

    const fs::path root = argv[1];

    if (!fs::is_directory(root)) {
        std::cerr << "Invalid game directory\n";
        return 1;
    }

    const fs::path required[] = {
        "ROB RUN.exe",
        "UnityPlayer.dll",
        "GameAssembly.dll",
        "ROB RUN_Data/globalgamemanagers",
        "ROB RUN_Data/il2cpp_data/Metadata/global-metadata.dat"
    };

    bool valid = true;

    for (const auto& path : required) {
        const bool found = fs::is_regular_file(root / path);

        std::cout << (found ? "[ok] " : "[missing] ")
                  << path.string() << '\n';

        valid &= found;
    }

    std::size_t bundles = 0;
    std::size_t libraries = 0;

    for (const auto& entry : fs::recursive_directory_iterator(root)) {
        if (!entry.is_regular_file())
            continue;

        const auto ext = entry.path().extension();

        if (ext == ".bundle")
            ++bundles;
        else if (ext == ".dll")
            ++libraries;
    }

    std::cout << "\nAsset bundles: " << bundles
              << "\nWindows libraries: " << libraries
              << "\nInstallation: "
              << (valid ? "valid" : "incomplete")
              << '\n';

    return valid ? 0 : 1;
}
