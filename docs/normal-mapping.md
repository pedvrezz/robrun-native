# Normal Mapping

The second compatibility shader implementation introduces
tangent-space normal mapping.

Vertex normals and tangents are transformed into world space.

Bitangents are calculated using the cross product
and tangent handedness.

Sampled normal maps are unpacked and their XY components
are scaled by the configured normal strength.

The resulting normal is transformed into world space
for diffuse illumination.

Normal mapping remains optional per material.
