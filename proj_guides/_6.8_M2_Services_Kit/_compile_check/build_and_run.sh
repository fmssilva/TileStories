#!/usr/bin/env bash
# Throwaway compile check of the kit OUTSIDE Unity (no .NET SDK on this PC): Unity 6's bundled .NET 6 runtime runs its bundled
# Roslyn csc on Runtime/ + Editor/ (plain C#: the words importer's shell) + Tests/ + Runner.cs, against the runtime's own assemblies and Unity's NUnit (read only, from the
# project's Library/PackageCache), with the M2.0 Design System kit's Runtime/ (read only: ItemRef and the action registry, which Unity
# already holds in Services.Ui; part 4's Data and tests use them). Output goes to $1 (a scratch folder), never into the kit or the Unity project.
# One mirror is checked first (the other kits compile this kit's Runtime/, so it stays whole): Runtime/Rules/Effects/EffectKinds.cs must
# equal Unity's own below its 3-line header (gap 10: never the older copy). The other kits (_6.9, _6.10) compile this kit's Runtime/
# through a response file since K4 (their command lines had reached Windows' 32,767-character limit).
# Usage: bash build_and_run.sh <scratch folder>
set -euo pipefail
OUT="${1:?scratch folder}"
KIT="$(cd "$(dirname "$0")/.." && pwd)"
UNITY="/c/Program Files/Unity/Hub/Editor/6000.3.19f1/Editor/Data"
DOTNET="$UNITY/NetCoreRuntime/dotnet.exe"
CSC="$UNITY/DotNetSdkRoslyn/csc.dll"
FW="$UNITY/NetCoreRuntime/shared/Microsoft.NETCore.App/6.0.21"
ROOT="${TS_ROOT:-/c/Users/franc/Desktop/TileStories}"
GUIDES="$(cd "$KIT/.." && pwd)"
[ -d "$GUIDES/_6.13_Design_System_Kit" ] || GUIDES="$ROOT/proj_guides"
DS="$GUIDES/_6.13_Design_System_Kit"
NUNIT="$ROOT/TileStories/Library/PackageCache/com.unity.ext.nunit@d8c07649098d/net40/unity-custom/nunit.framework.dll"
UEK="$ROOT/TileStories/Assets/Framework/Services/Runtime/Rules/Effects/EffectKinds.cs"
if [ -f "$UEK" ] && [ -z "${KIT_MUTATION:-}" ] && ! tail -n +4 "$KIT/Runtime/Rules/Effects/EffectKinds.cs" | cmp -s - "$UEK"; then
  echo "FAIL the EffectKinds mirror differs from Unity's (copy Unity's under the kit's 3-line header)"; exit 1; fi
mkdir -p "$OUT"
cp "$NUNIT" "$OUT/nunit.framework.dll"
REFS=()
for f in "$FW"/System.*.dll "$FW"/Microsoft.*.dll "$FW"/mscorlib.dll "$FW"/netstandard.dll; do
  case "$(basename "$f")" in Microsoft.DiaSymReader.Native*|*.Native.dll) continue;; esac
  REFS+=("-r:$(cygpath -w "$f")")
done
SRC=()
while IFS= read -r f; do SRC+=("$(cygpath -w "$f")"); done < <(find "$KIT/Runtime" "$KIT/Editor" "$KIT/Tests" "$DS/Runtime" -name '*.cs'; echo "$KIT/_compile_check/Runner.cs")
# the arguments through a response file: from a long scratch path the list passes Windows' command-line limit
RSP="$OUT/csc.rsp"
{ printf '%s\n' -nologo -langversion:9.0 -nullable:disable -warn:4 -target:exe "\"-out:$(cygpath -w "$OUT/ServicesKitCheck.dll")\"" -nostdlib+
  for a in "${REFS[@]}" "-r:$(cygpath -w "$OUT/nunit.framework.dll")" "${SRC[@]}"; do printf '"%s"\n' "$a"; done; } > "$RSP"
"$DOTNET" "$(cygpath -w "$CSC")" "@$(cygpath -w "$RSP")"
cat > "$OUT/ServicesKitCheck.runtimeconfig.json" <<'JSON'
{ "runtimeOptions": { "tfm": "net6.0", "framework": { "name": "Microsoft.NETCore.App", "version": "6.0.21" } } }
JSON
"$DOTNET" "$(cygpath -w "$OUT/ServicesKitCheck.dll")"
