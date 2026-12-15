#!/usr/bin/env python3

import csv
import json
import re
from pathlib import Path
from collections import Counter

ROOT = Path(__file__).resolve().parent.parent
LOGS = ROOT / "Reports" / "bundle-tests"
OUTPUT = ROOT / "Reports" / "asset-index"

OUTPUT.mkdir(parents=True, exist_ok=True)

with (LOGS / "results.csv").open(newline="") as file:
    expected = {
        row["bundle"]: row
        for row in csv.DictReader(file)
    }

TEXTURE_EXTENSIONS = {
    ".png", ".tga", ".dds", ".jpg", ".jpeg",
    ".psd", ".exr", ".tif", ".tiff"
}

def classify(path, kind):
    if kind == "scene":
        return "scene"

    suffix = Path(path).suffix.lower()

    if suffix in TEXTURE_EXTENSIONS:
        return "texture_candidate"

    if suffix in {".fbx", ".obj", ".mesh"}:
        return "model_candidate"

    return {
        ".mat": "material_candidate",
        ".prefab": "prefab_candidate",
        ".anim": "animation_candidate",
        ".controller": "animator_candidate",
        ".overridecontroller": "animator_candidate",
        ".avatar": "avatar_candidate",
        ".mask": "avatar_mask_candidate",
        ".shader": "shader_candidate",
        ".shadergraph": "shader_candidate",
        ".shadersubgraph": "shader_subgraph_candidate",
        ".hlsl": "shader_include_candidate",
        ".compute": "compute_shader_candidate",
        ".spriteatlas": "sprite_atlas_candidate",
        ".asset": "unresolved_asset",
        ".wav": "audio_candidate",
        ".ogg": "audio_candidate",
        ".mp3": "audio_candidate",
        ".bank": "audio_bank_candidate",
        ".json": "configuration_candidate",
        ".xml": "configuration_candidate"
    }.get(suffix, "other")


def character_related(bundle, path):
    name = (bundle + "/" + path).lower()

    return any(term in name for term in (
        "character", "skincenter", "customizer",
        "customization", "avatar", "tattoo",
        "eyebrow", "eyelash", "beard", "makeup",
        "faceanimation", "skeleton"
    ))


def category(bundle, path):
    name = path.lower()
    full = (bundle + "/" + path).lower()

    if "shader" in name:
        return "shaders"

    if "/ui/" in name or bundle.startswith("ui-"):
        return "interface"

    if "customizercontent" in name:
        return "customization"

    if character_related(bundle, path):
        return "character"

    if "vehicle" in full or "helicopter" in full:
        return "vehicle"

    if "weapon" in full:
        return "equipment"

    if "animation" in full:
        return "animation"

    if "wwise" in full or "/audio/" in full:
        return "audio"

    if "environment" in full or "terrain" in full:
        return "environment"

    if "location" in full:
        return "location"

    return "other"


entries = []
issues = []
seen_bundles = set()

for logfile in sorted(LOGS.glob("*.log")):
    content = logfile.read_text(errors="replace")

    match = re.search(
        r"^Bundle:\s*(.+)$",
        content,
        re.MULTILINE
    )

    if not match:
        issues.append(f"Missing bundle name: {logfile.name}")
        continue

    bundle = match.group(1).strip()

    if bundle in seen_bundles:
        issues.append(f"Duplicate bundle log: {bundle}")
        continue

    seen_bundles.add(bundle)

    reference = expected.get(bundle)

    if reference is None:
        issues.append(f"Unknown bundle: {bundle}")
        continue

    assets = re.findall(
        r"^ASSET:\s*(.+)$",
        content,
        re.MULTILINE
    )

    scenes = re.findall(
        r"^SCENE:\s*(.+)$",
        content,
        re.MULTILINE
    )

    if len(assets) != int(reference["assets"]):
        issues.append(f"Asset count mismatch: {bundle}")

    if len(scenes) != int(reference["scenes"]):
        issues.append(f"Scene count mismatch: {bundle}")

    if reference["status"] != "OK":
        issues.append(f"Bundle not validated: {bundle}")

    for kind, paths in (
        ("asset", assets),
        ("scene", scenes)
    ):
        for path in paths:
            path = path.strip()

            lod = re.search(
                r"[_-]lod(\d+)(?:[_.-]|$)",
                path,
                re.IGNORECASE
            )

            entries.append({
                "bundle": bundle,
                "path": path,
                "kind": kind,
                "candidate_type": classify(path, kind),
                "category": category(bundle, path),
                "character_related": character_related(bundle, path),
                "extension": Path(path).suffix.lower(),
                "lod": int(lod.group(1)) if lod else None,
                "bundle_status": reference["status"],
                "object_type": None,
                "dependencies": None,
                "object_load_status": "not_tested"
            })

for bundle in sorted(set(expected) - seen_bundles):
    issues.append(f"Missing bundle log: {bundle}")

fields = [
    "bundle",
    "path",
    "kind",
    "candidate_type",
    "category",
    "character_related",
    "extension",
    "lod",
    "bundle_status",
    "object_type",
    "dependencies",
    "object_load_status"
]

def write_csv(filename, rows):
    with (OUTPUT / filename).open("w", newline="") as file:
        writer = csv.DictWriter(file, fieldnames=fields)
        writer.writeheader()
        writer.writerows(rows)

characters = [
    entry for entry in entries
    if entry["character_related"]
]

summary = {
    "expected_bundles": len(expected),
    "indexed_bundles": len(seen_bundles),
    "asset_entries": sum(
        e["kind"] == "asset" for e in entries
    ),
    "scene_entries": sum(
        e["kind"] == "scene" for e in entries
    ),
    "unique_paths": len({
        e["path"] for e in entries
    }),
    "character_related_entries": len(characters),
    "categories": dict(Counter(
        e["category"] for e in entries
    )),
    "candidate_types": dict(Counter(
        e["candidate_type"] for e in entries
    )),
    "issues": issues,
    "validation": "PASSED" if not issues else "FAILED"
}

write_csv("global-assets.csv", entries)
write_csv("character-assets.csv", characters)

with (OUTPUT / "global-assets.json").open("w") as file:
    json.dump(entries, file, indent=2)

with (OUTPUT / "summary.json").open("w") as file:
    json.dump(summary, file, indent=2)

print(json.dumps(summary, indent=2))

if issues:
    raise SystemExit(1)
