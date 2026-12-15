# Changelog

## Unreleased

- Install VRCIcons automatically through VPM. Other installation methods keep icon packs optional.

- Use Unity icons by default. Optional component icon providers can supply artwork for both Hierarchy rows and the component browser. VRChat and Modular Avatar artwork now lives in the separate VRCIcons package.

- **Upgrading from 1.x:** Use Unity 2022.3 or newer. Configure preferences again after upgrading. The editor leaves your previous settings file untouched.
- Show active toggles only on hover, hide Transform by default and choose solid or dashed ancestor guides. Row colors now extend behind labels.
- Share custom colors, the last picker color and project icons between HierarchyDecorator and ProjectDecorator. Removing a palette entry keeps existing decorations.
- Add a shared UnityDecorator home page in Preferences for language selection, installed versions, per-package update checks, settings shortcuts and the VRCLearn GitHub link.
- Rebuild the Hierarchy extension around the Unity Editor APIs with object bookmarks, a native search handoff, personal row colors and icons, hover shortcuts, compact component controls and a transferable palette.
- Use the UnityDecorator preferences layout with separate navigation, appearance and component controls.
- Store display settings separately from bookmarks, row decorations and palettes under `UserSettings/UnityDecorator/`. Share the language preference with other UnityDecorator tools. Requires Unity 2022.3 or newer.
- Restore left-side active toggles, swipe filters, Shift-click selection, single-click branch focus and double-click folding across scenes.
- Add ordered heading styles with literal prefixes or regular expressions, theme-aware typography, customizable stripes and scene highlights.
- Bring back four tag and layer layouts, name-based colors, multi-object assignment and direct-child layer changes. Recursive changes are opt-in.
- Show individual component icons by default. Support filtering by category, project script groups, exclusion overrides, optional grouping by component type, native menus and independent missing-script warnings.
- Browse component types in two columns with a category sidebar. Check a type to show it or uncheck it to exclude it. Search limits bulk changes to matching types.
- Add preference page discovery for Editor extensions and a header button for restoring defaults.
- Offer the package under **MIT OR Apache-2.0**.
- Move settings, language selection and the restore command to **Tools > UnityDecorator > HierarchyDecorator**.

## Earlier versions

See the [release notes for published versions](https://github.com/VRCLearn/HierarchyDecorator/releases).
