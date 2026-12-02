using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace TileStories.Editor
{
    // Before a build: if the POI Editor rig still holds stand-in markers, asks the build gate (Save, Clear & Build / Cancel). Cancel
    // (Esc, the X, an unattended run) fails the build naming the count; a build never clears the rig by itself and there is no
    // "continue without clearing": a build is visitor-facing.
    public class POIEditorRigBuildCheck : IPreprocessBuildWithReport
    {
        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report) => StopIfRigHoldsMarkers();

        // Ask the gate when the rig holds markers; throw BuildFailedException on anything but its confirm
        internal static void StopIfRigHoldsMarkers()
        {
            int count = POIEditorToolWindow.GetRigChildCountStatic();
            if (!POIEditorToolWindow.PromptBeforePlayOrBuild(isBuild: true))
                throw new BuildFailedException(BuildGateRule.StandInFailure(count));
        }
    }
}
