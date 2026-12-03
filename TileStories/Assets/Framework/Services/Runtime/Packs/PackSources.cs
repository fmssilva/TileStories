using System;

namespace TileStories.Services
{
    // Where the visit pack's bytes come from, and the phone's free space.
    // The visit pack's source (PackService runs it): its size, a download from a share (0..1) with its progress and its end, a stop that
    // keeps the share, and the host's frame tick. January ships every medium in the app (InstalledPackSource: nothing to download, the
    // pack on the phone at once); a development build tries the states over StandInPackSource; PUB's Addressables download joins here.
    public interface IPackSource
    {
        // What a whole download takes, in bytes (0: every medium is installed with the app)
        long FullBytes { get; }

        // Download from the share already on the phone; progress hands the share now, done its end
        void Start(double fromGot, Action<double> progress, Action done);

        // Stop now; the share downloaded stays (PacksSlice.got)
        void Stop();

        // The host's frame (unscaled seconds since the last one)
        void Tick(double dtS);
    }

    // Every medium installed with the app (the January tests): nothing to download, the pack reads as on the phone
    public sealed class InstalledPackSource : IPackSource
    {
        public long FullBytes => 0;
        public void Start(double fromGot, Action<double> progress, Action done) => done?.Invoke();
        public void Stop() { }
        public void Tick(double dtS) { }
    }

    // A stand-in download (a development build's dev panel, the tests): a size and a rate, the share in ten steps of 10 %, Stop keeps it
    public sealed class StandInPackSource : IPackSource
    {
        public const long DefaultBytes = 50L * 1024 * 1024;
        public const double DefaultStepS = 0.6;

        private Action<double> _progress;
        private Action _done;
        private double _got, _sinceStep;

        // Its size, and the seconds one step of 10 % takes
        public long Bytes = DefaultBytes;
        public double StepS = DefaultStepS;

        public long FullBytes => Bytes;
        public bool Running { get; private set; }

        public void Start(double fromGot, Action<double> progress, Action done)
        {
            _got = Math.Max(0, Math.Min(1, fromGot));
            _progress = progress;
            _done = done;
            _sinceStep = 0;
            Running = true;
        }

        public void Stop() => Running = false;

        public void Tick(double dtS)
        {
            if (!Running) return;
            _sinceStep += dtS;
            while (Running && _sinceStep >= StepS)
            {
                _sinceStep -= StepS;
                Step();
            }
        }

        // One step of 10 % now (the tests' clock)
        public void Step()
        {
            if (!Running) return;
            _got = Math.Min(1, Math.Round((_got + 0.1) * 10) / 10);
            _progress?.Invoke(_got);
            if (!Running || _got < 1) return;
            Running = false;
            _done?.Invoke();
        }
    }

    // The phone's free space, in bytes (null: not known, read as plenty)
    public interface IFreeSpace
    {
        long? FreeBytes { get; }
    }

    // The device's free space where the visitor's files live: Android's StatFs over the app's folder (getAvailableBytes, through
    // AndroidJavaObject), the Editor's drive (DriveInfo); a stand-in (the dev panel) wins over both
    public sealed class DeviceFreeSpace : IFreeSpace
    {
        private readonly Func<string> _folder;

        // The dev panel's stand-in (null: the phone's own)
        public long? StandIn;

        public DeviceFreeSpace(Func<string> folder) => _folder = folder;

        public long? FreeBytes => StandIn ?? Phone;

        // The phone's own reading (null when it cannot be read)
        public long? Phone
        {
            get
            {
                try
                {
                    string folder = _folder != null ? _folder() : "";
                    if (string.IsNullOrEmpty(folder)) return null;
#if UNITY_ANDROID && !UNITY_EDITOR
                    using (var stat = new UnityEngine.AndroidJavaObject("android.os.StatFs", folder)) return stat.Call<long>("getAvailableBytes");
#else
                    return new System.IO.DriveInfo(System.IO.Path.GetPathRoot(System.IO.Path.GetFullPath(folder))).AvailableFreeSpace;
#endif
                }
                catch (Exception)
                {
                    return null;
                }
            }
        }
    }
}
