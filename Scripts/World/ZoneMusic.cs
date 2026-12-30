using CampCheck.UI;
using Godot;
using System.Buffers.Binary;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace CampCheck.World;

// A scene-tree player can finish fading after the old zone is unloaded.
/// <param name="zone">The zone whose music plays. In a joined zone that changes on the way.</param>
internal sealed partial class ZoneMusic(string assets, Func<string> zone) : Node
{
    private ZonePlayer? _player;
    public override void _Ready()
    {
        if (DisplayServer.GetName() == "headless" || OS.HasFeature("dedicated_server")) return;
        Callable.From(Attach).CallDeferred();
    }

    private void Attach()
    {
        if (!IsInsideTree()) return;
        var root = GetTree().Root;
        _player = root.GetNodeOrNull<ZonePlayer>("ZonePlayer");
        if (_player == null)
        {
            _player = new ZonePlayer { Name = "ZonePlayer", Bus = GameSettings.MusicBus };
            root.AddChild(_player);
        }
        _player.Request(this, assets, _playing = zone());
    }

    private string _playing = "";
    private double _look;

    public override void _Process(double delta)
    {
        if (_player == null || (_look += delta) < 2) return;
        _look = 0;
        if (zone() is var now && now != _playing) _player.Request(this, assets, _playing = now);
    }

    public override void _ExitTree()
    {
        if (IsInstanceValid(_player)) _player!.Release(this);
    }
}

internal sealed partial class ZonePlayer : AudioStreamPlayer
{
    private ZoneMusic? _owner;
    private (string Path, int Index) _current, _wanted;
    private float _gain;
    private LocalSequence? _sequence;
    /// <summary>Windows takes up to a quarter of a second to open its synthesizer, so that happens on another thread.</summary>
    private Task<LocalSequence>? _opening;

    internal void Release(ZoneMusic owner)
    {
        if (_owner != owner) return;
        _owner = null;
        _wanted = default;
    }

    internal void Request(ZoneMusic owner, string assets, string zone)
    {
        _owner = owner;
        _wanted = default;
        if (zone.Length == 0 || !zone.All(c => char.IsAsciiLetterOrDigit(c) || c == '_')) return;
        foreach (var folder in EqObjectModels.SoundFolders(assets))
        {
            if (!Directory.Exists(folder)) continue;
            var stem = Path.Combine(folder,zone);
            if (File.Exists(stem+".emt"))
            {
                try
                {
                    foreach (var row in File.ReadLines(stem+".emt").Select(line => line.Split(',')))
                    {
                        if (row.Length < 4 || row[3] != "0" || !row[1].EndsWith(".mp3",StringComparison.OrdinalIgnoreCase)
                            || Path.GetFileName(row[1]) != row[1] || !File.Exists(Path.Combine(folder,row[1]))) continue;
                        _wanted=(Path.Combine(folder,row[1]),0);
                        return;
                    }
                }
                catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
            }
            foreach (string suffix in new[]{ ".mp3", "1.mp3", ".xmi" })
            {
                if (!File.Exists(stem+suffix) || (suffix == ".xmi" && !OperatingSystem.IsWindows())) continue;
                int index = 0;
                if (suffix == ".xmi" && File.Exists(stem+".emt"))
                {
                    try
                    {
                        var theme = File.ReadLines(stem+".emt").Select(line => line.Split(','))
                            .Where(f => f.Length > 17 && f[1].Equals(zone+suffix,StringComparison.OrdinalIgnoreCase) && f[3]=="0")
                            .OrderByDescending(f => float.TryParse(f[14],System.Globalization.CultureInfo.InvariantCulture,out float range) ? range : 0)
                            .FirstOrDefault();
                        if (theme != null) int.TryParse(theme[17],out index);
                    }
                    catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
                }
                _wanted = (stem+suffix,index);
                return;
            }
        }
    }

    public override void _Process(double delta)
    {
        if (_opening is { } opening)
        {
            if (!opening.IsCompleted) return;
            _opening = null;
            if (opening.IsCompletedSuccessfully) _sequence = opening.Result;
            else GD.PushWarning("Zone music unavailable. " + opening.Exception!.GetBaseException().Message);
        }
        if (_current == default && _wanted == default) return;
        _gain = Mathf.MoveToward(_gain, _current == _wanted ? .25f : 0f, (float)delta * .16f);
        VolumeDb = Mathf.LinearToDb(Math.Max(.00001f,_gain));
        _sequence?.Advance(delta,_gain * BusGain("Master") * BusGain(Bus));
        if (_current == _wanted || _gain > 0) return;
        Stop();
        Stream = null;
        var old = _sequence;
        _sequence = null;
        _current = _wanted;
        if (_current.Path?.EndsWith(".xmi") == true)
        {
            var (path, index) = _current;
            _opening = Task.Run(() =>
            {
                old?.Dispose();
                return new LocalSequence(File.ReadAllBytes(path), index);
            });
            return;
        }
        if (old != null) Task.Run(old.Dispose);
        if (_current == default) return;
        try
        {
            var bytes = File.ReadAllBytes(_current.Path!);
            var audio = AudioStreamMP3.LoadFromBuffer(bytes);
            if (audio == null) return;
            audio.Loop = true;
            Stream = audio;
            Play();
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or InvalidDataException or OverflowException)
        {
            GD.PushWarning("Zone music unavailable. "+e.Message);
        }
    }

