# Unity MCP Setup Notes

Set up Unity MCP before heavy scene and prefab work.

Recommended evaluation order:

1. Test `Unity-MCP-Roslyn-Cursor` for editor connectivity, Roslyn diagnostics, script creation, and console access.
2. Test `glade-mcp-unity` for scene, GameObject, prefab, and component operations.
3. Keep MCP operations scoped to editor automation. Runtime app code should not depend on MCP.
4. Use MCP to verify scenes, components, compilation errors, package state, and prefab wiring during implementation.

Acceptance criteria:

- Cursor can read Unity console errors.
- Cursor can inspect the active scene hierarchy.
- Cursor can create or update simple GameObjects/components.
- Cursor can trigger or observe compilation status.

