// A laid piece's shaders ship in every build.
// PictureQuadContent (picture, ghost, shadow) and the 3D helpers (HelperBody: move arrows, pointer, figure) find their shader by name at run time; a shader that is only
// in the Editor is null on a device and the piece throws when it is made: the piece's in Always Included Shaders, the helpers' in a Resources folder (shipped whole).
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using TileStories.Wall;

namespace TileStories.Editor.Tests
{
    [Category("Wall")]
    public class WorldPieceShadersTests
    {
        [TestCase(PictureQuadContent.ShaderName)]
        public void TheShader_IsFound_AndAlwaysIncludedInTheBuild(string name)
        {
            Assert.IsNotNull(Shader.Find(name), name + " is found");
            var settings = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/GraphicsSettings.asset")[0]);
            var list = settings.FindProperty("m_AlwaysIncludedShaders");
            var shipped = new List<string>();
            for (int i = 0; i < list.arraySize; i++)
                if (list.GetArrayElementAtIndex(i).objectReferenceValue is Shader s) shipped.Add(s.name);
            CollectionAssert.Contains(shipped, name, name + " ships: Always Included Shaders has " + string.Join(", ", shipped));
        }

        [Test]
        public void TheHelpersShader_IsFound_AndShipsFromResources()
        {
            var shader = Shader.Find(Services.HelperBody.ShaderName);
            Assert.IsNotNull(shader, Services.HelperBody.ShaderName + " is found");
            StringAssert.Contains("/Resources/", AssetDatabase.GetAssetPath(shader), "in a Resources folder: in every build");
        }
    }
}
