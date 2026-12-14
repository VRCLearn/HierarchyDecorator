# Contributing to HierarchyDecorator

Open an issue with a short reproduction and the exact Unity version before proposing a change to editor interactions. Keep examples free of third-party project files, SDK distributions and personal settings. Contributions to the current package must be available under both MIT and Apache-2.0 so that recipients can choose either license.

## Verify a change

Run these commands from the repository root.

```sh
python -m unittest discover -s .github/scripts
python .github/scripts/build_package.py --output Output~/Review
python .github/unity-ci/prepare_project.py --unity-version 2022.3.22f1 --project-path .unity-ci~/review --probes
```

Use a new disposable path each time. Launch the matching Unity Editor with `-projectPath` set to its absolute path and one of these `-executeMethod` values. Wait for each test to exit before starting the next.

| Entry point | Mode | Output in the test project |
| --- | --- | --- |
| `HierarchyDecoratorCI.CompileCheck.Run` | Batch | `Logs/compile-result.json` |
| `HierarchyDecoratorCI.HierarchyProbe.Run` | Graphical | `Logs/Series/results.txt` and screenshots |
| `HierarchyDecoratorCI.SceneSwitchProbe.Run` | Batch | `Logs/SceneSwitchProbe/result.json` |
| `HierarchyDecoratorCI.PersonalSettingsProbe.Run` | Graphical, twice in a separate fresh project | Default settings on first launch and saved preferences on the second |

For the optional SDK test, install the VRChat Avatars SDK and Modular Avatar in the disposable project. Run `HierarchyDecoratorCI.SdkIconProbe.Run` in batch mode with graphics enabled. `Logs/sdk-icons.txt` records 25 component types checked against their dedicated icon providers. For the mirror, use a separate disposable project with the Worlds SDK, create `ProjectSettings/WorldIconProbe.enabled`, and run the same entry point.

The personal settings test writes synthetic data into the disposable project's UserSettings folder. Keep this fixture separate from the graphical tests and from your own Unity projects.

The interaction suite creates fixture scenes and a prefab. It changes only the disposable project's fixture assets and local settings. With ProjectDecorator installed, it also captures the companion preference pages. The scene test can be run interactively to exercise Unity's dirty scene prompts. Cancel the first prompt and discard the second for each fixture.

Check both a current Unity 2022.3 Editor and Unity 6 when changing native window interaction. Include screenshots for visual changes, and test with and without the optional SDKs when changing icon resolution.
