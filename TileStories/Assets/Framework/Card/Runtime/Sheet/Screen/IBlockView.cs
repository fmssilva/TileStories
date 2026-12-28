// What a block view is handed when bound, and its contract.
// ForBlock copies every public field by reflection; Media is the view's own scope, released on unbind.
using System.Reflection;
using UnityEngine.UIElements;
using TileStories.Data;
using TileStories.Media;
using TileStories.Services;
using TileStories.Wall;
using TileStories.WallTime;

namespace TileStories.Card
{
    public sealed class BlockBindContext
    {
        private static readonly FieldInfo[] Fields = typeof(BlockBindContext).GetFields(BindingFlags.Public | BindingFlags.Instance);

        public POIData Poi;
        public WallConfigData Taxonomy;
        public CardSettings Settings;
        public WallLanguages Languages;
        public string Variant;
        public string Language;
        public string Audience;
        public IMediaSource Media;
        public System.Collections.Generic.IReadOnlyList<MediaRecord> MediaRecords;
        public TileStories.Media.MediaSet PlaceMedia;
        public MediaKitSettings MediaKit;
        public System.Action<string, UnityEngine.UIElements.VisualElement> OpenMedia;
        public CardStrings Strings;
        public MarkerVisualSettings MarkerLook;
        public CardGlossary Glossary;
        public IBlockHost Host;
        public CardLocalState State;
        public ICardEvents Events;
        public CardServices Services;
        public ICardAudio Audio;
        public ICardVideo Video;
        public ICardPreview Preview;
        public ICardArPlacement ArPlacement;
        public System.Collections.Generic.ICollection<string> JumpTargets;
        public CardMenuOverlay Overlay;
        public NavController Nav;
        public TimeState Time;

        public WordAt At => new WordAt(Language, Audience);
        public bool FullView;

        public T Service<T>() where T : class => Services?.Get<T>();

        public BlockBindContext ForBlock(IMediaSource media, string variant)
        {
            var copy = new BlockBindContext();
            foreach (var field in Fields) field.SetValue(copy, field.GetValue(this));
            copy.Media = media;
            copy.Variant = variant;
            return copy;
        }
    }

    public interface IBlockHost
    {
        SheetStopRule.Stop Stop { get; }

        float FullHeight { get; }

        void ShowOnWall();

        void ShowHeaderAtPeek();

        void SelectPoi(string poiId);

        bool TryGetViewer(out UnityEngine.Vector3 wallPosition);

        event System.Action ViewerMoved;

        void OpenUrl(string url);

        void OpenTakeover(string name, int pageCount, int startPage, TakeoverPageDrawer drawPage);

        void ScrollToBlock(string blockKey, string elementKey);

        void OpenFullView(string blockKey);
    }

    public interface ITakeoverPage
    {
        void Turn(int direction);
        void WhenPageLeaves(System.Action release);
    }

    public delegate void TakeoverPageDrawer(ITakeoverPage view, VisualElement container, IMediaSource media, int page);

    public interface ICollapsibleBlockView
    {
        void Collapsing();
    }

    public interface IBlockView
    {
        VisualElement Root { get; }

        void Bind(BlockInstanceData instance, BlockBindContext context);

        void Unbind();
    }
}
