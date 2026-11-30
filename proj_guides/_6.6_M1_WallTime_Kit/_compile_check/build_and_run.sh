#!/usr/bin/env bash
# Throwaway compile check of the kit OUTSIDE Unity (no .NET SDK on this PC): Unity 6's bundled .NET 6 runtime runs its bundled
# Roslyn csc on Runtime/ + Tests/ + Runner.cs, against the runtime's own assemblies and Unity's NUnit (read only, from the
# project's Library/PackageCache). Output goes to $1 (a scratch folder), never into the kit or the Unity project.
# Usage: bash build_and_run.sh <scratch folder>
set -euo pipefail
OUT="${1:?scratch folder}"
KIT="$(cd "$(dirname "$0")/.." && pwd)"
UNITY="/c/Program Files/Unity/Hub/Editor/6000.3.19f1/Editor/Data"
DOTNET="$UNITY/NetCoreRuntime/dotnet.exe"
CSC="$UNITY/DotNetSdkRoslyn/csc.dll"
FW="$UNITY/NetCoreRuntime/shared/Microsoft.NETCore.App/6.0.21"
NUNIT="/c/Users/franc/Desktop/TileStories/TileStories/Library/PackageCache/com.unity.ext.nunit@d8c07649098d/net40/unity-custom/nunit.framework.dll"
mkdir -p "$OUT"
cp "$NUNIT" "$OUT/nunit.framework.dll"
REFS=()
for f in "$FW"/System.*.dll "$FW"/Microsoft.*.dll "$FW"/mscorlib.dll "$FW"/netstandard.dll; do
  case "$(basename "$f")" in Microsoft.DiaSymReader.Native*|*.Native.dll) continue;; esac
  REFS+=("-r:$(cygpath -w "$f")")
done
SRC=()
while IFS= read -r f; do SRC+=("$(cygpath -w "$f")"); done < <(find "$KIT/Runtime" "$KIT/Tests" -name '*.cs'; echo "$KIT/_compile_check/Runner.cs")
"$DOTNET" "$(cygpath -w "$CSC")" -nologo -langversion:9.0 -nullable:disable -warn:4 -target:exe -out:"$(cygpath -w "$OUT/WallTimeKitCheck.dll")" \
  -nostdlib+ "${REFS[@]}" "-r:$(cygpath -w "$OUT/nunit.framework.dll")" "${SRC[@]}"
cat > "$OUT/WallTimeKitCheck.runtimeconfig.json" <<'JSON'
{ "runtimeOptions": { "tfm": "net6.0", "framework": { "name": "Microsoft.NETCore.App", "version": "6.0.21" } } }
JSON
"$DOTNET" "$(cygpath -w "$OUT/WallTimeKitCheck.dll")"
