# Module Boundaries

The project is split into feature modules and shared modules.

Feature modules:

- `Paving`: 2D polygon workflow on horizontal AR surfaces.
- `Fence`: 3D fence assemblies, posts, caps, infill panels, gates, wickets, components, and appearance workflow.
- `Catalog`: remote catalog of materials, textures, models, and thumbnails.
- `Pricing`: estimate API integration.
- `Capture`: photo and video capture workflows.

Shared modules:

- `Geometry`: points, polygons, area, perimeter, validation, snapping math.
- `XR`: provider-neutral surfaces, raycasts, anchors, and platform abstractions.
- `Assets`: runtime model and texture loading contracts.
- `Networking`: API, upload, retry, and offline queue contracts.
- `Persistence`: local project storage contracts.

Dependency rule:

- Domain code does not reference Unity.
- Business use cases live in each feature's `Domain/UseCases` folder.
- Feature application code is reserved for integration-facing ports, app services, and orchestration that depends on shared contracts.
- Runtime and infrastructure code adapts Unity, AR Foundation, OpenXR, Meta SDK, glTFast, storage, and networking.
- Features do not call each other directly; app-level orchestration coordinates flows.

