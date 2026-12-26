"""Read-only checks for both local Organized Crime archives (Python 3.11+)."""
import argparse
import hashlib
import json
from pathlib import Path
import re
import struct
import sys
import tomllib
from urllib.request import Request, urlopen
import zipfile

ROOT = Path(__file__).resolve().parents[1]
CATALOG = "https://thunderstore.io/c/schedule-i/api/v1/package/"
VERSION = r"[0-9]+\.[0-9]+\.[0-9]+"


def check_archive(path, expected):
    with zipfile.ZipFile(path) as archive:
        if sorted(archive.namelist()) != sorted(expected):
            raise ValueError(f"{path} has missing, duplicate or unexpected files")
        for name, payload in expected.items():
            if archive.getinfo(name).file_size != len(payload) or archive.read(name) != payload:
                raise ValueError(f"{path} does not match the tested files at {name}")


def check_metadata(manifest, package):
    if package["namespace"] != "MadJagStudios" or package["name"] != "OrganizedCrime":
        raise ValueError("Unexpected Thunderstore package identity")
    for key, field in (("name", "name"), ("version_number", "versionNumber"),
                       ("website_url", "websiteUrl"), ("description", "description")):
        if not manifest[key] or manifest[key] != package[field]:
            raise ValueError(f"Check manifest.json and thunderstore.toml for {key}")
    if len(manifest["description"]) > 250 or not re.fullmatch(VERSION, manifest["version_number"]):
        raise ValueError("Check the manifest version and description length")
    deps = package["dependencies"]
    if not deps or any(not re.fullmatch(VERSION, version) for version in deps.values()):
        raise ValueError("Expected pinned dependency versions")
    if sorted(manifest["dependencies"]) != sorted(f"{k}-{v}" for k, v in deps.items()):
        raise ValueError("Manifest and TOML dependencies disagree")


def check_catalog(entries, pins):
    available = {version["full_name"] for entry in entries if entry["is_deprecated"] is False
                 for version in entry["versions"] if version["is_active"] is True}
    missing = set(pins) - available
    if missing:
        raise ValueError("Unavailable in the Schedule I catalog: " + ", ".join(sorted(missing)))


def check_candidate(root, label, dll):
    if not re.fullmatch("rc[0-9]+", label):
        raise ValueError("Use a candidate name such as rc4")
    folder = root / "dist" / label
    store = root / "packaging/thunderstore"
    files = {name: (store / name).read_bytes()
             for name in ("README.md", "CHANGELOG.md", "manifest.json", "icon.png")}
    manifest = json.loads(files["manifest.json"])
    config = tomllib.loads((root / "thunderstore.toml").read_text(encoding="utf-8-sig"))
    check_metadata(manifest, config["package"])
    if config["publish"]["communities"] != ["schedule-i"]:
        raise ValueError("Unexpected publication community")
    if set(config["package"]["dependencies"]) != {"LavaGang-MelonLoader", "ifBars-S1API_Forked"}:
        raise ValueError("Check both runtime dependencies")
    icon = files["icon.png"]
    if not icon.startswith(b"\x89PNG\r\n\x1a\n") or icon[12:24] != b"IHDR" + struct.pack(">II", 256, 256):
        raise ValueError("Expected a 256x256 PNG icon")

    version = manifest["version_number"]
    mod = (root / "tools/OrganizedCrime/Mod.cs").read_text(encoding="utf-8-sig")
    if not re.search(r'MelonInfo\(\s*typeof\([^)]+\),\s*"Organized Crime",\s*"' + re.escape(version) + '"', mod):
        raise ValueError("MelonInfo and manifest versions disagree")
    notes = (root / "docs/RELEASE-NOTES.md").read_bytes().decode("utf-8-sig")
    section = re.match(r"(?ms)# [^\r\n]+\r?\n\s*## (" + VERSION + r") candidate\b.*?(?=^## |\Z)", notes)
    if not section or section[1] != version:
        raise ValueError("Missing or outdated candidate release notes")
    binary = dll.read_bytes()
    if re.search(rb"(?i)(?:[a-z]:[/\\]users[/\\]|/(?:users|home)/)", binary.replace(b"\x00", b"")):
        raise ValueError("Release DLL contains a local profile path")
    common = {"Mods/OrganizedCrime.dll": binary, "LICENSE": (root / "LICENSE").read_bytes()}
    manual = folder / f"OrganizedCrime-{version}-manual-beta.zip"
    thunder = folder / f"MadJagStudios-OrganizedCrime-{version}.zip"
    if set(folder.glob("*.zip")) != {manual, thunder}:
        raise ValueError(f"Expected only {manual.name} and {thunder.name} in {folder}")
    check_archive(manual, common | {"README.md": section[0].encode()})
    check_archive(thunder, common | files)

    artifacts = [manual, thunder]
    listing = folder / "Nexus-description.bbcode"
    if listing.exists():
        if listing.read_bytes() != (root / "packaging/nexus/description.bbcode").read_bytes():
            raise ValueError("Staged Nexus description is out of date")
        artifacts.append(listing)
    hashes = [f"{hashlib.sha256(p.read_bytes()).hexdigest()}  {p.name}" for p in sorted(artifacts)]
    sums = folder / "SHA256SUMS"
    if sums.exists() and sums.read_text(encoding="ascii").splitlines() != hashes:
        raise ValueError("Staged SHA256SUMS disagrees with the candidate")
    return hashes, manifest["dependencies"]


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("candidate", help="name under dist, e.g. rc4")
    parser.add_argument("--dll", type=Path, required=True, help="DLL used for the playtest")
    parser.add_argument("--check-catalog", action="store_true", help="also check live Schedule I dependencies")
    args = parser.parse_args()
    try:
        hashes, pins = check_candidate(ROOT, args.candidate, args.dll)
        print("Local candidate verified", *hashes, sep="\n", flush=True)
        if args.check_catalog:
            with urlopen(Request(CATALOG, headers={"User-Agent": "OrganizedCrime-Preflight/1"}), timeout=30) as response:
                check_catalog(json.load(response), pins)
            print("Listed in the Schedule I catalog:", ", ".join(pins))
        else:
            print("Live catalog not checked")
    except (OSError, KeyError, ValueError, TypeError, zipfile.BadZipFile) as exc:
        print(f"Candidate check failed: {exc}", file=sys.stderr)
        return 1
    return 0


if __name__ == "__main__":
    sys.exit(main())
