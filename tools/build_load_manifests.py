from pathlib import Path
import json

ROOT = (
    Path.home()
    / "gamefiles/robrun/ROB RUN_Data"
    / "StreamingAssets/aa/StandaloneWindows64"
)

REPORT = Path("Reports/serialized-index")
OUTPUT = Path("Reports/load-manifests")

OUTPUT.mkdir(parents=True, exist_ok=True)

plans = json.loads(
    (REPORT / "dependency-load-groups.json").read_text()
)

graph = json.loads(
    (REPORT / "dependency-graph.json").read_text()
)

manifest_index = []
errors = []

for root, groups in sorted(plans.items()):

    flattened = [
        bundle
        for group in groups
        for bundle in group
    ]

    issues = []

    if len(flattened) != len(set(flattened)):
        issues.append("Duplicate bundle entries")

    if root not in flattened:
        issues.append("Root bundle missing")

    expected = set(graph[root]["load_order"])

    if set(flattened) != expected:
        issues.append("Dependency coverage mismatch")

    group_index = {
        bundle: number
        for number, group in enumerate(groups)
        for bundle in group
    }

    for bundle in flattened:

        if not (ROOT / bundle).is_file():
            issues.append(f"Missing file: {bundle}")

        for dependency in graph[bundle]["direct_dependencies"]:

            if dependency not in group_index:
                issues.append(
                    f"Missing dependency: {dependency}"
                )

            elif group_index[dependency] > group_index[bundle]:
                issues.append(
                    f"Invalid dependency order: {bundle}"
                )

    if issues:

        errors.append({
            "bundle": root,
            "issues": issues,
        })

        continue

    manifest = OUTPUT / f"{root}.manifest"

    lines = [
        "# Native bundle dependency manifest",
        "# Format: group<TAB>bundle",
    ]

    for number, group in enumerate(groups, 1):

        for bundle in group:
            lines.append(f"{number}\t{bundle}")

    manifest.write_text(
        "\n".join(lines) + "\n",
        encoding="utf-8"
    )

    manifest_index.append({
        "root_bundle": root,
        "manifest": str(manifest),
        "groups": len(groups),
        "bundles": len(flattened),
        "disk_bytes": sum(
            (ROOT / name).stat().st_size
            for name in flattened
        ),
    })

summary = {
    "expected_manifests": len(plans),
    "generated_manifests": len(manifest_index),
    "failed_manifests": len(errors),
    "validation": "PASSED" if not errors else "FAILED",
}

for name, content in {
    "manifest-index.json": manifest_index,
    "manifest-errors.json": errors,
    "manifest-summary.json": summary,
}.items():

    (OUTPUT / name).write_text(
        json.dumps(content, indent=2),
        encoding="utf-8"
    )

print("========== MANIFEST SUMMARY ==========")
print(json.dumps(summary, indent=2))

selected = [
    "shared-characters_assets_all.bundle",
    "character-beards_assets_all.bundle",
    "character-hair-mohawk_assets_all.bundle",
    "character-marks_assets_all.bundle",
]

for name in selected:

    path = OUTPUT / f"{name}.manifest"

    print("\n========== LOAD MANIFEST ==========")
    print("Root:", name)

    if path.is_file():
        print(path.read_text())
    else:
        print("MANIFEST_NOT_FOUND")

if errors:

    print("\n========== VALIDATION ERRORS ==========")

    for error in errors[:20]:
        print(error)

    raise SystemExit(1)

print("LOAD_MANIFESTS_COMPLETE")
