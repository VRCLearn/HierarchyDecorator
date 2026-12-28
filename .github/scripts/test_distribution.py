import re
import json
from pathlib import Path
import unittest


ROOT = Path(__file__).resolve().parents[2]
PACKAGE = ROOT / "Packages/com.vrclearn.hierarchydecorator"


class PackageTests(unittest.TestCase):
    def test_package_identity(self):
        manifest = json.loads((PACKAGE / "package.json").read_bytes())
        self.assertEqual(manifest["name"], "com.vrclearn.hierarchydecorator")
        self.assertEqual(manifest["license"], "MIT OR Apache-2.0")
        self.assertNotIn("zipSHA256", manifest)
        # Let the builder link to the license section at the release tag.
        self.assertNotIn("licensesUrl", manifest)
        self.assertIn("## License", (ROOT / "README.md").read_text(encoding="utf-8").splitlines())
        self.assertTrue(manifest["author"]["email"])
        self.assertEqual(manifest.get("vpmDependencies", {}), {
            "com.vrclearn.editoricons": ">=1.0.0",
            "com.vrclearn.vrcicons": ">=1.3.0"
        })
        listing = json.loads((ROOT / "source.json").read_bytes())
        self.assertIn({
            "url": "https://vrclearn.github.io/EditorIcons/index.json",
            "packages": ["com.vrclearn.editoricons"],
        }, listing["vpmRepos"])
        self.assertEqual(json.loads((ROOT / "source.json").read_bytes())["githubRepos"][0]["packages"], ["com.vrclearn.hierarchydecorator"])
        self.assertEqual(manifest["legacyFolders"], {"Assets/VRCLearn/HierarchyDecorator": "dcbe82a2298156a6827faa55e44e9bd5"})

    def test_standalone_editor_assembly(self):
        definition, = PACKAGE.rglob("*.asmdef")
        assembly = json.loads(definition.read_bytes())
        self.assertEqual(assembly["name"], "VRCLearn.HierarchyDecorator.Editor")
        self.assertEqual(assembly["includePlatforms"], ["Editor"])
        self.assertFalse(assembly.get("references"))
        # VPM installs EditorIcons, but the Unity project and UPM package must load without it.
        for path in (ROOT / "Packages/manifest.json", PACKAGE / "package.json"):
            self.assertNotIn("com.vrclearn.editoricons", json.loads(path.read_bytes()).get("dependencies", {}))
        self.assertEqual(assembly["rootNamespace"], assembly["name"])
        for source in PACKAGE.rglob("*.cs"):
            if any(part.endswith("~") for part in source.parts):
                continue
            namespaces = re.findall(r"^\s*namespace\s+([\w.]+)", source.read_text(encoding="utf-8-sig"), re.MULTILINE)
            self.assertTrue(namespaces, source)
            for name in namespaces:
                self.assertTrue(name == assembly["name"] or name.startswith(assembly["name"] + "."), source)
        section = (ROOT / "README.md").read_text(encoding="utf-8").split("## License\n", 1)[1].split("\n## ", 1)[0]
        for link in re.findall(r"\]\(([^)]+)\)", section):
            if not link.startswith("https://"):
                self.assertTrue((ROOT / link).is_file(), link)
