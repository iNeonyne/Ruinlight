#!/usr/bin/env bash
# Headless combat self-tests (ticket A + ticket C core). No Unity needed.
# Uses dotnet if present, else mcs+mono. Exit 2 = no C# compiler found.
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/../../.." && pwd)"
TMP="$(mktemp -d)"
trap 'rm -rf "$TMP"' EXIT
cat > "$TMP/Program.cs" <<'CS'
using System;
using System.Collections.Generic;
using Eclipsia.Core.Combat;
using Eclipsia.Gameplay.Combat;
class Program {
    static int Main() {
        var failures = new List<string>();
        foreach (var f in CombatSelfTests.RunAll()) failures.Add("core: " + f);
        foreach (var f in AttackSelfTests.RunAll()) failures.Add("attack: " + f);
        foreach (var f in CrystalFormsSelfTests.RunAll()) failures.Add("forms: " + f);
        foreach (var f in AttackVerbSelfTests.RunAll()) failures.Add("verb: " + f);
        if (failures.Count == 0) { Console.WriteLine("PASS: all combat self-tests"); return 0; }
        foreach (var f in failures) Console.WriteLine("FAIL: " + f);
        Console.WriteLine(failures.Count + " failure(s)");
        return 1;
    }
}
CS
SOURCES=("$ROOT/Assets/Core/Vec2.cs" "$ROOT"/Assets/Core/Combat/*.cs \
         "$ROOT/Assets/Gameplay/Combat/ElyraAttackVerb.cs" \
         "$ROOT/Assets/Gameplay/Combat/AttackVerbSelfTests.cs" "$TMP/Program.cs")
if command -v dotnet >/dev/null 2>&1; then
    cat > "$TMP/tests.csproj" <<'CSPROJ'
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <Nullable>disable</Nullable>
    <ImplicitUsings>disable</ImplicitUsings>
    <EnableDefaultCompileItems>false</EnableDefaultCompileItems>
  </PropertyGroup>
</Project>
CSPROJ
    # Compile items passed explicitly so Unity-only files never sneak in.
    ITEMS=""
    for s in "${SOURCES[@]}"; do ITEMS="$ITEMS<Compile Include=\"$s\" />"; done
    python3 - "$TMP/tests.csproj" "$ITEMS" <<'PY'
import sys
path, items = sys.argv[1], sys.argv[2]
src = open(path).read().replace("</Project>", f"  <ItemGroup>{items}</ItemGroup>\n</Project>")
open(path, "w").write(src)
PY
    dotnet run --project "$TMP/tests.csproj"
elif command -v mcs >/dev/null 2>&1; then
    mcs -langversion:latest -out:"$TMP/tests.exe" "${SOURCES[@]}"
    mono "$TMP/tests.exe"
else
    echo "No C# compiler found (need dotnet, or mcs+mono). Tests not run." >&2
    exit 2
fi
