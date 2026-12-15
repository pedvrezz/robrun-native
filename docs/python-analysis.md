# Python Analysis Environment

Serialized metadata analysis uses a dedicated
Python virtual environment.

The tested environment includes Python 3.14.4,
UnityPy 1.25.4, lz4, zstandard, numpy and Pillow.

Pinned dependencies are recorded in:

    tools/requirements-analysis.txt

The dependency environment passed its package consistency check.

The analysis pipeline operates on locally available resources
and generates local metadata reports.

Raw resource files and generated inventories are not
included in the public repository.
