# Material Resolution

The compatibility material resolver creates native materials
from locally loaded material resources.

Texture discovery uses source material texture property names.

Normal maps are resolved through recognized property aliases.

Resolved materials are cached to reduce duplicate creation.

Native material properties are assigned independently
of original shader execution.

Per-character appearance modifications may require
independent material instances.
