from pathlib import Path
from collections import Counter
import json

report = Path("Reports/serialized-index")

data = json.loads(
    (report / "dependency-graph.json").read_text()
)

graph = {
    name: item["direct_dependencies"]
    for name, item in data.items()
}

index = 0
indices = {}
lowlinks = {}
stack = []
on_stack = set()
components = []

def strongconnect(node):
    global index

    indices[node] = index
    lowlinks[node] = index
    index += 1

    stack.append(node)
    on_stack.add(node)

    for dependency in graph[node]:

        if dependency not in indices:
            strongconnect(dependency)

            lowlinks[node] = min(
                lowlinks[node],
                lowlinks[dependency]
            )

        elif dependency in on_stack:

            lowlinks[node] = min(
                lowlinks[node],
                indices[dependency]
            )

    if lowlinks[node] == indices[node]:

        component = []

        while True:
            member = stack.pop()
            on_stack.remove(member)
            component.append(member)

            if member == node:
                break

        components.append(sorted(component))

for node in sorted(graph):
    if node not in indices:
        strongconnect(node)

components.sort(key=lambda group: (-len(group), group))

component_index = {}

for component_id, members in enumerate(components):
    for member in members:
        component_index[member] = component_id

cyclic_components = [
    members for members in components
    if len(members) > 1
    or members[0] in graph[members[0]]
]

condensed = {
    component_id: set()
    for component_id in range(len(components))
}

for source, dependencies in graph.items():

    source_id = component_index[source]

    for target in dependencies:

        target_id = component_index[target]

        if source_id != target_id:
            condensed[source_id].add(target_id)

def build_groups(root):

    visited = set()
    active = set()
    groups = []

    def visit(component_id):

        if component_id in active:
            raise RuntimeError("Condensed graph contains a cycle.")

        if component_id in visited:
            return

        active.add(component_id)

        for dependency in sorted(condensed[component_id]):
            visit(dependency)

        active.remove(component_id)
        visited.add(component_id)
        groups.append(components[component_id])

    visit(component_index[root])

    return groups

plans = {
    bundle: build_groups(bundle)
    for bundle in sorted(graph)
}

summary = {
    "total_bundles": len(graph),
    "strongly_connected_components": len(components),
    "cyclic_components": len(cyclic_components),
    "bundles_inside_cycles": sum(
        len(group) for group in cyclic_components
    ),
    "component_size_distribution": dict(
        Counter(len(group) for group in components)
    ),
    "condensed_graph_edges": sum(
        len(targets) for targets in condensed.values()
    ),
}

outputs = {
    "dependency-components.json": components,
    "dependency-cycles.json": cyclic_components,
    "dependency-load-groups.json": plans,
    "dependency-components-summary.json": summary,
}

for name, content in outputs.items():

    (report / name).write_text(
        json.dumps(content, indent=2),
        encoding="utf-8"
    )

print("========== COMPONENT SUMMARY ==========")
print(json.dumps(summary, indent=2))

print("\n========== CYCLIC COMPONENTS ==========")

for number, members in enumerate(cyclic_components, 1):

    print(f"\nCOMPONENT {number}: {len(members)} bundles")

    for member in members:
        print(" ", member)

selected = [
    "shared-characters_assets_all.bundle",
    "character-beards_assets_all.bundle",
    "character-hair-mohawk_assets_all.bundle",
    "character-marks_assets_all.bundle",
]

for bundle in selected:

    print("\n========== GROUPED LOAD PLAN ==========")
    print("Bundle:", bundle)

    groups = plans[bundle]

    for number, group in enumerate(groups, 1):

        print(f"GROUP {number}: {len(group)} bundle(s)")

        for member in group:
            print(" ", member)

print("\nDEPENDENCY_COMPONENT_ANALYSIS_COMPLETE")
