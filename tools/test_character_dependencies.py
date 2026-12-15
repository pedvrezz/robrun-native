from pathlib import Path
from collections import Counter
import subprocess
import os
import json
import csv
import re
import time

LAB = Path.home() / "projetos/unity-lab/native-test"

BUNDLES = (
    Path.home()
    / "gamefiles/robrun/ROB RUN_Data"
    / "StreamingAssets/aa/StandaloneWindows64"
)

MANIFESTS = LAB / "Reports/load-manifests"
REPORT = LAB / "Reports/dependency-character-tests"
LOGS = REPORT / "logs"
PLAYER = LAB / "Build/Linux/NativeProbe.x86_64"

LOGS.mkdir(parents=True, exist_ok=True)

if not PLAYER.is_file():
    raise SystemExit("Native runtime not found.")

patterns = [
    "character-beards_assets_all.bundle",
    "character-hair-*_assets_all.bundle",
    "character-fhair-*_assets_all.bundle",
    "character-marks_assets_all.bundle",
    "*characterheadsviewdescription_head_*.bundle",
    "*characterfheadsviewdescription_f_head_*.bundle",
    "*character__sharedsources.bundle",
    "*woman_materials_makeup.bundle",
    "*man_materials_tattoo.bundle",
    "*woman_materials_tattoo.bundle",
    "shared-characters_assets_all.bundle",
]

selected = set()

for pattern in patterns:
    selected.update(BUNDLES.glob(pattern))

selected = sorted(selected)

if not selected:
    raise SystemExit("No matching bundles found.")

(REPORT / "selected-bundles.txt").write_text(
    "\n".join(p.name for p in selected) + "\n"
)

def number(text, key):
    match = re.search(
        rf"^{re.escape(key)}:\s*(\d+)",
        text,
        re.MULTILINE,
    )
    return int(match.group(1)) if match else None

def run_test(bundle, mode):

    manifest = MANIFESTS / f"{bundle.name}.manifest"
    log = LOGS / f"{bundle.name}.{mode}.log"

    result = {
        "bundle": bundle.name,
        "mode": mode,
    }

    if not manifest.is_file():
        result["status"] = "MANIFEST_MISSING"
        return result

    env = os.environ.copy()

    for key in list(env):
        if (
            key.startswith("INSPECT_")
            or key.startswith("CHARACTER_")
            or key in {
                "LD_LIBRARY_PATH",
                "MODEL_PATH",
                "MATERIAL_PATH",
                "ASSET_FILTER",
                "ASSEMBLE_CHARACTER",
                "DISABLE_BALD",
                "BUNDLE_PATH",
                "BUNDLE_MANIFEST",
            }
        ):
            env.pop(key, None)

    env["BUNDLE_PATH"] = str(bundle)
    env["BUNDLE_MANIFEST"] = str(manifest)

    if mode == "paths":
        env["INSPECT_ASSET_TYPES"] = "1"
    else:
        env["INSPECT_TYPED_ASSETS"] = "1"

    command = [
        "timeout", "-k", "10s", "180s",
        "nice", "-n", "10",
        "ionice", "-c", "2", "-n", "7",
        str(PLAYER),
        "-batchmode",
        "-nographics",
        "-logFile", str(log),
    ]

    log.unlink(missing_ok=True)

    start = time.monotonic()

    process = subprocess.run(
        command,
        env=env,
        cwd=LAB,
        stdout=subprocess.DEVNULL,
        stderr=subprocess.STDOUT,
    )

    elapsed = time.monotonic() - start

    text = (
        log.read_text(errors="replace")
        if log.exists()
        else ""
    )

    expected = number(text, "DEPENDENCY_EXPECTED")
    loaded = number(text, "DEPENDENCY_LOADED_COUNT")

    unloaded = len(re.findall(
        r"^DEPENDENCY_UNLOADED:",
        text,
        re.MULTILINE,
    ))

    objects = Counter(re.findall(
        r"^INSPECT_OBJECT:.*\|\s*Type:\s*(.+)$",
        text,
        re.MULTILINE,
    ))

    typed_counts = [
        int(value)
        for value in re.findall(
            r"^TYPED_COUNT:.*\bValid:\s*(\d+)",
            text,
            re.MULTILINE,
        )
    ]

    complete = (
        "ASSET_INSPECTION_COMPLETE" in text
        if mode == "paths"
        else bool(typed_counts)
    )

    result.update({
        "exit_code": process.returncode,
        "seconds": round(elapsed, 3),
        "groups": number(text, "DEPENDENCY_GROUPS"),
        "expected_bundles": expected,
        "loaded_bundles": loaded,
        "unloaded_bundles": unloaded,
        "load_time_ms": number(
            text, "DEPENDENCY_LOAD_TIME_MS"
        ),
        "paths": number(text, "INSPECT_PATH_COUNT"),
        "objects": number(
            text, "INSPECT_OBJECT_COUNT"
        ),
        "empty_paths": number(
            text, "INSPECT_EMPTY_COUNT"
        ),
        "failed_paths": number(
            text, "INSPECT_FAILED_COUNT"
        ),
        "typed_objects": (
            sum(typed_counts)
            if typed_counts else None
        ),
        "object_types": dict(objects),
        "missing_script_warning": bool(re.search(
            r"referenced script.*missing|missing.*script",
            text,
            re.IGNORECASE,
        )),
        "log": str(log),
    })

    if process.returncode in (124, 137):
        result["status"] = "TIMEOUT_OR_KILLED"

    elif process.returncode != 0:
        result["status"] = "FAILED"

    elif "DEPENDENCY_LOAD_COMPLETE" not in text:
        result["status"] = "LOAD_INCOMPLETE"

    elif loaded != expected or loaded != unloaded:
        result["status"] = "LIFECYCLE_MISMATCH"

    elif "DEPENDENCY_UNLOAD_COMPLETE" not in text:
        result["status"] = "CLEANUP_INCOMPLETE"

    elif not complete:
        result["status"] = "INSPECTION_UNVERIFIED"

    elif (result["failed_paths"] or 0) > 0:
        result["status"] = "PARTIAL"

    elif mode == "paths" and (
        result["objects"] or 0
    ) == 0:
        result["status"] = "NO_OBJECTS"

    elif mode == "typed" and sum(typed_counts) == 0:
        result["status"] = "NO_OBJECTS"

    else:
        result["status"] = "PASSED"

    return result

