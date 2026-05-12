# Paving Catalog Model

Paving catalog items should describe commercial products, not just image files.

Recommended fields:

- product id and article number;
- tile kind, such as square, brick, paver, cobblestone, or custom;
- physical format in meters, including width, height, and thickness;
- color variant name and color value;
- texture asset id for runtime loading;
- thumbnail URL for catalog UI;
- price per square meter;
- optional laying pattern metadata.

Runtime behavior:

- The polygon remains 2D in the selected horizontal plane.
- The final surface is rendered as a mesh.
- UV coordinates are based on physical tile size so the texture keeps real-world scale.
- Estimates use polygon area, tile size, waste factor, and price per square meter.

