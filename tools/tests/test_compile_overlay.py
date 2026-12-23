"""compile.py builds what is on disk, not only what Unity's csproj lists: a new .cs of an assembly's folders is compiled (an overlay
csproj, deleted after), a listed file that is gone no longer breaks the build, a sub-folder of another asmdef stays out, and a
referencing assembly sees the new types. A tiny Unity-shaped project in a temp folder; real dotnet builds (seconds each)."""
import contextlib
import io
import shutil
import sys
import tempfile
import unittest
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent.parent))
import compile as cp  # noqa: E402

CSPROJ = """\ufeff<Project>
  <PropertyGroup>
    <BaseIntermediateOutputPath>Temp\\obj\\$(MSBuildProjectName)</BaseIntermediateOutputPath>
    <IntermediateOutputPath>$(BaseIntermediateOutputPath)</IntermediateOutputPath>
    <OutputPath>Temp\\bin\\Debug\\</OutputPath>
  </PropertyGroup>
  <Import Project="Sdk.props" Sdk="Microsoft.NET.Sdk" />
  <PropertyGroup>
    <EnableDefaultItems>false</EnableDefaultItems>
    <AssemblyName>{name}</AssemblyName>
    <TargetFramework>net8.0</TargetFramework>
  </PropertyGroup>
  <ItemGroup>
{compile}  </ItemGroup>
  <ItemGroup>
    <None Include="{asmdef}" />
  </ItemGroup>
  <ItemGroup>
{refs}  </ItemGroup>
  <Import Project="Sdk.targets" Sdk="Microsoft.NET.Sdk" />
</Project>
"""


@unittest.skipUnless(shutil.which("dotnet"), "dotnet (.NET SDK 8) is not installed")
class Overlay(unittest.TestCase):
    def setUp(self):
        self.tmp = tempfile.TemporaryDirectory()
        self.root = Path(self.tmp.name)
        self.proj = self.root / "TileStories"
        self.asmdef("F", "TileStories.F", "aaaa0000aaaa0000aaaa0000aaaa0000")
        self.asmdef("F/Sub", "TileStories.Other", "bbbb0000bbbb0000bbbb0000bbbb0000")
        self.asmdef("G", "TileStories.G", "cccc0000cccc0000cccc0000cccc0000")
        self.put("Assets/F/A.cs", "namespace F { public class A {} }\n")
        self.put("Assets/F/Sub/Broken.cs", "namespace F.Sub { public class Broken { int x = ; } }\n")
        self.put("Assets/G/B.cs", "namespace G { public class B { public F.A a = new F.A(); } }\n")
        self.csproj("TileStories.F", ["Assets\\F\\A.cs"], "Assets\\F\\TileStories.F.asmdef")
        self.csproj("TileStories.G", ["Assets\\G\\B.cs"], "Assets\\G\\TileStories.G.asmdef", ["TileStories.F.csproj"])

    def tearDown(self):
        self.tmp.cleanup()

    def put(self, rel, text):
        p = self.proj / rel
        p.parent.mkdir(parents=True, exist_ok=True)
        p.write_text(text, encoding="utf-8")

    def asmdef(self, folder, name, guid):
        self.put(f"Assets/{folder}/{name}.asmdef", '{\n    "name": "%s"\n}\n' % name)
        self.put(f"Assets/{folder}/{name}.asmdef.meta", f"fileFormatVersion: 2\nguid: {guid}\n")

    def csproj(self, name, sources, asmdef, refs=()):
        self.put(name + ".csproj", CSPROJ.format(name=name, asmdef=asmdef,
                                                 compile="".join(f'    <Compile Include="{s}" />\n' for s in sources),
                                                 refs="".join(f'    <ProjectReference Include="{r}" />\n' for r in refs)))

    def compile(self, *args):
        out = io.StringIO()
        with contextlib.redirect_stdout(out):
            code = cp.main(list(args), root=self.root)
        self.assertEqual(list(self.proj.glob("*" + cp.OVERLAY)), [], "overlay csproj left behind")
        return code, out.getvalue()

    def test_a_new_file_with_an_error_is_red_and_green_once_removed(self):
        code, out = self.compile("F")
        self.assertEqual(code, 0, out)
        self.put("Assets/F/Deep/New.cs", "namespace F { public class New { int y = ; } }\n")
        code, out = self.compile("F")
        self.assertEqual(code, 1, out)
        self.assertIn("TileStories/Assets/F/Deep/New.cs:1: error CS1525", out)
        self.assertIn("new on disk, not in csproj: Assets/F/Deep/New.cs", out)
        self.assertNotIn("Broken.cs", out)
        (self.proj / "Assets/F/Deep/New.cs").unlink()
        code, out = self.compile("F")
        self.assertEqual(code, 0, out)
        self.assertNotIn("new on disk", out)

    def test_a_listed_file_that_is_gone_no_longer_breaks_the_build(self):
        self.csproj("TileStories.F", ["Assets\\F\\A.cs", "Assets\\F\\Gone.cs"], "Assets\\F\\TileStories.F.asmdef")
        code, out = self.compile("F")
        self.assertEqual(code, 0, out)
        self.assertIn("stale csproj, file not on disk:", out)
        self.assertIn("Assets/F/Gone.cs", out)
        self.assertNotIn("CS2001", out)
        code, out = self.compile("--strict", "F")
        self.assertEqual(code, 1, out)

    def test_a_referencing_assembly_sees_a_new_type(self):
        self.put("Assets/F/Added.cs", "namespace F { public class Added {} }\n")
        self.put("Assets/G/B.cs", "namespace G { public class B { public F.Added a = new F.Added(); } }\n")
        code, out = self.compile("G")
        self.assertEqual(code, 0, out)
        self.assertIn("TileStories.G: 0 errors", out)


if __name__ == "__main__":
    unittest.main()
