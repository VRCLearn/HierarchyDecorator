# HierarchyDecorator 1.x changelog

## [1.6.0] - 2026-11-26

### Added

- Click a scene name in the Hierarchy to open a searchable scene selector. Bookmark frequently used scenes, see the source and other loaded scenes, and search by name or folder path.
- Replace one scene while preserving other open scenes and their order. Selecting an already loaded scene activates it. Unsaved changes in the scene being replaced use Unity's save prompt.
- Show or hide the branch-collapse button and scene selector independently in General settings.
- Restore default settings from the settings header beside the GitHub button, with confirmation before applying.

### Changed

- Match scene selector rows to the native Hierarchy row height and fit the popup height to the scene list.
- Reuse resolved component icon and stack data within each row and cache overflow labels to reduce repeated drawing work.

### Removed

- Remove the redundant Tools command and Shift+E shortcut for collapsing other branches. The Hierarchy toolbar button remains available.

## [1.5.1] - 2026-11-25

### Changed

- Reduce Hierarchy repaint work by reusing component lists and icon data, avoiding repeated ancestor checks, and batching pixel-aligned dashed and dotted guides.
- Update the branch-collapse button's layout and tooltip when they change. Skip component cache rebuilds for unrelated asset imports.
- In Unity 2022.3.22f1 tests with 40 visible rows, median Hierarchy repaint time fell by 32–58% and managed allocations in the plugin's row callbacks fell by 92–94% compared with 1.5.0.

## [1.5.0] - 2026-11-24

### Added

- Alt-click a component icon to open a quick inspector. Click the pin or drag the title bar to keep the window open while working elsewhere.
- Use the Hierarchy toolbar button to fold other branches around the selection, or press Shift+E over a row. Double-click the toolbar button to fold all object branches and show the loaded scene roots.
- Set a per-row component icon limit. Hover over the overflow indicator to see which components are hidden.

### Changed

- Redraw Hierarchy guides as continuous branches. Direct links and ancestor guides have independent styles and default to solid and dashed lines respectively.
- Use one default layout with Hierarchy guides enabled and Tag, Layer, and alternating backgrounds hidden.
- Import compatible Wooshii settings automatically when detected and keep the Hierarchy guide toggle.

### Fixed

- Inset left-aligned Hierarchy headings so their position still shows the object's nesting level.

## [1.4.0] - 2026-11-24

### Added

- Click a GameObject's icon or Alt-click its Hierarchy row to open the decoration palette. Hover over a color or icon to preview it. Selecting an option applies it and closes the palette.
- Choose a row color, or hold Alt to also tint its Hierarchy region. Add reusable colors with the plus button. Confirming removal of a custom color clears all of its row and region assignments in the project.
- Choose a preset object icon or use the icon plus button to apply a project texture through Unity's picker. Unity stores the icon with the scene or prefab and shows it in the Inspector and Scene view.

### Fixed

- Keep the current Hierarchy colors when editing plugin settings.
- Toggle all eligible components represented by a stacked component icon.
- Use the matching object ID and texture picker APIs across Unity 6 versions.
- Include Unity's expected archive name in the `.unitypackage` download so Unity can import it.

## [1.3.0] - 2026-11-04

### Added

- Combined icons for attached Modular Avatar Menu Installer, Menu Item, Menu Group and Parameters components, pairing the installed MA icon with the corresponding VRChat Expressions Menu or Parameters icon.
- Combined MA icons for Merge Animator, Merge Motion (Blend Tree), Material Setter, Material Swap, Mesh Settings and Object Toggle using Unity's native asset and GameObject icons, plus function symbols for Bone Proxy, Merge Armature, Blendshape Sync and Shape Changer.

## [1.2.0] - 2026-11-04

### Added

- Dedicated icons for attached VRC Contact Receiver and Contact Sender components, using their SDK scene Gizmo colors (cyan and Unity yellow).
- Icons for the six attached VRC constraint types, preserving Unity's native constraint graphics with pins recolored to VRChat's website brand color (#2BAAC1).

### Changed

- Give VRC PhysBone Collider its own diagonal green capsule wireframe icon and simplify the Mirror icon to a neutral gray frame with one reflection stroke.
- Match the Avatar Descriptor and Mirror icons to the native Unity constraint body gray, preserving their shapes and transparency.

## [1.1.1] - 2026-10-27

### Fixed

- Shift-clicking an active toggle updates all selected scene objects to the clicked object's new state, including selections outside the visible rows. The operation supports Undo/Redo and saved prefab instance overrides.
- Ordinary active-toggle clicks no longer revert on mouse release when Active Swiping is disabled. Both ordinary click paths support Undo/Redo and saved prefab instance overrides.

## [1.1.0] - 2026-10-27

### Added

- Icons for attached VRChat components: a gray humanoid for Avatar Descriptor, one shared diagonal blue bone for PhysBone and PhysBone Collider, and a Mirror icon. Icons do not indicate referenced roots, affected bones or build results.

### Fixed

- Non-stacked component icons only toggle components for which Unity provides an Inspector enable checkbox. Component toggles support Undo/Redo and preserve prefab instance overrides.

## [1.0.1] - 2026-10-27

### Fixed

- Preserve Unity's native prefab override markers when using alternating backgrounds or header styles.

### Changed

- Simplify installation and contribution documentation.
- Remove periodic VPM update checks and keepalive commits; release-triggered and manual refreshes remain available.

## [1.0.0] - 2026-10-19

### Added

- Settings localization for English, Japanese, Korean, Traditional Chinese, and
  Simplified Chinese, with Auto following the operating system language.
- Detailed and Minimal presets on first use, with Tools menu commands for presets,
  settings and language selection.
- Optional migration of wooshii's current settings and removal of its old Unity installation.

### Changed

- Separate asset GUIDs, assemblies, namespaces, menus and settings to support coexistence in Unity.
- Store personal settings at `UserSettings/Settings.asset`.
- Install UnityPackage assets under `Assets/VRCLearn/HierarchyDecorator`.

### Fixed

- Save settings reliably on Windows and report failures before migration cleanup.
- Import settings even when the original Settings script has been removed.
- Limit cleanup to the old installation and preserve unrelated user files.
