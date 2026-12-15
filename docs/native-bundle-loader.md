# Native Bundle Loader

NativeBundleLoader introduces dependency-aware loading.

BUNDLE_MANIFEST enables grouped dependency loading.

The loader validates manifest entries and local files.

Required containers remain loaded throughout inspection
or visualization.

Loaded bundles are released in reverse loading order.

RuntimeProbe centralizes cleanup during normal completion,
application shutdown and handled exceptions.

Additional failure-path and memory tests remain necessary.
