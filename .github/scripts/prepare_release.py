"""Build release artifacts and notes for the exact numeric package version."""
from __future__ import annotations

import argparse
from datetime import date
import json
import os
from pathlib import Path
import re

from build_package import build, PACKAGE, PACKAGE_ID, REPOSITORY, ROOT


def release_notes(version: str) -> str:
    changelog = (PACKAGE / "CHANGELOG.md").read_text(encoding="utf-8-sig")
    entries = re.findall(
        r"^## \[" + re.escape(version) + r"\] - (\d{4}-\d{2}-\d{2})\n"
        r"(.*?)(?=^## |^\[[^\]\n]+\]: |\Z)",
        changelog, re.MULTILINE | re.DOTALL)
    if len(entries) != 1 or not re.search(r"(?m)^(?!#)\S", entries[0][1]):
        raise ValueError("Changelog must contain one dated, nonempty entry for the exact version.")
    date.fromisoformat(entries[0][0])
    return entries[0][1].strip() + "\n"


def prepare(output: Path, tag: str, repository: str, revision: str) -> dict:
    manifest = json.loads((PACKAGE / "package.json").read_text(encoding="utf-8-sig"))
    version = manifest["version"]
    if tag != version:
        raise ValueError("Release tag must match the package version exactly, without a v prefix.")
    if repository != REPOSITORY:
        raise ValueError("Release repository must identify " + REPOSITORY + ".")
    notes = release_notes(version)
    url = f"https://github.com/{repository}/releases/download/{version}/{PACKAGE_ID}-{version}.zip"
    result = build(output, url, repository=repository, revision=revision)
    (output / "release-notes.md").write_text(notes, encoding="utf-8", newline="\n")
    return result


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--output", type=Path, default=ROOT / "Output~/Release")
    args = parser.parse_args()
    print(json.dumps(prepare(args.output, os.environ.get("RELEASE_TAG"),
                             os.environ.get("RELEASE_REPOSITORY"), os.environ.get("RELEASE_REVISION")), indent=4))
