from pathlib import Path
from collections import Counter, defaultdict
import csv
import gc
import json
import UnityPy

ROOT = (
    Path.home()
    / "gamefiles/robrun/ROB RUN_Data"
    / "StreamingAssets/aa/StandaloneWindows64"
)

REPORT = Path("Reports/serialized-index")
REPORT.mkdir(parents=True, exist_ok=True)

bundles = sorted(ROOT.glob("*.bundle"))

records = []
cab_index = defaultdict(list)
global_types = Counter()
errors = []

for index, path in enumerate(bundles, 1):

    print(
        f"[{index}/{len(bundles)}] {path.name}",
        flush=True
    )

    try:
        env = UnityPy.load(str(path))
        objects = list(env.objects)

        types = Counter(obj.type.name for obj in objects)
        global_types.update(types)

        files = {}

        for obj in objects:
            asset_file = obj.assets_file
            files[id(asset_file)] = asset_file

        serialized_files = []

        for asset_file in files.values():

            cab = asset_file.name

            externals = [
                str(getattr(ref, "path", ""))
                for ref in getattr(asset_file, "externals", [])
            ]

            serialized_files.append({
                "cab": cab,
                "unity_version": str(asset_file.unity_version),
                "external_references": externals,
            })

            if path.name not in cab_index[cab]:
                cab_index[cab].append(path.name)

        records.append({
            "bundle": path.name,
            "size_bytes": path.stat().st_size,
            "object_count": len(objects),
            "object_types": dict(types),
            "serialized_files": serialized_files,
        })

        print(
            f"  Objects: {len(objects)}"
            f" | Meshes: {types['Mesh']}"
            f" | Textures: {types['Texture2D']}"
            f" | Materials: {types['Material']}",
            flush=True
        )

        del objects
        del env
        files.clear()

    except Exception as error:

        errors.append({
            "bundle": path.name,
            "error": str(error),
        })

        print("ERROR:", error, flush=True)

    gc.collect()

dependencies = []

for record in records:

    for source in record["serialized_files"]:

        for reference in source["external_references"]:

            target_cab = reference.replace("\\", "/").split("/")[-1]
            targets = cab_index.get(target_cab, [])

            dependencies.append({
                "source_bundle": record["bundle"],
                "source_cab": source["cab"],
                "target_cab": target_cab,
                "target_bundles": targets,
                "resolved": bool(targets),
            })

summary = {
    "total_bundles": len(bundles),
    "inspected_bundles": len(records),
    "failed_bundles": len(errors),
    "serialized_files": len(cab_index),
    "serialized_objects": sum(global_types.values()),
    "object_types": dict(global_types.most_common()),
    "dependency_references": len(dependencies),
    "resolved_references": sum(
        item["resolved"] for item in dependencies
    ),
    "unresolved_references": sum(
        not item["resolved"] for item in dependencies
    ),
}

outputs = {
    "bundles.json": records,
    "cab-index.json": dict(cab_index),
    "dependencies.json": dependencies,
    "errors.json": errors,
    "summary.json": summary,
}

for filename, data in outputs.items():

    (REPORT / filename).write_text(
        json.dumps(data, indent=2, ensure_ascii=False),
        encoding="utf-8"
    )

with (REPORT / "dependencies.csv").open(
    "w", newline="", encoding="utf-8"
) as file:

    writer = csv.DictWriter(
        file,
        fieldnames=[
            "source_bundle",
            "source_cab",
            "target_cab",
            "target_bundles",
            "resolved",
        ],
    )

    writer.writeheader()

    for item in dependencies:
        writer.writerow({
            **item,
            "target_bundles": ";".join(item["target_bundles"]),
        })

print("\n========== GLOBAL SUMMARY ==========")
print(json.dumps(summary, indent=2))

print("\n========== CHARACTER DEPENDENCIES ==========")

selected = {
    "character-beards_assets_all.bundle",
    "character-hair-mohawk_assets_all.bundle",
    "character-marks_assets_all.bundle",
    "shared-characters_assets_all.bundle",
    "character-separeted_assets_assets_scriptableobjects_skincenter_customizercontent_characterheadsviewdescription_head_2.asset.bundle",
}

for item in dependencies:

    if item["source_bundle"] in selected:

        targets = ", ".join(item["target_bundles"])

        print(
            item["source_bundle"],
            "->",
            targets or "UNRESOLVED",
            "|",
            item["target_cab"],
        )

print("\nSERIALIZED_INDEX_COMPLETE")
