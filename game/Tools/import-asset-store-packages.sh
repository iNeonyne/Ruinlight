#!/usr/bin/env bash
# Import downloaded free Asset Store .unitypackage files into Eclipsia.
# Prereq: packages downloaded via Unity account (My Assets) into
#   ~/workspace/Eclipsia/AssetStorePackages/*.unitypackage  (gitignored)
# Cainos Pixel Art Top Down carries project settings: import that one
# into an EMPTY project first and copy only needed sprites; this script
# skips files matching *Cainos* / *Top*Down* unless FORCE_CAINOS=1.
set -euo pipefail
cd "$(dirname "$0")/.."
UNITY_CLI="$HOME/workspace/unity-toolchain/cli/bin/unity"
shopt -s nullglob
pkgs=(AssetStorePackages/*.unitypackage)
if [ ${#pkgs[@]} -eq 0 ]; then
  echo "No .unitypackage files in AssetStorePackages/ — download the 7 free assets via the Unity account first (see Docs/THIRD_PARTY.md)."
  exit 1
fi
for p in "${pkgs[@]}"; do
  case "$p" in
    *[Cc]ainos*|*[Tt]op*[Dd]own*)
      if [ "${FORCE_CAINOS:-0}" != "1" ]; then
        echo "SKIP $p (project-settings risk; empty-project import first, or FORCE_CAINOS=1)"
        continue
      fi ;;
  esac
  echo "== inspect $p"
  "$UNITY_CLI" assets inspect "$p" | head -40
  echo "== import $p"
  "$UNITY_CLI" assets import "$p"
done
echo "Done. Verify compile in Unity, then move imported folders under Assets/ThirdParty/AssetStore/ (gitignored) if the package created its own root folder, and update Docs/THIRD_PARTY.md status."
