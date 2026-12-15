# Shader Bundle Loading Regression

Validation date: December 15, 2026.

## Problem

ModelPreview attempted to reopen the shader bundle
after NativeBundleLoader had already loaded it.

Unity rejected the duplicate container load.

## Resolution

ModelPreview now queries NativeBundleLoader for an
existing shader bundle before attempting standalone loading.

## Regression results

| Check | Vulkan | OpenGL Core |
|---|---|---|
| Shader bundle reused | Pass | Pass |
| No duplicate loading warning | Pass | Pass |
| Character model loaded | Pass | Pass |
| Eyebrow tint applied | Pass | Pass |
| Character assembly completed | Pass | Pass |
| Camera initialized | Pass | Pass |
| Six dependencies loaded | Pass | Pass |
| Six dependencies released | Pass | Pass |

Both graphics backends completed the runtime
regression checks on Intel HD Graphics 620.

The original shader compatibility warnings remain
a separate rendering limitation.

Standalone auxiliary shader bundle lifecycle management
requires additional validation.
