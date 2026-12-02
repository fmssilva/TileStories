#!/usr/bin/env bash
# The words importer's real run outside Unity (part 3): exports the committed Lab's answers, compiles Runtime/ + Editor/ + SplitRunner.cs
# with Unity's bundled csc (as build_and_run.sh), splits the committed ui_words.csv and writes the report into the kit.
# Usage: bash split_words.sh <scratch folder>   (the committed Lab is taken with git archive HEAD; never the working tree)
set -euo pipefail
OUT="${1:?scratch folder}"
KIT="$(cd "$(dirname "$0")/.." && pwd)"
REPO="$(cd "$KIT/../.." && pwd)"
UNITY="/c/Program Files/Unity/Hub/Editor/6000.3.19f1/Editor/Data"
DOTNET="$UNITY/NetCoreRuntime/dotnet.exe"
CSC="$UNITY/DotNetSdkRoslyn/csc.dll"
FW="$UNITY/NetCoreRuntime/shared/Microsoft.NETCore.App/6.0.21"
mkdir -p "$OUT/labhead" "$OUT/split"
git -C "$REPO" archive HEAD proj_guides/_4.2_TileStories_Lab/lab_src | tar -x -C "$OUT/labhead"
LAB="$OUT/labhead/proj_guides/_4.2_TileStories_Lab/lab_src"
node "$KIT/_compile_check/export_lab_services.js" "$LAB" "$KIT/Tests/EditMode" "$OUT/lab_words_full.json"
REFS=()
for f in "$FW"/System.*.dll "$FW"/Microsoft.*.dll "$FW"/mscorlib.dll "$FW"/netstandard.dll; do
  case "$(basename "$f")" in Microsoft.DiaSymReader.Native*|*.Native.dll) continue;; esac
  REFS+=("-r:$(cygpath -w "$f")")
done
SRC=()
while IFS= read -r f; do SRC+=("$(cygpath -w "$f")"); done < <(find "$KIT/Runtime" "$KIT/Editor" -name '*.cs'; echo "$KIT/_compile_check/SplitRunner.cs")
"$DOTNET" "$(cygpath -w "$CSC")" -nologo -langversion:9.0 -nullable:disable -warn:4 -target:exe -out:"$(cygpath -w "$OUT/SplitRunner.dll")" -nostdlib+ "${REFS[@]}" "${SRC[@]}"
cat > "$OUT/SplitRunner.runtimeconfig.json" <<'JSON'
{ "runtimeOptions": { "tfm": "net6.0", "framework": { "name": "Microsoft.NETCore.App", "version": "6.0.21" } } }
JSON
"$DOTNET" "$(cygpath -w "$OUT/SplitRunner.dll")" "$(cygpath -w "$LAB/ui_words.csv")" "$(cygpath -w "$OUT/lab_words_full.json")" "$(cygpath -w "$OUT/split")" "$(cygpath -w "$KIT/WORDS_SPLIT_REPORT.md")"
