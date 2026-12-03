#!/usr/bin/env bash
# Throwaway compile check of the kit OUTSIDE Unity (no .NET SDK on this PC): Unity 6's bundled .NET 6 runtime runs its bundled
# Roslyn csc on Runtime/ + Tests/ + Runner.cs, against the runtime's own assemblies, Unity's NUnit (read only, from the project's
# Library/PackageCache), and the three kits this one reuses (the M2 Services kit, the M1 WallTime kit and the M2.0 Design System kit:
# their Runtime/ only, compiled once into DepKits.dll in the scratch folder; delete it to rebuild them; plus the Design System kit's
# LabActionsFixture.cs, which these tests share in Unity's one test assembly). Output goes to $1 (a scratch folder), never into a kit
# or the Unity project.
# Usage: bash build_and_run.sh <scratch folder>
set -euo pipefail
OUT="${1:?scratch folder}"
KIT="$(cd "$(dirname "$0")/.." && pwd)"
GUIDES="$(cd "$KIT/.." && pwd)"
[ -d "$GUIDES/_6.8_M2_Services_Kit" ] || GUIDES="/c/Users/franc/Desktop/TileStories/proj_guides"
M2="$GUIDES/_6.8_M2_Services_Kit"
WT="$GUIDES/_6.6_M1_WallTime_Kit"
DS="$GUIDES/_6.13_Design_System_Kit"
UNITY="/c/Program Files/Unity/Hub/Editor/6000.3.19f1/Editor/Data"
DOTNET="$UNITY/NetCoreRuntime/dotnet.exe"
CSC="$UNITY/DotNetSdkRoslyn/csc.dll"
FW="$UNITY/NetCoreRuntime/shared/Microsoft.NETCore.App/6.0.21"
NUNIT="/c/Users/franc/Desktop/TileStories/TileStories/Library/PackageCache/com.unity.ext.nunit@d8c07649098d/net40/unity-custom/nunit.framework.dll"
# csc reads its arguments from a response file (one quoted argument a line): the dependency kits' sources on one command line
# pass Windows' 32,767-character limit
csc_rsp() { local rsp="$1"; shift; printf '"%s"\n' "$@" > "$rsp"; "$DOTNET" "$(cygpath -w "$CSC")" "@$(cygpath -w "$rsp")"; }
mkdir -p "$OUT"
cp "$NUNIT" "$OUT/nunit.framework.dll"
REFS=()
for f in "$FW"/System.*.dll "$FW"/Microsoft.*.dll "$FW"/mscorlib.dll "$FW"/netstandard.dll; do
  case "$(basename "$f")" in Microsoft.DiaSymReader.Native*|*.Native.dll) continue;; esac
  REFS+=("-r:$(cygpath -w "$f")")
done
DEPS="$OUT/DepKits.dll"
if [ ! -f "$DEPS" ]; then
  DSRC=()
  while IFS= read -r f; do DSRC+=("$(cygpath -w "$f")"); done < <(find "$M2/Runtime" "$WT/Runtime" "$DS/Runtime" -name '*.cs')
  csc_rsp "$OUT/deps.rsp" -nologo -langversion:9.0 -nullable:disable -warn:4 -target:library "-out:$(cygpath -w "$DEPS")" \
    -nostdlib+ "${REFS[@]}" "${DSRC[@]}"
fi
SRC=()
while IFS= read -r f; do SRC+=("$(cygpath -w "$f")"); done < <(find "$KIT/Runtime" "$KIT/Tests" -name '*.cs'; echo "$DS/Tests/EditMode/LabActionsFixture.cs"; echo "$KIT/_compile_check/Runner.cs")
csc_rsp "$OUT/kit.rsp" -nologo -langversion:9.0 -nullable:disable -warn:4 -target:exe "-out:$(cygpath -w "$OUT/WallKitCheck.dll")" \
  -nostdlib+ "${REFS[@]}" "-r:$(cygpath -w "$OUT/nunit.framework.dll")" "-r:$(cygpath -w "$DEPS")" "${SRC[@]}"
cat > "$OUT/WallKitCheck.runtimeconfig.json" <<'JSON'
{ "runtimeOptions": { "tfm": "net6.0", "framework": { "name": "Microsoft.NETCore.App", "version": "6.0.21" } } }
JSON
"$DOTNET" "$(cygpath -w "$OUT/WallKitCheck.dll")"
