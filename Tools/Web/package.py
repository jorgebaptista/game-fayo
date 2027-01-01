"""Package only Fayo's web runtime, credits and responsive itch.io page."""
from pathlib import Path
from zipfile import ZipFile, ZIP_DEFLATED
import argparse


def package(build, output):
    template = Path(__file__).with_name("index.html")
    files = {"index.html": template, "CREDITS.md": template.parents[2] / "CREDITS.md"}
    for suffix in ("loader.js", "data.unityweb", "framework.js.unityweb", "wasm.unityweb"):
        name = f"Build/Web.{suffix}"
        files[name] = build / name
    for path in files.values():
        if not path.is_file() or not path.stat().st_size:
            raise ValueError(f"Missing or empty file: {path}")
    with ZipFile(output, "x", ZIP_DEFLATED, allowZip64=False) as archive:
        for name, path in files.items():
            archive.write(path, name)
    with ZipFile(output) as archive:
        bad = archive.testzip()
        if bad:
            raise ValueError(f"Corrupt file: {bad}")


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("build", type=Path)
    parser.add_argument("output", type=Path)
    args = parser.parse_args()
    package(args.build, args.output)
