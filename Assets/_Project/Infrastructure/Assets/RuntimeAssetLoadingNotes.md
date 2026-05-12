# Runtime Asset Loading

Use `glTFast` as the default runtime loader for `.glb` fence models.

The architect can export fence posts, gates, panels, and accessories as glTF 2.0 assets. For runtime delivery, prefer `.glb` because it packages geometry, materials, and texture references into a single file that is easier to cache, version, download, and upload.

A fence product is not limited to one model. It can be a `FenceAssembly` made of multiple GLB components:

- post cores, blocks, bricks, stones, metal posts, caps, and plugs;
- infill panels such as ranch, louver, picket, rails, and decorative parts;
- gates and wickets with their own frame, infill, hardware, and accessories;
- local transforms that describe where every component sits inside the assembly.

Implementation notes:

- Keep shared asset contracts Unity-independent.
- Download remote files into `Application.persistentDataPath`.
- Store cache metadata by asset id and version hash.
- Instantiate models through an infrastructure adapter after `glTFast` is installed.
- Apply colors and textures through feature-level appearance use cases, not directly from catalog UI.
- Keep original source files, such as Blender, 3ds Max, Maya, or FBX, outside the mobile runtime catalog and export optimized glTF assets for the app.