results = []

def save_reports():
    (REPORT / "results.json").write_text(
        json.dumps(results, indent=2)
    )

    columns = sorted({
        key
        for row in results
        for key in row
        if key != "object_types"
    })

    with (REPORT / "results.csv").open(
        "w", newline=""
    ) as handle:

        writer = csv.DictWriter(
            handle,
            fieldnames=columns,
            extrasaction="ignore",
        )

        writer.writeheader()
        writer.writerows(results)

print("========== CHARACTER DEPENDENCY TESTS ==========")
print("Selected bundles:", len(selected))
print("Planned tests:", len(selected) * 2)

for index, bundle in enumerate(selected, 1):

    print(
        f"\n[{index}/{len(selected)}] {bundle.name}",
        flush=True,
    )

    for mode in ("paths", "typed"):

        result = run_test(bundle, mode)
        results.append(result)

        save_reports()

        print(
            " ",
            mode,
            "| Status:", result["status"],
            "| Loaded:", result.get("loaded_bundles"),
            "| Objects:", result.get("objects"),
            "| Typed:", result.get("typed_objects"),
            "| Seconds:", result.get("seconds"),
            flush=True,
        )

statuses = Counter(
    row["status"] for row in results
)

object_types = Counter()

for result in results:
    object_types.update(
        result.get("object_types", {})
    )

summary = {
    "bundles": len(selected),
    "tests": len(results),
    "statuses": dict(statuses),
    "object_types": dict(object_types),
    "total_seconds": round(sum(
        row.get("seconds", 0)
        for row in results
    ), 3),
}

(REPORT / "summary.json").write_text(
    json.dumps(summary, indent=2)
)

print("\n========== FINAL SUMMARY ==========")
print(json.dumps(summary, indent=2))

print("\n========== SUCCESSFUL OBJECT INSPECTIONS ==========")

for row in results:
    if row["status"] == "PASSED":
        print(
            row["bundle"],
            row["mode"],
            row.get("objects"),
            row.get("typed_objects"),
        )

print("\n========== UNRESOLVED TESTS ==========")

for row in results:
    if row["status"] != "PASSED":
        print(
            row["bundle"],
            row["mode"],
            row["status"],
        )

print("\nCHARACTER_DEPENDENCY_TESTS_COMPLETE")
