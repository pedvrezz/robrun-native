import struct
from pathlib import Path
from collections import Counter

root = Path.home() / "gamefiles/robrun"
bundles = sorted(root.rglob("*.bundle"))

formats = Counter()
versions = Counter()
compression = Counter()
errors = []

def read_string(stream):
    data = bytearray()
    while True:
        char = stream.read(1)
        if not char:
            raise EOFError("Unexpected end of file")
        if char == b"\0":
            return data.decode("utf-8")
        data.extend(char)

for path in bundles:
    try:
        with path.open("rb") as stream:
            signature = read_string(stream)

            if signature != "UnityFS":
                raise ValueError(signature)

            version = struct.unpack(">I", stream.read(4))[0]
            engine = read_string(stream)
            revision = read_string(stream)

            size, compressed, uncompressed, flags = struct.unpack(
                ">QIII", stream.read(20)
            )

            formats[(signature, version)] += 1
            versions[revision] += 1
            compression[flags & 0x3F] += 1

            if size != path.stat().st_size:
                errors.append((path.name, "Size mismatch"))

    except Exception as error:
        errors.append((path.name, str(error)))

print("=== BUNDLES ===")
print("Total:", len(bundles))

print("\n=== FORMATS ===")
for key, count in formats.items():
    print(key, count)

print("\n=== UNITY VERSIONS ===")
for key, count in versions.items():
    print(key, count)

print("\n=== METADATA COMPRESSION ===")
names = {0: "None", 1: "LZMA", 2: "LZ4", 3: "LZ4HC"}
for key, count in compression.items():
    print(names.get(key, key), count)

print("\n=== TOTAL SIZE ===")
print(f"{sum(p.stat().st_size for p in bundles) / 1024**3:.2f} GiB")

print("\n=== ERRORS ===")
print("Total:", len(errors))
for error in errors[:20]:
    print(*error)
