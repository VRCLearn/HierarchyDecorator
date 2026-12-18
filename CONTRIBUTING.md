# Contributing to HierarchyDecorator

Open an issue with a short reproduction and the exact Unity version before proposing a change to editor interactions. Keep examples free of third-party project files, SDK distributions and personal settings. Contributions to the current package must be available under both MIT and Apache-2.0 so that recipients can choose either license.

## Verify a change

Run these commands from the repository root.

```sh
python -m unittest discover -s .github/scripts
python ../VPM-Builder-Action/tools/build_package.py --repository VRCLearn/HierarchyDecorator --output Output~/Review
python .github/unity-ci/prepare_project.py --unity-version 2022.3.22f1 --project-path .unity-ci~/review --probes
```

Use a new disposable path each time. Launch the matching Unity Editor with `-projectPath` set to its absolute path and one of these `-executeMethod` values. Wait for each test to exit before starting the next.

| Entry point | Mode | Output in the test project |
| --- | --- | --- |
| `HierarchyDecoratorCI.CompileCheck.Run` | Batch | `Logs/compile-result.json` |
| `HierarchyDecoratorCI.HierarchyProbe.Run` | Graphical | `Logs/Series/results.txt` and screenshots |
| `HierarchyDecoratorCI.SceneSwitchProbe.Run` | Batch | `Logs/SceneSwitchProbe/result.json` |
| `HierarchyDecoratorCI.PersonalSettingsProbe.Run` | Graphical, twice in a separate fresh project | Default settings on first launch and saved preferences on the second |

### Optional component icons

An Editor assembly can declare `[assembly: System.Reflection.AssemblyMetadata("UnityDecorator.ComponentIconProvider", "Example.Icons")]` and implement `public static UnityEngine.Texture2D Get(System.Type type)` on that class. Return null for unsupported types. Providers are queried in assembly name order until one supplies a texture. The component strip and preferences use the same lookup. Keep the method fast and cache generated textures. Test standalone and with the extension installed.

Check both a current Unity 2022.3 Editor and Unity 6 when changing native window interaction. Include screenshots for visual changes, and test with and without the optional SDKs when changing icon resolution.
