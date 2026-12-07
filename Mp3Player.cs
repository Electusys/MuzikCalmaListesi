using System.Runtime.InteropServices;

namespace MuzikCalmaListesi;

// Windows Media Player COM otomasyonu.
internal sealed class Mp3Player : IDisposable
{
    private dynamic? engine, media, controls, settings;
    private bool loaded, started;

    internal Mp3Player(string path)
    {
        if (!File.Exists(path)) throw new InvalidOperationException("MP3 dosyası bulunamadı: " + path);
        var type = Type.GetTypeFromProgID("WMPlayer.OCX")
            ?? throw new InvalidOperationException("Windows Media Player bileşeni bulunamadı.");
        try
        {
            engine = Activator.CreateInstance(type)!;
            settings = engine.settings;
            settings.autoStart = false;
            controls = engine.controls;
            media = engine.newMedia(path);
        }
        catch { Dispose(); throw; }
    }

    internal string Title => ((string?)media!.getItemInfo("Title"))?.Trim() ?? "";
    internal string Artist => ((string?)media!.getItemInfo("Author"))?.Trim() ?? "";
    internal double Duration => (double)media!.duration;
    internal double Position => (double)controls!.currentPosition;
    internal bool Ended
    {
        get
        {
            int state = engine!.playState;
            if (state == 3) started = true;
            return state == 8 || (started && state == 1);
        }
    }

    internal void Play()
    {
        if (!loaded)
        {
            engine!.currentMedia = media;
            loaded = true;
        }
        controls!.play();
    }

    internal void Pause() => controls!.pause();
    internal void Seek(double seconds) => controls!.currentPosition = seconds;
    internal void Volume(double percent) => settings!.volume = (int)Math.Round(percent);

    public void Dispose()
    {
        try { engine?.close(); }
        finally
        {
            Release((object?)controls);
            Release((object?)settings);
            Release((object?)media);
            Release((object?)engine);
            controls = settings = media = engine = null;
        }
    }

    private static void Release(object? item)
    {
        if (item != null && Marshal.IsComObject(item)) Marshal.ReleaseComObject(item);
    }
}
