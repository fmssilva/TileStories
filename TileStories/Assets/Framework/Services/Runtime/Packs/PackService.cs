using System;
using System.Globalization;

namespace TileStories.Services
{
    // The visit pack on the phone: state, share, Wi-Fi rule, offer.
    // The visit pack on the phone: its state, its share, the Wi-Fi rule and the offer's due, over the visitor's packs slice.
    // The visit pack's service (the Lab's services/packs.js packLoad, packStep, packRemove, the net.changed joiner, packOfferDue):
    //   - The state lives in the visitor's packs slice (ts.packs.full, .got, .offered; kept by New visitor: a download is never
    //     deleted), read and written through DeviceStateStore.Current at each call.
    //   - Ask (Download, Try again, the offer's Download) runs PackRule.Ask with the Wi-Fi rule, the free space and what is left; a
    //     Loading state starts the source from the share on the phone; its progress and end move the state (PackRule.Progress, Finished).
    //   - The network: each tick reads the Wi-Fi rule now and follows a change (PackRule.NetChanged): a waiting or paused download goes
    //     on from its share, a running one pauses. Read at the tick, so a swapped network (a test) is followed too.
    //   - Every medium installed (InstalledPackSource, the January build): the pack reads as on the phone, nothing is offered.
    //   - The offer's due (PackRule.OfferDue) is asked by the unprompted slot's client (PackOfferView), never shown here.
    // Plain C#: AppShell's AppPacksHost composes it, picks the source and hands the policy's two inputs (AnyNetwork, OfferOn).
    public sealed class PackService
    {
        public const string FullKey = ServicesSaveKeys.PacksPrefix + "full";
        public const string GotKey = ServicesSaveKeys.PacksPrefix + "got";
        public const string OfferedKey = ServicesSaveKeys.PacksPrefix + "offered";

        private readonly Func<NetState> _net;
        private readonly IFreeSpace _space;
        private readonly Func<ICardStateStore> _store;
        private IPackSource _source;
        private bool? _mayWas;

        // App > 1.5 > The visit pack downloads = On any network (false: On Wi-Fi only)
        public bool AnyNetwork;

        // Library > 5.5 > Offered before the visit = On Wi-Fi, once (false: Never)
        public bool OfferOn = true;

        // One per change of the state or the share
        public event Action Changed;

        // source: where the bytes come from (null: installed); net: the network now (null: AppNetwork's, read at each call); space: the
        // phone's free space (null: plenty); store: the visitor's store (null: DeviceStateStore.Current, read at each call; a print's own)
        public PackService(IPackSource source, Func<NetState> net = null, IFreeSpace space = null, Func<ICardStateStore> store = null)
        {
            _store = store ?? (() => DeviceStateStore.Current);
            _source = source ?? new InstalledPackSource();
            _net = net ?? (() => AppNetwork.Service != null ? AppNetwork.Service.State : NetState.Offline);
            _space = space;
        }

        // The source now; a new one stops the old (the dev panel's stand-in on or off)
        public IPackSource Source
        {
            get => _source;
            set
            {
                _source?.Stop();
                _source = value ?? new InstalledPackSource();
                _mayWas = null;
                Changed?.Invoke();
            }
        }

        // Every medium is installed with the app: nothing to download
        public bool Installed => _source.FullBytes <= 0;

        public long FullBytes => _source.FullBytes;
        public long? FreeBytes => _space?.FreeBytes;
        public NetState Network => _net();

        // May the pack download on the network now (the Wi-Fi rule)
        public bool MayLoad => PackRule.MayLoad(AnyNetwork, _net());

        public PackState State => Installed ? PackState.Done : PackRule.Parse(Read(FullKey));

        // The share on the phone, 0..1
        public double Got
        {
            get
            {
                if (Installed) return 1;
                return double.TryParse(Read(GotKey), NumberStyles.Float, CultureInfo.InvariantCulture, out double g) ? Math.Max(0, Math.Min(1, g)) : 0;
            }
        }

        public bool Offered => Read(OfferedKey) == "true";

        // What is left to download, in bytes
        public double NeedBytes => PackRule.NeedBytes(FullBytes, Got);

        // Download asked: Settings' Download or Try again, the offer's Download
        public void Ask()
        {
            if (Installed) return;
            Become(PackRule.Ask(State, MayLoad, Got, FreeBytes, FullBytes));
        }

        // Remove: not on the phone, the share back to 0
        public void Remove()
        {
            if (Installed) return;
            _source.Stop();
            Write(GotKey, "0");
            Write(FullKey, PackRule.Name(PackRule.Remove(State)));
            Changed?.Invoke();
        }

        // The source's progress: the share now
        public void Progress(double got)
        {
            if (State != PackState.Loading) return;
            Write(GotKey, Math.Max(0, Math.Min(1, got)).ToString("0.###", CultureInfo.InvariantCulture));
            var next = PackRule.Progress(PackState.Loading, got, MayLoad);
            if (next == PackState.Loading) Changed?.Invoke();
            else Become(next);
        }

        // The source's end
        public void Finished() => Become(PackRule.Finished(State, MayLoad));

        // The network changed: follow it (the tick calls it when the Wi-Fi rule's answer changes)
        public void NetChanged()
        {
            if (Installed) return;
            Become(PackRule.NetChanged(State, MayLoad, Got, FreeBytes, FullBytes));
        }

        // The offer before the visit is due now (consentShowing: the consent holds the slot)
        public bool OfferDue(bool consentShowing) => !Installed && PackRule.OfferDue(OfferOn, Offered, State, _net(), consentShowing);

        // The offer showed: never again (Not now included; Settings' Downloads still has it)
        public void MarkOffered() => Write(OfferedKey, "true");

        // The host's frame: the network followed, the source ticked
        public void Tick(double dtS)
        {
            bool may = MayLoad;
            if (_mayWas.HasValue && _mayWas.Value != may) NetChanged();
            _mayWas = may;
            _source.Tick(dtS);
        }

        private void Become(PackState next)
        {
            var was = State;
            if (next == PackState.Done) Write(GotKey, "1");
            if (next != was) Write(FullKey, PackRule.Name(next));
            if (next == PackState.Loading && was != PackState.Loading) _source.Start(Got, Progress, Finished);
            else if (was == PackState.Loading && next != PackState.Loading) _source.Stop();
            if (next != was) Changed?.Invoke();
        }

        private string Read(string key)
        {
            var store = _store();
            return store != null && store.TryGet(key, out string v) ? v ?? "" : "";
        }

        private void Write(string key, string value) => _store()?.Set(key, value);
    }

    // The app's visit pack, composed at boot (AppShell's AppPacksHost); read at each call, never cached (a test swaps it)
    public static class AppPacks
    {
        public static PackService Service;

        // Back to a fresh domain (StaticState.ResetAll)
        public static void ResetStaticState() => Service = null;
    }
}
