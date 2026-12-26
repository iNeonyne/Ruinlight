#!/usr/bin/env bash
# Headless integrator check, no Unity editor launch, no APK:
#   1. Compile every asmdef assembly with Unity's bundled Roslyn (csc.dll),
#      so Unity-facing files (SanctuaryZone, StreamingDirector, HUD, Editor
#      tools, EditMode tests) are compile-checked, not just the pure rules.
#   2. Run all framework-free self-test suites under Unity's bundled Mono.
# Exit 0 = everything compiled and passed. Exit 2 = no toolchain found
# (tests NOT run; never report that as a pass).
#
# Toolchain discovery: $UNITY_EDITOR_DIR, else the newest
# ~/workspace/unity-toolchain/editors/*/Editor, else mcs/mono on PATH
# (phase 2 only).
set -uo pipefail
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
cd "$ROOT"
TMP="$(mktemp -d)"
trap 'rm -rf "$TMP"' EXIT
fail=0

EDITOR_DIR="${UNITY_EDITOR_DIR:-}"
if [ -z "$EDITOR_DIR" ]; then
    for d in "$HOME"/workspace/unity-toolchain/editors/*/Editor; do
        [ -d "$d" ] && EDITOR_DIR="$d"
    done
fi

# ---- Phase 1: Roslyn compile of every assembly -------------------------
if [ -n "$EDITOR_DIR" ] && [ -f "$EDITOR_DIR/Data/DotNetSdkRoslyn/csc.dll" ]; then
    API="$EDITOR_DIR/Data/UnityReferenceAssemblies/unity-4.8-api"
    STD=(/nostdlib "/r:$API/mscorlib.dll" "/r:$API/System.dll"
         "/r:$API/System.Core.dll" "/r:$API/Facades/netstandard.dll")
    CSC=("$EDITOR_DIR/Data/NetCoreRuntime/dotnet"
         "$EDITOR_DIR/Data/DotNetSdkRoslyn/csc.dll" /nologo /langversion:9.0)
    UE=(); for d in "$EDITOR_DIR"/Data/Managed/UnityEngine/UnityEngine*.dll; do UE+=("/r:$d"); done
    build() { # name, refs..., --, sources...
        local name="$1"; shift; local refs=()
        while [ "$1" != "--" ]; do refs+=("$1"); shift; done; shift
        echo "== compile $name ($# sources)"
        if "${CSC[@]}" /target:library "/out:$TMP/$name.dll" "${STD[@]}" "${refs[@]}" "$@"; then
            echo "   OK $name"
        else echo "   FAILED $name"; fail=1; fi
    }
    # shellcheck disable=SC2046
    build Eclipsia.Core -- $(find Assets/Core -name '*.cs' | sort)
    # shellcheck disable=SC2046
    build Eclipsia.Data "/r:$TMP/Eclipsia.Core.dll" -- $(find Assets/Data -name '*.cs' | sort)
    # Vendored Ink runtime (MIT, runtime-only, no UnityEngine).
    build Eclipsia.InkRuntime -- $(find Assets/ThirdParty/InkRuntime -name '*.cs' | sort)
    # shellcheck disable=SC2046
    ADDR_REFS=()
    for dll in Unity.Addressables.dll Unity.ResourceManager.dll; do
        if [ -f "$ROOT/Library/ScriptAssemblies/$dll" ]; then
            ADDR_REFS+=("/r:$ROOT/Library/ScriptAssemblies/$dll")
        else
            echo "== Addressables ref $dll MISSING (open project in Unity once); Gameplay/Editor compile will fail honestly"
        fi
    done
    build Eclipsia.Gameplay "/r:$TMP/Eclipsia.Core.dll" "/r:$TMP/Eclipsia.Data.dll" \
        "/r:$TMP/Eclipsia.InkRuntime.dll" \
        "${ADDR_REFS[@]}" "${UE[@]}" -- $(find Assets/Gameplay -name '*.cs' | sort)
    INPUT_DLL="$ROOT/Library/ScriptAssemblies/Unity.InputSystem.dll"
    if [ -f "$INPUT_DLL" ]; then
        # shellcheck disable=SC2046
        build Eclipsia.Presentation "/r:$TMP/Eclipsia.Core.dll" "/r:$TMP/Eclipsia.Data.dll" \
            "/r:$TMP/Eclipsia.Gameplay.dll" "/r:$TMP/Eclipsia.InkRuntime.dll" "/r:$INPUT_DLL" "${UE[@]}" \
            -- $(find Assets/Presentation -name '*.cs' | sort)
    else
        echo "== compile Eclipsia.Presentation SKIPPED (no Library/ScriptAssemblies/Unity.InputSystem.dll; open the project in Unity once)"
    fi
    # shellcheck disable=SC2046
    build Eclipsia.Editor "/r:$TMP/Eclipsia.Core.dll" "/r:$TMP/Eclipsia.Data.dll" \
        "/r:$TMP/Eclipsia.Gameplay.dll" "${ADDR_REFS[@]}" \
        "/r:$ROOT/Library/ScriptAssemblies/Unity.Addressables.Editor.dll" \
        "/r:$EDITOR_DIR/Data/Managed/UnityEditor.dll" "${UE[@]}" \
        -- $(find Assets/Editor -name '*.cs' | sort)
    NUNIT="$(find "$ROOT/Library/PackageCache" -path '*ext.nunit*' -name 'nunit.framework.dll' 2>/dev/null | head -1)"
    if [ -n "$NUNIT" ] && [ -f "$TMP/Eclipsia.Presentation.dll" ]; then
        # shellcheck disable=SC2046
        build Eclipsia.Tests "/r:$TMP/Eclipsia.Core.dll" "/r:$TMP/Eclipsia.Data.dll" \
            "/r:$TMP/Eclipsia.Gameplay.dll" "/r:$TMP/Eclipsia.Presentation.dll" \
            "/r:$NUNIT" "${UE[@]}" -- $(find Assets/Tests/EditMode -name '*.cs' | sort)
        # PlayMode tests compile-check too (runtime run is Unity -runTests).
        build Eclipsia.PlayModeTests "/r:$TMP/Eclipsia.Core.dll" "/r:$TMP/Eclipsia.Data.dll" \
            "/r:$TMP/Eclipsia.Gameplay.dll" "${ADDR_REFS[@]}" \
            "/r:$ROOT/Library/ScriptAssemblies/UnityEngine.TestRunner.dll" \
            "/r:$NUNIT" "${UE[@]}" -- $(find Assets/Tests/PlayMode -name '*.cs' | sort)
    else
        echo "== compile Eclipsia.Tests SKIPPED (needs NUnit from Library/PackageCache + Presentation; open the project in Unity once)"
    fi
else
    echo "== Roslyn compile-all SKIPPED (no Unity editor toolchain found)"
fi

# ---- Phase 2: run the self-test suites under Mono ----------------------
MCS=""; MONO=""
if [ -n "$EDITOR_DIR" ] && [ -x "$EDITOR_DIR/Data/MonoBleedingEdge/bin-linux64/mcs" ]; then
    MCS="$EDITOR_DIR/Data/MonoBleedingEdge/bin-linux64/mcs"
    MONO="$EDITOR_DIR/Data/MonoBleedingEdge/bin-linux64/mono"
elif command -v mcs >/dev/null 2>&1 && command -v mono >/dev/null 2>&1; then
    MCS=mcs; MONO=mono
else
    echo "No C# compiler/runtime found (need Unity toolchain, or mcs+mono). Tests not run." >&2
    exit 2
fi

cat > "$TMP/Program.cs" <<'CS'
using System;
using System.Collections.Generic;
using Eclipsia.Core;
using Eclipsia.Core.Combat;
using Eclipsia.Core.Difficulty;
using Eclipsia.Core.Save;
using Eclipsia.Core.Streaming;
using Eclipsia.Gameplay.Combat;
using Eclipsia.Gameplay.Content;
using Eclipsia.Gameplay.Dialogue;
using Eclipsia.Gameplay.Enemies;
using Eclipsia.Data;
using Eclipsia.Gameplay.Sanctuary;
using Eclipsia.Gameplay.Performance;
using Eclipsia.Gameplay.Environment;
using Eclipsia.Gameplay.Streaming;
using Eclipsia.Presentation.Hud;
using Eclipsia.Core.Terrain;
using Eclipsia.Gameplay;
internal static class Program
{
    private static int Main(string[] args)
    {
        var suites = new List<KeyValuePair<string, Func<List<string>>>>
        {
            new KeyValuePair<string, Func<List<string>>>("CombatSelfTests", CombatSelfTests.RunAll),
            new KeyValuePair<string, Func<List<string>>>("AttackSelfTests", AttackSelfTests.RunAll),
            new KeyValuePair<string, Func<List<string>>>("CrystalFormsSelfTests", CrystalFormsSelfTests.RunAll),
            new KeyValuePair<string, Func<List<string>>>("CrystalFormWiringSelfTests", CrystalFormWiringSelfTests.RunAll),
            new KeyValuePair<string, Func<List<string>>>("SaveSelfTests", SaveSelfTests.RunAll),
            new KeyValuePair<string, Func<List<string>>>("StreamingSelfTests", StreamingSelfTests.RunAll),
            new KeyValuePair<string, Func<List<string>>>("AttackVerbSelfTests", AttackVerbSelfTests.RunAll),
            new KeyValuePair<string, Func<List<string>>>("EnemySelfTests", EnemySelfTests.RunAll),
            new KeyValuePair<string, Func<List<string>>>("SanctuarySelfTests", SanctuarySelfTests.RunAll),
            new KeyValuePair<string, Func<List<string>>>("HudSelfTests", HudSelfTests.RunAll),
            new KeyValuePair<string, Func<List<string>>>("IntegratorSelfTests", IntegratorSelfTests.RunAll),
            new KeyValuePair<string, Func<List<string>>>("DifficultySelfTests", DifficultySelfTests.RunAll),
            new KeyValuePair<string, Func<List<string>>>("Chapter1SelfTests", Chapter1SelfTests.RunAll),
            new KeyValuePair<string, Func<List<string>>>("DialogueSelfTests", DialogueSelfTests.RunAll),
            new KeyValuePair<string, Func<List<string>>>("DifficultyChapterWiringSelfTests", DifficultyChapterWiringSelfTests.RunAll),
            new KeyValuePair<string, Func<List<string>>>("WestMapSelfTests", WestMapSelfTests.RunAll),
            new KeyValuePair<string, Func<List<string>>>("PlaceholderVisualSelfTests", PlaceholderVisualSelfTests.RunAll),
            new KeyValuePair<string, Func<List<string>>>("CellPartitionSelfTests", CellPartitionSelfTests.RunAll),
            new KeyValuePair<string, Func<List<string>>>("PerformanceSelfTests", PerformanceSelfTests.RunAll),
            new KeyValuePair<string, Func<List<string>>>("AddressableCellLoaderSelfTests", AddressableCellLoaderSelfTests.RunAll),
            new KeyValuePair<string, Func<List<string>>>("GameFeelSelfTests", GameFeelSelfTests.RunAll),
            new KeyValuePair<string, Func<List<string>>>("CandidateIntegrationSelfTests", CandidateIntegrationSelfTests.RunAll),
            new KeyValuePair<string, Func<List<string>>>("MaterialEnvSelfTests", MaterialEnvSelfTests.RunAll),
            new KeyValuePair<string, Func<List<string>>>("ArchitectureKitSelfTests", ArchitectureKitSelfTests.RunAll),
            new KeyValuePair<string, Func<List<string>>>("TerrainTransitionSelfTests", TerrainTransitionSelfTests.RunAll),
            new KeyValuePair<string, Func<List<string>>>("PixelPerfectCameraSelfTests", PixelPerfectCameraSelfTests.RunAll),
        };
        int failedSuites = 0, totalFailures = 0, ran = 0;
        foreach (var s in suites)
        {
            if (args.Length > 0 && Array.IndexOf(args, s.Key) < 0) continue;
            ran++;
            List<string> failures;
            try { failures = s.Value(); }
            catch (Exception ex)
            {
                failedSuites++; totalFailures++;
                Console.WriteLine(s.Key + ": EXCEPTION " + ex.GetType().Name + ": " + ex.Message);
                Console.WriteLine(ex.StackTrace);
                continue;
            }
            if (failures.Count == 0) Console.WriteLine(s.Key + ": PASS (0 failures)");
            else
            {
                failedSuites++; totalFailures += failures.Count;
                Console.WriteLine(s.Key + ": FAIL (" + failures.Count + " failures)");
                foreach (string f in failures) Console.WriteLine("  FAIL: " + f);
            }
        }
        Console.WriteLine("TOTAL: " + (ran - failedSuites) + "/" + ran
            + " suites pass, " + totalFailures + " failure(s)");
        return failedSuites == 0 ? 0 : 1;
    }
}
CS

# Pure sources only: the UnityEngine-facing files are compile-checked in
# phase 1 but cannot run outside Unity. Keep this exclusion list in sync
# with new MonoBehaviour files.
PURE=()
while IFS= read -r f; do PURE+=("$f"); done <<EOF
$(find Assets/Core Assets/Data Assets/ThirdParty/InkRuntime -name '*.cs' | sort)
$(find Assets/Gameplay -name '*.cs' \
    ! -name ElyraController.cs ! -name GreyboxLevelBuilder.cs \
    ! -name SanctuaryZone.cs ! -name StreamingDirector.cs ! -name WestCellLoader.cs \
    ! -name AddressablesCellSceneBackend.cs ! -name ComponentPool.cs \
    ! -name PooledNodes.cs ! -name PerfMarkers.cs \
    ! -name PlaceholderArt.cs ! -name ProductionArt.cs ! -name ArtSweepArt.cs \
    ! -name ShrineStateView.cs ! -name CastIdleView.cs ! -name ProductionAudio.cs \
    ! -name PoolStateEqualitySelfTest.cs | sort)
Assets/Presentation/HUD/HudLayout.cs
Assets/Presentation/HUD/HudState.cs
Assets/Presentation/HUD/HudSelfTests.cs
EOF

echo "== run self-tests (${#PURE[@]} pure sources, $MCS)"
if "$MCS" -langversion:latest -out:"$TMP/selftests.exe" "${PURE[@]}" "$TMP/Program.cs"; then
    "$MONO" "$TMP/selftests.exe" "$@" || fail=1
else
    echo "   FAILED to compile self-test exe"; fail=1
fi

[ "$fail" -eq 0 ] && echo "ALL GREEN" || echo "FAILURES PRESENT"
exit "$fail"
