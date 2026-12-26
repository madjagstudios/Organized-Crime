"""Offline regression checks for packaging/verify_candidate.py."""
import io
import json
from pathlib import Path
import shutil
import tempfile
import unittest
import zipfile

from verify_candidate import ROOT, check_archive, check_candidate, check_catalog, check_metadata


class CandidateTests(unittest.TestCase):
    def test_candidate_checks_both_packages_against_the_playtested_dll(self):
        with tempfile.TemporaryDirectory() as temp:
            root = Path(temp)
            for name in ("LICENSE", "tools/OrganizedCrime/Mod.cs", "thunderstore.toml"):
                (root / name).parent.mkdir(parents=True, exist_ok=True)
                shutil.copyfile(ROOT / name, root / name)
            store = root / "packaging/thunderstore"
            shutil.copytree(ROOT / "packaging/thunderstore", store)
            version = json.loads((store / "manifest.json").read_bytes())["version_number"]
            notes = f"# Test\r\n\r\n## {version} candidate\r\n\r\nTest\r\n\r\n".encode()
            (root / "docs").mkdir()
            (root / "docs/RELEASE-NOTES.md").write_bytes(notes + b"## Previous version\r\n")
            dll = root / "tested.dll"
            dll.write_bytes(b"tested")
            folder = root / "dist/rc1"
            folder.mkdir(parents=True)
            manual = folder / f"OrganizedCrime-{version}-manual-beta.zip"
            thunder = folder / f"MadJagStudios-OrganizedCrime-{version}.zip"
            for path in (manual, thunder):
                with zipfile.ZipFile(path, "w") as archive:
                    archive.write(root / "LICENSE", "LICENSE")
                    archive.write(dll, "Mods/OrganizedCrime.dll")
                    if path == manual:
                        archive.writestr("README.md", notes)
                    else:
                        for name in ("README.md", "CHANGELOG.md", "manifest.json", "icon.png"):
                            archive.write(store / name, name)
            hashes, _ = check_candidate(root, "rc1", dll)
            dll.write_bytes(b"RSDS" + bytes(20) + b"C:\\Users\\test\\obj\\OrganizedCrime.pdb\0")
            with self.assertRaisesRegex(ValueError, "profile path"):
                check_candidate(root, "rc1", dll)
            dll.write_bytes(b"tested")
            sums = folder / "SHA256SUMS"
            sums.write_text("\n".join(hashes), encoding="ascii")
            check_candidate(root, "rc1", dll)
            sums.write_text("bad", encoding="ascii")
            with self.assertRaisesRegex(ValueError, "SHA256SUMS"):
                check_candidate(root, "rc1", dll)
            extra = folder / "MadJagStudios-OrganizedCrime-0.0.1.zip"
            with zipfile.ZipFile(extra, "w"):
                pass
            with self.assertRaisesRegex(ValueError, "Expected only"):
                check_candidate(root, "rc1", dll)
            extra.unlink()
            with zipfile.ZipFile(thunder, "a") as archive:
                archive.writestr("Mods/ShoreCheck.dll", b"helper")
            with self.assertRaisesRegex(ValueError, "unexpected files"):
                check_candidate(root, "rc1", dll)

    def test_rejects_stale_or_extra_archive_contents(self):
        expected = {"Mods/OrganizedCrime.dll": b"tested", "LICENSE": b"license"}
        for change in ({}, {"Mods/ShoreCheck.dll": b"helper"},
                       {"Mods/OrganizedCrime.dll": b"older"}, {"../bad": b"x"},
                       {"Mods/S1API.dll": b"bundled"}):
            with self.subTest(change=change):
                data = io.BytesIO()
                with zipfile.ZipFile(data, "w") as archive:
                    for path, value in (expected | change).items():
                        archive.writestr(path, value)
                if change:
                    with self.assertRaises(ValueError):
                        check_archive(data, expected)
                else:
                    check_archive(data, expected)

    def test_rejects_duplicate_or_missing_entries(self):
        data = io.BytesIO()
        expected = {"LICENSE": b"license"}
        with zipfile.ZipFile(data, "w") as archive:
            archive.writestr("LICENSE", b"license")
            with self.assertWarns(UserWarning):
                archive.writestr("LICENSE", b"license")
        with self.assertRaises(ValueError):
            check_archive(data, expected)
        data = io.BytesIO()
        with zipfile.ZipFile(data, "w"):
            pass
        with self.assertRaises(ValueError):
            check_archive(data, expected)

    def test_metadata_requires_identical_pins_and_version(self):
        manifest = dict(name="OrganizedCrime", version_number="3.0.0", website_url="url",
                        description="text", dependencies=["ifBars-S1API_Forked-3.3.0"])
        package = dict(namespace="MadJagStudios", name="OrganizedCrime", versionNumber="3.0.0",
                       websiteUrl="url", description="text", dependencies={"ifBars-S1API_Forked": "3.3.0"})
        check_metadata(manifest, package)
        for bad in (dict(versionNumber="2.0.0"), dict(dependencies={}), dict(websiteUrl="other"),
                    dict(namespace="other"), dict(description="other"),
                    dict(dependencies={"ifBars-S1API_Forked": "3.2.5"})):
            with self.assertRaises(ValueError):
                check_metadata(manifest, package | bad)

    def test_dependency_must_exist_in_the_community_and_be_active(self):
        pin = "ifBars-S1API_Forked-3.3.0"
        version = dict(full_name=pin, is_active=True)
        entry = dict(full_name="ifBars-S1API_Forked", is_deprecated=False, versions=[version])
        check_catalog([entry], [pin])
        with self.assertRaisesRegex(ValueError, "MelonLoader"):
            check_catalog([entry], [pin, "LavaGang-MelonLoader-0.7.5"])
        for index in ([], [entry | dict(is_deprecated=True)],
                      [entry | dict(versions=[version | dict(is_active=False)])],
                      [entry | dict(versions=[version | dict(full_name=pin + "-beta.3")])]):
            with self.assertRaisesRegex(ValueError, "S1API_Forked"):
                check_catalog(index, [pin])

    def test_candidate_must_be_a_local_rc_number(self):
        for label in ("../rc4", "/rc4", "rc4/temp", "4"):
            with self.assertRaisesRegex(ValueError, "candidate name"):
                check_candidate(ROOT, label, Path("unused"))


if __name__ == "__main__":
    unittest.main()
