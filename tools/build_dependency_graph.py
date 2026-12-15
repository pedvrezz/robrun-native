from pathlib import Path
from collections import defaultdict, Counter
import json

report = Path("Reports/serialized-index")

dependencies = json.loads(
    (report / "dependencies.json").read_text()
)

bundles = json.loads(
    (report / "bundles.json").read_text()
)

graph = {item["bundle"]: set() for item in bundles}

builtin = []
unresolved = []
ambiguous = []

for item in dependencies:
    source = item["source_bundle"]
    targets = item["target_bundles"]

    if item["target_cab"].lower() == "unity default resources":
        builtin.append(item)
        continue

    if not targets:
        unresolved.append(item)
        continue

    if len(targets) > 1:
        ambiguous.append(item)
        continue

    graph[source].add(targets[0])

def resolve_order(root):
    visited = set()
    active = set()
    order = []
    cycles = []

    def visit(node, chain):
        if node in active:
            cycles.append(chain + [node])
            return

        if node in visited:
            return

        active.add(node)

        for dependency in sorted(graph.get(node, set())):
            visit(dependency, chain + [node])

        active.remove(node)
        visited.add(node)
        order.append(node)

    visit(root, [])

    return order, cycles

sizes = {
    item["bundle"]: item["size_bytes"]
    for item in bundles
}

results = {}
all_cycles = []

for bundle in sorted(graph):
    order, cycles = resolve_order(bundle)

    results[bundle] = {
        "direct_dependencies": sorted(graph[bundle]),
        "dependency_count": len(order) - 1,
        "load_order": order,
        "total_disk_bytes": sum(
            sizes.get(name, 0) for name in order
        ),
        "cycles": cycles,
    }

    all_cycles.extend(cycles)

summary = {
    "bundles": len(graph),
    "direct_edges": sum(len(items) for items in graph.values()),
    "builtin_references": len(builtin),
    "unresolved_external_references": len(unresolved),
    "ambiguous_references": len(ambiguous),
    "bundles_with_cycles": sum(
        bool(item["cycles"]) for item in results.values()
    ),
}

(report / "dependency-graph.json").write_text(
    json.dumps(results, indent=2),
    encoding="utf-8"
)

(report / "dependency-graph-summary.json").write_text(
    json.dumps(summary, indent=2),
    encoding="utf-8"
)

print("========== GRAPH SUMMARY ==========")
print(json.dumps(summary, indent=2))

selected = [
    "character-beards_assets_all.bundle",
    "character-hair-mohawk_assets_all.bundle",
    "character-marks_assets_all.bundle",
    "shared-characters_assets_all.bundle",
    "character-separeted_assets_assets_scriptableobjects_skincenter_customizercontent_characterheadsviewdescription_head_2.asset.bundle",
]

for bundle in selected:

    item = results[bundle]

    print("\n========== DEPENDENCY PLAN ==========")
    print("Bundle:", bundle)
    print("Direct dependencies:", len(item["direct_dependencies"]))
    print("Total dependencies:", item["dependency_count"])
    print("Cycles:", len(item["cycles"]))

    print(
        "Total disk size:",
        round(item["total_disk_bytes"] / 1024**2, 2),
        "MiB"
    )

    print("LOAD ORDER:")

    for index, name in enumerate(item["load_order"], 1):
        print(f"  {index:02d}. {name}")

    for cycle in item["cycles"]:
        print("CYCLE:", " -> ".join(cycle))

print("\n========== MOST DEPENDENT BUNDLES ==========")

for name, item in sorted(
    results.items(),
    key=lambda pair: pair[1]["dependency_count"],
    reverse=True
)[:10]:

    print(
        f"{item['dependency_count']:3d} | {name}"
    )

print("\nDEPENDENCY_GRAPH_COMPLETE")
