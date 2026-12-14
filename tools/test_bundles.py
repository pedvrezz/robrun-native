import os
import re
import csv
import subprocess
from pathlib import Path

project = Path.home() / "projetos/unity-lab/native-test"
root = Path.home() / "gamefiles/robrun"
player = project / "Build/Linux/NativeProbe.x86_64"
logs = project / "Reports/bundle-tests"

logs.mkdir(parents=True, exist_ok=True)

bundles = sorted(root.rglob("*.bundle"))
results = []

env = os.environ.copy()
env.pop("LD_LIBRARY_PATH", None)

for i, bundle in enumerate(bundles, 1):
    logfile = logs / f"{i:03d}.log"
    env["BUNDLE_PATH"] = str(bundle)

    assets = 0
    scenes = 0

    try:
        process = subprocess.run(
            [
                str(player),
                "-batchmode",
                "-nographics",
                "-logFile", str(logfile)
            ],
            env=env,
            cwd=player.parent,
            stdout=subprocess.DEVNULL,
            stderr=subprocess.DEVNULL,
            timeout=60
        )

        log = logfile.read_text(errors="replace") if logfile.exists() else ""

        status = (
            "OK"
            if process.returncode == 0 and "BUNDLE_LOAD_SUCCESS" in log
            else "FAILED"
        )

        a = re.search(r"Asset count: (\d+)", log)
        s = re.search(r"Scene count: (\d+)", log)

        assets = int(a.group(1)) if a else 0
        scenes = int(s.group(1)) if s else 0

    except subprocess.TimeoutExpired:
        status = "TIMEOUT"

    results.append([
        bundle.name,
        status,
        assets,
        scenes,
        bundle.stat().st_size
    ])

    print(
        f"[{i}/{len(bundles)}] {status} "
        f"assets={assets} scenes={scenes} {bundle.name}",
        flush=True
    )

    with (logs / "results.csv").open("w", newline="") as f:
        writer = csv.writer(f)
        writer.writerow(["bundle", "status", "assets", "scenes", "bytes"])
        writer.writerows(results)

print("\n=== SUMMARY ===")
print("Total:", len(results))
print("Loaded:", sum(r[1] == "OK" for r in results))
print("Failed:", sum(r[1] == "FAILED" for r in results))
print("Timeout:", sum(r[1] == "TIMEOUT" for r in results))
print("Assets:", sum(r[2] for r in results))
print("Scenes:", sum(r[3] for r in results))
