[![Polyfill](https://polyfill.doomods.com/badge/organized-crime.svg)](https://polyfill.doomods.com/mod/organized-crime)
# Organized Crime

Organized Crime is a single-player story mod for Schedule I. Earn Nell Grey’s trust, deal with Arthur Selby, take over the Syndicate Warehouse and face Chief Campbell’s local police. In Chapter 4, Vince misses his shift and the family hands you the keys to a second property. Run the Dock, expand your operation and find out why federal agents are asking questions.

## 3.0.0 beta candidate

Use **Schedule I 0.4.9f5** (IL2CPP beta), **MelonLoader 0.7.5** and [S1API Forked 3.3.0 by ifBars](https://github.com/ifBars/S1API/releases/tag/v3.3.0). If your manager cannot find S1API 3.3.0, install it manually before playing. Multiplayer is unsupported.

Back up your entire save slot and use a separate game installation. Copy `Mods/OrganizedCrime.dll` from the candidate archive into the game’s Mods folder. Keep just one version each of Organized Crime and S1API. The mod stores progress in an `OrganizedCrime` folder inside your save. Game progress and inventory can change too. Keep your backup for any downgrade.

See the [player guide](packaging/thunderstore/README.md) and [release notes](docs/RELEASE-NOTES.md) for the chapter unlock, controls, changes and earlier versions.

## Building from source

The candidate was built with .NET SDK 8.0.427 targeting .NET 6. Supply the game directory containing MelonLoader’s generated IL2CPP assemblies and `Mods/S1API.Il2Cpp.MelonLoader.dll`. Without an explicit path, MSBuild defaults to `C:\Program Files (x86)\Steam\steamapps\common\Schedule I`.

```powershell
$game = "<isolated beta folder>"
dotnet build tools/OrganizedCrime/OrganizedCrime.csproj -c Release "-p:ScheduleOnePath=$game"
dotnet test tests/OrganizedCrime.Tests -c Release "-p:ScheduleOnePath=$game"
dotnet test tests/OrganizedCrime.ModShell.Tests -c Release "-p:ScheduleOnePath=$game"
```

## Packaging

Choose an unused candidate number. The first command builds the manual Nexus archive. The second packages the same Release DLL with the Thunderstore manifest, changelog, icon and player guide. The example writes to `dist/rc4`.

```powershell
./packaging/build-package.ps1 -BetaGamePath $game -Candidate rc4
./packaging/build-package.ps1 -SkipBuild -Candidate rc4
```

The [Nexus listing](packaging/nexus/description.bbcode) is separate. The Thunderstore candidate pins both dependencies. Verify they resolve in a clean Schedule I profile before enabling automatic distribution.

### Check a candidate

Use Python 3.11 or newer. Point `--dll` at the copy you tested in the isolated game. The check compares both ZIPs byte for byte with the tested DLL and repository files. It also checks the release version, store metadata and dependency pins. If you staged `Nexus-description.bbcode` or `SHA256SUMS` beside the archives, it verifies them too.

```powershell
python -B packaging/test_verify_candidate.py
python -B packaging/verify_candidate.py rc4 --dll "$game/Mods/OrganizedCrime.dll" --check-catalog
```

Omit `--check-catalog` for offline checks. With the flag, the check also reads the public Schedule I catalog and fails if either exact version is unavailable or the request fails. A passing result still needs a clean mod manager install test. Neither command uploads files.

## License

MIT. See [LICENSE](LICENSE).
