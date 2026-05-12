# Stage 0 And Stage 1 Start

Current state:

- The Unity package manifest is created in `Packages/manifest.json`.
- Feature and shared module assembly definitions are in place.
- Paving supports tile kind, format, color variant, texture asset id, price, and estimate data.
- Fence supports GLB-based assemblies made from multiple 3D components.
- Runtime XR skeleton exists for mobile AR and Quest/OpenXR providers.

Next Unity Editor steps:

1. Open the workspace folder as a Unity project with Unity 6.
2. Let Unity restore packages from `Packages/manifest.json`.
3. If a package version is unavailable in the selected editor, resolve it through Package Manager and then pin the resolved version.
4. Create a bootstrap scene under `Assets/_Project/App/Scenes`.
5. Add a root GameObject named `App`.
6. Add `AppBootstrapper`, `XRSessionController`, `PlaneDetectionController`, and `SurfaceSelectionController`.
7. Add AR Foundation scene objects for mobile AR after package restore: AR Session, XR Origin, AR Camera, AR Plane Manager, AR Raycast Manager, and AR Anchor Manager.
8. Add OpenXR/Meta setup for Quest 3 after package restore and platform switch.

MCP note:

No Unity MCP server is currently available in the enabled MCP server list for this Cursor workspace. Continue with code and project scaffolding now, then connect Unity MCP before heavy scene/prefab wiring.

