# Dependency Graph

Bundle containers are represented as nodes.

External bundle references are represented as directed edges.

The analyzed graph contains:

- 365 nodes
- 1276 deduplicated directed edges

Dependency traversal identifies the required transitive
bundle collection for a selected root.

Depth-first traversal provides a preliminary loading order.

Circular references require additional component analysis.
