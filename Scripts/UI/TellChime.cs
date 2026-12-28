using Godot;

namespace CampCheck.UI;

/// <summary>Two soft notes when somebody sends a tell. They are made here, because EverQuest's files have none for it.</summary>
internal sealed partial class TellChime : Node
{
    private const int Rate = 22050;
    /// <summary>Several tells at once ring once.</summary>
    private const ulong ApartMs = 1500;
    private static AudioStreamWav? _sound;
    private readonly AudioStreamPlayer _player = new() { VolumeDb = -12f };
    private ulong _last;
    internal int Rung { get; private set; }

    internal TellChime()
    {
        Name = "TellChime";
        ProcessMode = ProcessModeEnum.Always;
        AddChild(_player);
    }

    internal void Ring()
    {
        ulong now = Time.GetTicksMsec();
        if (Rung > 0 && now - _last < ApartMs) return;
        _last = now;
        Rung++;
        if (DisplayServer.GetName() == "headless") return;
        _player.Stream = _sound ??= Make();
        _player.Play();
    }

    private static AudioStreamWav Make()
    {
        const double second = .13, length = .75;
        var data = new byte[(int)(Rate * length) * 2];
        for (int i = 0; i < data.Length / 2; i++)
        {
            double t = (double)i / Rate;
            double Note(double hertz, double from) => t < from ? 0 : Math.Min(1, (t - from) / .006) * Math.Exp(-(t - from) * 7) * (Math.Sin(Math.Tau * hertz * (t - from)) + .25 * Math.Sin(Math.Tau * 2 * hertz * (t - from)));
            BitConverter.TryWriteBytes(data.AsSpan(i * 2), (short)(9000 * (Note(659.3, 0) + Note(880, second)) * Math.Min(1, (length - t) / .05)));
        }
        return new AudioStreamWav { Format = AudioStreamWav.FormatEnum.Format16Bits, MixRate = Rate, Data = data };
    }
}
