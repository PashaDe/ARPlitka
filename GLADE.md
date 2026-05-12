# AR Plitka Unity Project Context

This Unity project is an XR application for paving and fence visualization.

Architecture:

- Mobile AR targets Android and iOS through AR Foundation, ARCore, and ARKit.
- Headset MR targets Meta Quest 3 and future AR glasses through OpenXR and Meta XR.
- Paving is modeled as 2D geometry on a horizontal AR plane and rendered as a textured mesh.
- Fence products are modeled as 3D GLB assemblies made of posts, caps, infill panels, gates, wickets, hardware, and decorative components.
- Feature modules live under `Assets/_Project/Features`.
- Shared modules live under `Assets/_Project/Shared`.
- Business use cases live under each feature's `Domain/UseCases`.
- Runtime Unity adapters live under `Runtime` or `Infrastructure`.

Current priorities:

1. Restore Unity packages from `Packages/manifest.json`.
2. Add the Glade Unity bridge package from Git URL:
   `https://github.com/Glade-tool/glade-mcp-unity.git?path=/unity-bridge`
3. Create a bootstrap scene with app, XR session, plane detection, and surface selection controllers.
4. Wire AR Foundation scene objects for mobile AR.
5. Keep Quest/OpenXR support behind provider abstractions.

