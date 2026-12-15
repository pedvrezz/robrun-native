# Alpha Clipping

The compatibility shader supports optional alpha clipping.

Sampled base texture alpha is compared against a
configurable cutoff.

The material resolver identifies potential cutout materials
using names associated with eyebrows, eyelashes,
beards and transparent geometry.

The classification heuristic remains experimental.

Alpha clipping is not equivalent to full alpha blending
or physically accurate hair rendering.
