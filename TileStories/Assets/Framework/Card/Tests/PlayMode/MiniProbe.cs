using UnityEngine.UIElements;
using TileStories.Card;
using TileStories.Services;

namespace TileStories.Tests
{
    // The Mini as the card tests read it: the kit's shell and the card face's controls under the names the audio tests always used
    // (the mini-player: its name, time, play, open and stop). X is the stop here: with no card open it ends the audio.
    public sealed class MiniProbe
    {
        private readonly MiniDriver _driver;

        private MiniProbe(MiniDriver driver) => _driver = driver;

        public static MiniProbe Of(PoiCardHost card) => new MiniProbe(card.Mini);
        public static MiniProbe Of(CardGalleryHarness harness) => new MiniProbe(harness.Mini);

        // A read is a tick first: the driver draws on the host's frame, a test reads between frames
        private MiniDriver Fresh()
        {
            _driver.Tick();
            return _driver;
        }

        public bool IsShown => Fresh().Shown && Root.style.display == DisplayStyle.Flex;
        public TsMini Root => _driver.Mini;
        public Label Title => Fresh().Mini.TitleLabel;
        public Label TimeText => Fresh().Mini.SubLabel;
        public string PlayIcon => ((TsIconButton)Fresh().Mini.Q<Button>(CardMiniFace.AudioButtonName)).Icon;
        public Button PlayButton => Root.Q<Button>(CardMiniFace.AudioButtonName);
        public Button StopButton => Root.CloseButton;
        public Button OpenButton => Root.OpenButton;
    }
}
