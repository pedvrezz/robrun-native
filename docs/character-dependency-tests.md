# Character Dependency Tests

Experiment date: December 15, 2026.

The automated test suite evaluated character-related bundles
using both public asset path inspection and typed asset loading.

| Metric | Result |
|---|---:|
| Selected bundles | 33 |
| Executed tests | 66 |
| Inspections returning objects | 10 |
| Inspections returning no objects | 56 |
| Bundles returning objects | 5 |
| Bundles returning no objects | 28 |
| Total execution time | 152.026 seconds |

No container loading failures, timeouts or lifecycle
mismatches were reported by the test runner.

Successful inspections returned 452 objects through
public asset path enumeration.

Object distribution:

- Mesh: 236
- Texture2D: 132
- GameObject: 48
- Material: 34
- Avatar: 2

Dependency loading alone did not resolve every
character customization resource.
