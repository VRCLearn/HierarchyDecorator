# HierarchyDecorator

Find an object, check a component, or switch scenes without leaving the Unity Hierarchy. HierarchyDecorator is an Editor-only tool by VRCLearn. [ProjectDecorator](https://github.com/VRCLearn/ProjectDecorator) uses the same control layout and palette in the Project window. Each package works on its own.

## Install

Use Unity **2022.3 or newer**. Install one copy per project.

- For the latest published version, add the [VPM repository](https://vrclearn.github.io/HierarchyDecorator/) to VCC or ALCOMD, or import the UnityPackage from [Releases](https://github.com/VRCLearn/HierarchyDecorator/releases).
- For the development version described here, use **Package Manager → Add package from git URL** with `https://github.com/VRCLearn/HierarchyDecorator.git#main`.

The redesigned edition starts with a new settings file. It does not import earlier settings, remove other packages or change existing scene objects on installation. If switching from a previous Assets installation, remove the previous package before importing this edition. Keep a backup of your project and personal settings.

## Navigate

- **Drag a scene object onto the top bar** to bookmark it. Drop several objects together or drag a bookmark to reorder. Click to select and ping. Right-click for actions, or middle-click to remove the bookmark. A bookmark never deletes the object.
- **Narrow window?** Open **»** to filter bookmarks. Objects in closed scenes remain listed. Reopen the scene to make them available again. Save new scenes before closing to give bookmarks persistent identities.
- **Click the magnifier** to use the native Hierarchy search. Press Escape to return to the toolbar. The native Create control stays on the left.
- **Click the collapse button** to close all branches. Shift-click to isolate the selected branch.
- **Click a scene name** to search project scenes. Star frequently used scenes to keep them at the top. Choosing a loaded scene activates it. Choosing a new one replaces the source scene and prompts for any unsaved changes there. Other open scenes stay loaded.

## Organize

**Alt-click an object row** for the palette. Hover to preview a color, click to apply, or hold Alt while choosing it to include descendants. Nested regions keep their own indentation bands. Choose **Folder** or **Divider** to group rows visually without adding components, renaming objects or changing parents. The default heading prefix is `---`.

Use **+** to add a color or choose a project texture. Export and import custom swatches in **Visual → Palette**. A palette stores color values and texture GUIDs. The destination project must already contain a referenced texture with the same GUID.

Use the Visual tab for solid, dashed or dotted branch guides, alternating rows and a minimal mode that shows details only on hover or selection.

## Edit in place

- Click the rightmost checkbox to toggle one object. Shift-click a selected object to apply its new state to the selection. Enable swipe mode to toggle rows as you drag. Limit the gesture by starting state, depth or selection.
- Click a component icon to toggle an Inspector-enabled component. Stacked icons act on the matching components. **Alt-click** to inspect, edit and pin a floating inspector. **Right-click** to hide a component type. Restore it in **Components → Hidden Types**.
- Turn on tags and layers in **Components**. Applying a layer to children is optional. VRChat and Modular Avatar icons are supported when the associated SDKs are present.
- **Hover shortcuts** start off. Enable them in General and point at an object in the focused Hierarchy.

| Key | Action |
| --- | --- |
| A | Toggle active state |
| F | Frame the object in Scene view |
| D / Shift+D | Set or clear the default parent |
| E / Shift+E | Toggle or isolate the branch |
| Ctrl/Cmd+Shift+E | Collapse all branches |
| X | Delete with confirmation, when separately enabled |

## Personal settings and scene edits

Open **Tools → UnityDecorator → HierarchyDecorator → Settings** or **Preferences → HierarchyDecorator**. Choose automatic language detection, English, Japanese, Korean, Traditional Chinese or Simplified Chinese. Restore defaults resets display and input options while keeping bookmarks and palette entries.

Row colors, grouping, object bookmarks and display options live in `UserSettings/HierarchyDecorator.asset`. Scene bookmarks use per-project Editor preferences. **Changing a Unity object icon, active state, component, tag or layer edits the actual object.** Use Unity Undo to revert changes. The package adds no runtime assembly.

## License

Choose [MIT](LICENSE-MIT.md) or [Apache-2.0](LICENSE-APACHE.md) for the current implementation. See [LICENSE.md](LICENSE.md) and [NOTICE.md](NOTICE.md) for scope. [Historical releases](https://github.com/VRCLearn/HierarchyDecorator/blob/main/Documentation~/History.md) keep their own license terms.
