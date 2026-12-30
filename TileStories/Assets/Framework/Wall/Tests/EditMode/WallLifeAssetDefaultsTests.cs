// The Wall life kit's materials keep their shaders' defaults.
// The tokens feed them at play (LifeLook through property blocks). Every property of LifeSurface, LifeRelief, LifeSway, LifeCrack, LifeFlake and TsLight's LifeLight equals its shader's default, no keyword, the shader's queue.
// The kit has no particle prefab: its particle systems are built in code from the tokens; no piece writes a material instance (renderer.material).
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using TileStories.Services;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class WallLifeAssetDefaultsTests
    {
        private const string Kit = "Assets/Framework/Wall/Runtime/WallLife/Kit";

        private static Material[] Materials() =>
            LifeMaterials.All.Select(LifeMaterials.Of).Append(TsLight.WorldMaterial).ToArray();

        [Test]
        public void TheKitsMaterials_KeepTheirShadersDefaults()
        {
            var all = Materials();
            Assert.AreEqual(6, all.Length);
            foreach (var m in all)
            {
                Assert.IsNotNull(m, "a kit material is missing from Resources");
                var s = m.shader;
                Assert.IsTrue(s.isSupported && s.name.StartsWith("TileStories/"), m.name + ": its own hand-written shader (" + s.name + ")");
                CollectionAssert.IsEmpty(m.shaderKeywords, m.name + ": no keyword");
                Assert.AreEqual(-1, m.rawRenderQueue, m.name + ": the shader's queue");
                for (int i = 0; i < s.GetPropertyCount(); i++)
                {
                    string name = s.GetPropertyName(i);
                    switch (s.GetPropertyType(i))
                    {
                        case ShaderPropertyType.Float:
                        case ShaderPropertyType.Range:
                            Assert.AreEqual(s.GetPropertyDefaultFloatValue(i), m.GetFloat(name), 1e-5f, m.name + "." + name);
                            break;
                        case ShaderPropertyType.Color:
                        case ShaderPropertyType.Vector:
                            Assert.AreEqual(s.GetPropertyDefaultVectorValue(i), (Vector4)m.GetVector(name), m.name + "." + name);
                            break;
                        case ShaderPropertyType.Texture:
                            Assert.IsNull(m.GetTexture(name), m.name + "." + name + ": the picture is given at play");
                            break;
                    }
                }
            }
        }

        [Test]
        public void ThePieces_WriteTheirLookThroughPropertyBlocks_NeverAMaterialInstance()
        {
            var write = new Regex(@"\.material\s*[\.=]|\.materials\b|sharedMaterial\s*\.\s*Set|new\s+Material\s*\(");
            var hits = Directory.GetFiles(Kit, "*.cs").SelectMany(f => File.ReadAllLines(f).Select((l, i) => (f, i, l)))
                .Where(x => write.IsMatch(x.l)).Select(x => Path.GetFileName(x.f) + ":" + (x.i + 1) + " " + x.l.Trim()).ToList();
            CollectionAssert.IsEmpty(hits, "a look value goes into a MaterialPropertyBlock (SetPropertyBlock), the asset keeps its defaults");
            Assert.IsTrue(Directory.GetFiles(Kit, "*.cs").Any(f => File.ReadAllText(f).Contains("SetPropertyBlock")), "precondition: the pieces use blocks");
            Assert.IsEmpty(Directory.GetFiles("Assets/Framework", "*.prefab", SearchOption.AllDirectories).Where(p => p.Replace('\\', '/').Contains("/WallLife/")),
                "no particle prefab: the kit builds its systems in code");
        }
    }
}
