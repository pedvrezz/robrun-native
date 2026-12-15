# Analysis Pipeline

The current analysis workflow consists of:

1. Bundle container compatibility scanning.
2. Public asset and scene path enumeration.
3. Global asset indexing.
4. Character resource categorization.
5. Serialized object metadata inspection.
6. CAB identifier mapping.
7. External reference resolution.
8. Dependency graph construction.
9. Strongly connected component analysis.
10. Grouped manifest generation.
11. Native dependency-aware inspection.

Each stage produces information consumed by later stages.

Metadata classification and runtime compatibility
must be evaluated independently.
