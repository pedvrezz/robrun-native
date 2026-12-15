# Dependency Load Manifests

Manifest entries contain a positive group identifier
followed by a tab and a bundle filename.

Validation checks include:

- Root bundle presence
- Duplicate entries
- Dependency coverage
- Local file existence
- Inter-group ordering

All 365 generated manifests passed validation.

Members of circular components share a logical loading group.

Runtime inspection begins after required containers
have been opened.