    private static float BusGain(string bus)
    {
        int i = AudioServer.GetBusIndex(bus);
        return i < 0 || AudioServer.IsBusMute(i) ? 0 : Mathf.DbToLinear(AudioServer.GetBusVolumeDb(i));
    }

    public override void _ExitTree()
    {
        _opening?.ContinueWith(late => { if (late.IsCompletedSuccessfully) late.Result.Dispose(); });
        _sequence?.Dispose();
    }
}

// Read the selected local XMIDI stream in memory. Only live channel messages go to Windows.
internal sealed class LocalSequence : IDisposable
{
    [DllImport("winmm.dll")] private static extern uint midiOutOpen(out nint handle,uint device,nint callback,nint data,uint flags);
    [DllImport("winmm.dll")] private static extern uint midiOutShortMsg(nint handle,uint message);
    [DllImport("winmm.dll")] private static extern uint midiOutReset(nint handle);
    [DllImport("winmm.dll")] private static extern uint midiOutClose(nint handle);
    private nint _device;
    private readonly List<(int Tick,int Data)> _events = [];
    private readonly int[] _volume = new int[16];
    private int _next;
    private double _clock;
    private float _gain = -1;

    internal LocalSequence(byte[] bytes,int index)
    {
        var chunks = new List<(int Start,int Size)>();
        for (int i=0;i<=bytes.Length-8;i++)
        {
            if (!bytes.AsSpan(i,4).SequenceEqual("EVNT"u8)) continue;
            int length = BinaryPrimitives.ReadInt32BigEndian(bytes.AsSpan(i+4));
            if (length <= 0 || length > bytes.Length-i-8) throw new InvalidDataException("Invalid XMIDI chunk");
            chunks.Add((i+8,length));
            i += 7+length;
        }
        if (chunks.Count == 0) throw new InvalidDataException("Missing XMIDI events");
        var (pos,size) = chunks[index >= 0 && index < chunks.Count ? index : 0];
        int end = pos+size, tick = 0;
        int Read() => pos < end ? bytes[pos++] : throw new InvalidDataException("Truncated XMIDI");
        int Length()
        {
            int value=0, b;
            do { b=Read(); value=checked(value*128+(b&127)); } while (b>=128);
            return value;
        }
        while (pos < end)
        {
            int status = Read();
            if (status < 128) { tick=checked(tick+status); continue; }
            if (status >= 240)
            {
                if (status == 255 && Read()==47) break;
                int skip=Length();
                if (skip>end-pos) throw new InvalidDataException("Invalid XMIDI length");
                pos+=skip;
                continue;
            }
            int type=status>>4, a=Read()&127, b=type is 12 or 13 ? 0 : Read()&127;
            if (type==11 && a>=110) continue;
            _events.Add((tick,status | a<<8 | b<<16));
            if (type==9) _events.Add((checked(tick+Length()),(status-16) | a<<8));
        }
        _events=_events.OrderBy(e=>e.Tick).ToList();
        if (_events.Count==0) throw new InvalidDataException("Empty XMIDI");
        Array.Fill(_volume,100);
        // A volume of nothing is not enough here: Windows plays this itself, past the game's own output.
        if (WindowSetup.IsSilent || midiOutOpen(out _device,uint.MaxValue,0,0,0)!=0) _device=0;
    }

    private void Volume(int ch) => midiOutShortMsg(_device,(uint)(0x7b0 | ch | (int)(_volume[ch]*_gain)<<16));
    internal void Advance(double delta,float gain)
    {
        if (_device==0) return;
        gain=Math.Clamp(gain,0,1);
        if (gain!=_gain)
        {
            _gain=gain;
            for (int i=0;i<16;i++) Volume(i);
        }
        _clock+=delta*120;
        while (_next<_events.Count && _events[_next].Tick<=_clock)
        {
            int data=_events[_next++].Data;
            if ((data&0xfff0)==0x7b0)
            {
                int ch=data&15;
                _volume[ch]=data>>16;
                Volume(ch);
            }
            else midiOutShortMsg(_device,(uint)data);
        }
        if (_next==_events.Count && _clock>_events[^1].Tick+120)
        {
            midiOutReset(_device);
            Array.Fill(_volume,100);
            _next=0;
            _clock=0;
            _gain=-1;
        }
    }

    public void Dispose()
    {
        if (_device==0) return;
        midiOutReset(_device);
        midiOutClose(_device);
        _device=0;
    }
}
