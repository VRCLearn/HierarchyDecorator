# Contributing to HierarchyDecorator

Test the standalone project with Unity icons first. To check icon overrides, install [EditorIcons](https://github.com/VRCLearn/EditorIcons) and an icon pack.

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

Use the [EditorIcons pack protocol](https://github.com/VRCLearn/EditorIcons/blob/main/docs/guide.en-US.md#publishing-rules) to register the catalog and component rules. Test with and without EditorIcons installed.

Check both a current Unity 2022.3 Editor and Unity 6 when changing native window interaction. Include screenshots for visual changes, and test with and without the optional SDKs when changing icon resolution.
