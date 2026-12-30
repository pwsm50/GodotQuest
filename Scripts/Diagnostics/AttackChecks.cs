using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using CampCheck.Game;
using CampCheck.Game.Characters;
using CampCheck.Net;
using CampCheck.World;
using Godot;

namespace CampCheck.Diagnostics;

/// <summary>
/// What a stranger or a player with a changed game can do to a server: CAMP_CHECK_ATTACKS=1 with --self-test, or the name of one part.
/// It starts a server of its own on this computer and attacks only that. docs/reference/server-attacks.md.
/// </summary>
internal static class AttackChecks
{
    private const string Password = "attack password";

    /// <summary>A bare connection that says whatever it likes.</summary>
    internal sealed class Raider
    {
        internal readonly ENetConnection Host = new();
        internal ENetPacketPeer? Peer;
        internal readonly List<byte[]> Heard = [];
        internal long Received;
        internal bool In, Out;

        internal Raider(int port, string from = "127.0.0.1")
        {
            Host.CreateHostBound(from, 0, 1, Wire.Channels);
            Host.DtlsClientSetup(Wire.CertificateName, TlsOptions.ClientUnsafe());
            Peer = Host.ConnectToHost("127.0.0.1", port, Wire.Channels);
        }

        internal void Pump()
        {
            for (int i = 0; i < 2000 && !Out; i++)
            {
                var got = Host.Service();
                switch ((ENetConnection.EventType)(int)got[0])
                {
                    case ENetConnection.EventType.None: return;
                    case ENetConnection.EventType.Error or ENetConnection.EventType.Disconnect: Out = true; return;
                    case ENetConnection.EventType.Connect: In = true; break;
                    case ENetConnection.EventType.Receive:
                        byte[] data = Peer!.GetPacket();
                        Received += data.Length;
                        if (Heard.Count < 20_000) Heard.Add(data);
                        break;
                }
            }
        }

        internal void Say(byte[] data) { if (!Out && Peer!.GetState() == ENetPacketPeer.PeerState.Connected) Peer.Send(Wire.Steady, data, (int)ENetPacketPeer.FlagReliable); }
        internal void Say(Msg kind, Action<BinaryWriter>? body = null) => Say(Wire.Pack(kind, body));
        internal void Greet() => Say(Msg.Hello, w => { w.Write(Wire.Magic); w.Write(Wire.Protocol); });
        internal void LogIn(string account, string password, bool create = false) => Say(Msg.Login, w => { w.Write(account); w.Write(password); w.Write(""); w.Write(create); });
        internal bool Has(Msg kind) => Heard.Any(d => d.Length > 0 && d[0] == (byte)kind);
        internal byte[]? Last(Msg kind) => Heard.LastOrDefault(d => d.Length > 0 && d[0] == (byte)kind);
        /// <summary>Gone without a word, as when a cable is pulled.</summary>
        internal void Vanish() { Out = true; Host.Destroy(); }
    }

    internal static async Task<int> RunAsync(CampCheckApp app, CmdLineOptions opts)
    {
        string only = OS.GetEnvironment("CAMP_CHECK_ATTACKS");
        var folder = Directory.CreateTempSubdirectory("eq-attacks-");
        string files = Path.Combine(folder.FullName, "server");
        int failures = 0, port;
        using (var probe = new UdpClient(0)) port = ((IPEndPoint)probe.Client.LocalEndPoint!).Port;
        var said = new List<string>();
        var raiders = new List<Raider>();
        void Check(bool ok, string text) { GD.Print($"ATTACK {(ok ? "ok  " : "FAIL")} {text}"); if (!ok) failures++; }
        bool Said(string text) { lock (said) return said.Any(l => l.Contains(text)); }
        int Count(string text) { lock (said) return said.Count(l => l.Contains(text)); }
        async Task Frame()
        {
            await app.ToSignal(app.GetTree(), SceneTree.SignalName.ProcessFrame);
            foreach (var r in raiders.ToList()) r.Pump();
        }
        async Task Wait(double seconds) { for (var clock = Stopwatch.StartNew(); clock.Elapsed.TotalSeconds < seconds;) await Frame(); }
        async Task<bool> Until(Func<bool> done, double seconds = 15)
        {
            for (var clock = Stopwatch.StartNew(); !done();) { if (clock.Elapsed.TotalSeconds > seconds) return false; await Frame(); }
            return true;
        }
        Raider New(string from = "127.0.0.1") { var r = new Raider(port, from); raiders.Add(r); return r; }
        void Drop(Raider r) { raiders.Remove(r); if (!r.Out) r.Vanish(); }

        // The accounts are there before, because a server lets only a few be made in a day.
        var store = new ServerStore(files);
        var made = new Account[8];
        Parallel.For(0, made.Length, i => made[i] = ServerStore.Make($"raider{i}", Password));
        foreach (var account in made) store.Add(account);

        var start = new ProcessStartInfo(OS.GetExecutablePath()) { RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true, UseShellExecute = false };
        foreach (string word in new[] { "--headless", "--log-file", Path.Combine(folder.FullName, "server.log"), "--path", ProjectSettings.GlobalizePath("res://"), "--", "--server", "--server-data", files, "--port", port.ToString(), "--cache", opts.Cache ?? "", "--assets", opts.Assets ?? "" }) start.ArgumentList.Add(word);
        foreach (string name in start.Environment.Keys.Where(k => k.StartsWith("CAMP_CHECK_")).ToList()) start.Environment.Remove(name);
        start.Environment["CAMPCHECK_USER_FOLDER"] = Path.Combine(folder.FullName, "server-user");
        start.Environment["CAMP_CHECK_LOCAL_SERVER"] = "1";
        // The noise needs hundreds of logins, which the gate would not let in from one address.
        if (only != "fuzz") start.Environment["CAMPCHECK_GATE_STRICT"] = "1";
        using var server = Process.Start(start)!;
        void Hear(object _, DataReceivedEventArgs line)
        {
            if (line.Data == null) return;
            lock (said) { said.Add(line.Data); if (said.Count < 400) Console.WriteLine("  server: " + line.Data); }
        }
        server.OutputDataReceived += Hear;
        server.ErrorDataReceived += Hear;
        server.BeginOutputReadLine();
        server.BeginErrorReadLine();
        void Tell(string command) => server.StandardInput.WriteLine(command);
        double Memory() { server.Refresh(); return server.WorkingSet64 / 1048576.0; }

        // How long somebody honest needs to log in, or -1. This is what every attack is about.
        async Task<double> Honest(int account = 0, double seconds = 12)
        {
            var clock = Stopwatch.StartNew();
            // Another home than the attacker's.
            var r = New("127.0.0.2");
            bool greeted = false, asked = false;
            bool got = await Until(() =>
            {
                if (r.In && !greeted) { r.Greet(); greeted = true; }
                if (!asked && r.Has(Msg.Welcome)) { r.LogIn($"raider{account}", Password); asked = true; }
                return r.Has(Msg.LoggedIn) || r.Out;
            }, seconds);
            double took = clock.Elapsed.TotalSeconds;
            got &= r.Has(Msg.LoggedIn);
            r.Peer?.PeerDisconnectNow(Wire.Goodbye);
            await Wait(.1);
            Drop(r);
            return got ? took : -1;
        }
        async Task<Raider> LoggedIn(int account)
        {
            var r = New();
            await Until(() => r.In);
            r.Greet();
            r.LogIn($"raider{account}", Password);
            if (!await Until(() => r.Has(Msg.LoggedIn))) throw new TimeoutException($"raider{account} does not get in");
            return r;
        }
        PlayerMove At(float x) => new((uint)Time.GetTicksMsec(), x, 0, 0, 0, (byte)AvatarAnimState.Idle, 80);
        void Go(Raider r, string name, string zone, string? id = null) => r.Say(Msg.Enter, w => { w.Write(id ?? Guid.NewGuid().ToString("N")); w.Write(zone); new PlayerLook(name, (byte)RaceId.Human, (byte)ClassId.Warrior, (byte)GenderId.Male, 0, 50).Write(w); At(0).Write(w); });

        async Task Part(string name, Func<Task> run)
        {
            if (only != "1" && !only.Split(',').Contains(name)) return;
            GD.Print($"ATTACK --- {name}");
            double before = Memory();
            try { await run(); }
            catch (Exception ex) when (ex is TimeoutException or InvalidOperationException) { Check(false, $"{name}: {ex.Message}"); }
            foreach (var r in raiders.ToList()) Drop(r);
            double took = await Honest();
            Check(took is >= 0 and < 5, $"after it somebody honest logs in, in {took:0.0} s");
            GD.Print($"ATTACK      memory {before:0} to {Memory():0} MB");
        }

        try
        {
            if (!await Until(() => Said("Type help for commands"), 60)) { Check(false, "the server starts"); return failures; }
            GD.Print($"ATTACK      an honest login takes {await Honest():0.0} s");
            var target = new IPEndPoint(IPAddress.Loopback, port);

            await Part("garbage", async () =>
            {
                using var gun = new UdpClient(0);
                gun.Client.ReceiveBufferSize = 4 << 20;
                var random = new Random(1);
                long sent = 0;
                for (int i = 0; i < 20_000; i++)
                {
                    byte[] shot = new byte[random.Next(1, 1400)];
                    random.NextBytes(shot);
                    sent += gun.Send(shot, shot.Length, target);
                    if (i % 500 == 0) await Frame();
                }
                await Wait(1);
                long back = 0;
                while (gun.Available > 0) { IPEndPoint? from = null; back += gun.Receive(ref from).Length; }
                Check(back == 0, $"{sent >> 10} KB of garbage get no answer ({back} bytes)");
            });

            await Part("reflection", async () =>
            {
                // The first word of a real game, taken from one that calls somebody else.
                using var trap = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
                var bait = new Raider(((IPEndPoint)trap.Client.LocalEndPoint!).Port);
                for (int i = 0; i < 200 && trap.Available == 0; i++) { bait.Pump(); await Frame(); }
                IPEndPoint? who = null;
                byte[] hello = trap.Receive(ref who);
                bait.Vanish();
                long sent = 0, back = 0;
                // Each as if from another victim, who never answers.
                var guns = Enumerable.Range(0, 300).Select(_ => new UdpClient(0)).ToList();
                double before = Memory();
                for (int turn = 0; turn < 3; turn++)
                {
                    foreach (var gun in guns) sent += gun.Send(hello, hello.Length, target);
                    await Wait(1);
                }
                await Wait(6);
                foreach (var gun in guns) { while (gun.Available > 0) back += gun.Receive(ref who).Length; gun.Dispose(); }
                Check(back <= sent, $"{sent} bytes that ask for a connection get {back} back");
                GD.Print($"ATTACK      {Memory() - before:0} MB for 300 victims");
            });

            await Part("hellos", async () =>
            {
                using var trap = new UdpClient(new IPEndPoint(IPAddress.Loopback, 0));
                var bait = new Raider(((IPEndPoint)trap.Client.LocalEndPoint!).Port);
                for (int i = 0; i < 200 && trap.Available == 0; i++) { bait.Pump(); await Frame(); }
                IPEndPoint? who = null;
                byte[] hello = trap.Receive(ref who);
                bait.Vanish();
                bool over = false;
                long sent = 0;
                var flood = Task.Run(() =>
                {
                    var guns = Enumerable.Range(0, 200).Select(_ => new UdpClient(0)).ToList();
                    while (!over) { foreach (var gun in guns) sent += gun.Send(hello, hello.Length, target) > 0 ? 1 : 0; System.Threading.Thread.Sleep(20); }
                    foreach (var gun in guns) gun.Dispose();
                });
                double took = 0;
                for (int i = 0; i < 3; i++) { double one = await Honest(i); took = one < 0 || took < 0 ? -1 : Math.Max(took, one); }
                over = true;
                await flood;
                Check(took is >= 0 and < 5, $"during {sent} false beginnings from 200 places somebody honest logs in, in {took:0.0} s");
            });

            await Part("vanish", async () =>
            {
                double before = Memory();
                for (int round = 0; round < 10; round++)
                {
                    var some = Enumerable.Range(0, 30).Select(_ => New()).ToList();
                    await Wait(.7);
                    foreach (var r in some) { raiders.Remove(r); r.Out = true; r.Host.DtlsClientSetup("x", TlsOptions.ClientUnsafe()); r.Host.Destroy(); }
                }
                GD.Print($"ATTACK      {Memory() - before:0} MB for 300 connections that were begun and left");
                double took = await Honest();
                Check(took is >= 0 and < 5, $"somebody honest logs in at once, in {took:0.0} s");
            });

            await Part("big", async () =>
            {
                var some = Enumerable.Range(0, 4).Select(_ => New()).ToList();
                await Until(() => some.All(r => r.In || r.Out));
                byte[] huge = new byte[30 << 20];
                double before = Memory(), most = 0;
                foreach (var r in some) r.Say(huge);
                for (var clock = Stopwatch.StartNew(); clock.Elapsed.TotalSeconds < 12;) { await Frame(); most = Math.Max(most, Memory() - before); }
                Check(most < 40, $"four strangers with 30 MB each cost {most:0} MB");
            });

            await Part("guess", async () =>
            {
                // Between the tries the attacker logs in to an account of their own.
                int tried = 0, answered = 0;
                for (int i = 0; i < 12; i++)
                {
                    var r = New();
                    if (!await Until(() => r.In || r.Out, 5) || r.Out) { Drop(r); continue; }
                    r.Greet();
                    for (int k = 0; k < 2; k++)
                    {
                        int heard = r.Heard.Count(d => d[0] == (byte)Msg.Refused);
                        r.LogIn("raider1", $"wrong guess {i} {k}");
                        tried++;
                        await Until(() => r.Heard.Count(d => d[0] == (byte)Msg.Refused) > heard || r.Out, 5);
                        if (r.Last(Msg.Refused) is { } no && !System.Text.Encoding.UTF8.GetString(no).Contains("Too many")) answered++;
                    }
                    r.LogIn("raider2", Password);
                    await Until(() => r.Has(Msg.LoggedIn) || r.Out, 2);
                    Drop(r);
                }
                Check(answered <= 12, $"of {tried} guesses the server looks at {answered}");
            });

            await Part("fuzz", async () =>
            {
                var watcher = await LoggedIn(3);
                Go(watcher, "Watcherly", "gfaydark");
                await Until(() => watcher.Has(Msg.Creatures), 30);
                var random = new Random(7);
                int sent = 0;
                var kinds = new Queue<int>(Enumerable.Range(0, 256).Where(k => (Msg)k is not Msg.Password && (Enum.IsDefined((Msg)k) || k % 50 == 0)));
                var defined = kinds.ToList();
                async Task Fuzz(int account)
                {
                    int turn = 0;
                    while (kinds.TryDequeue(out int kind))
                    {
                        var r = await LoggedIn(account);
                        Go(r, $"Fuzz{(char)('a' + account)}{(char)('a' + turn / 26)}{(char)('a' + turn++ % 26)}er", "gfaydark");
                        await Until(() => r.Has(Msg.Entered) || r.Out, 5);
                        for (int i = 0; i < 25 && !r.Out; i++)
                        {
                            byte[] body = new byte[random.Next(0, 80)];
                            // Small numbers look like ids and lengths, so they come farther than noise.
                            for (int k = 0; k < body.Length; k++) body[k] = (byte)(random.Next(3) == 0 ? random.Next(256) : random.Next(6));
                            r.Say([(byte)kind, .. body]);
                            sent++;
                            if (i % 5 == 4) await Frame();
                        }
                        await Wait(.1);
                        Drop(r);
                    }
                }
                await Task.WhenAll(new[] { 0, 1, 2, 4, 5, 6, 7 }.Select(Fuzz));
                GD.Print($"ATTACK      {defined.Count} kinds of messages");
                await Wait(1);
                Check(!Said("Unhandled") && !Said("   at CampCheck"), $"{sent} messages of noise cause no error in the server");
                Check(!watcher.Out && !Said("had to stop"), "a player in the same zone does not notice");
            });

            await Part("poison", async () =>
            {
                var r = await LoggedIn(3);
                Go(r, "Poisoner", "gfaydark");
                await Until(() => r.Has(Msg.Creatures), 30);
                foreach (string effect in new[] { "{\"Id\":null,\"Name\":null,\"Source\":null,\"RemainingSeconds\":60}", "{\"Name\":\"x\",\"StatModifiers\":null,\"ResistModifiers\":null,\"RemainingSeconds\":60}", "{\"Name\":\"x\",\"HpPerTick\":-2147483648,\"RemainingSeconds\":1e38}" })
                    for (ushort npc = 1; npc < 12; npc++) r.Say(Msg.Enchant, w => { w.Write(npc); w.Write(false); w.Write(effect); });
                foreach (string item in new[] { "{\"Id\":null}", "null", "{\"Id\":\"x\",\"Count\":-5}", "[]" }) r.Say(Msg.LayDown, w => { w.Write(0f); w.Write(0f); w.Write(0f); w.Write(0); w.WriteText(item); });
                r.Say(Msg.QuestEnter, w => w.Write("{\"Memory\":{\"Marks\":{},\"Zones\":{},\"Keys\":[null]}}"));
                await Wait(8);
                Check(!Said("had to stop"), "nonsense about creatures does not end the zone");
                Check(!Said("   at CampCheck"), "and causes no error");
            });

            await Part("flood", async () =>
            {
                var watcher = await LoggedIn(3);
                Go(watcher, "Watcherly", "gfaydark");
                await Until(() => watcher.Has(Msg.Creatures), 30);
                var r = await LoggedIn(4);
                Go(r, "Flooder", "gfaydark");
                await Until(() => r.Has(Msg.Creatures), 30);
                Tell("load");
                await Wait(.3);
                long before = r.Received;
                double worst = 0;
                for (var clock = Stopwatch.StartNew(); clock.Elapsed.TotalSeconds < 8 && !r.Out;)
                {
                    for (int i = 0; i < 400; i++) r.Say(Msg.Who);
                    await Frame();
                }
                for (int i = 0; i < 5; i++)
                {
                    int heard = watcher.Heard.Count(d => d[0] == (byte)Msg.Who);
                    var clock = Stopwatch.StartNew();
                    watcher.Say(Msg.Who);
                    await Until(() => watcher.Heard.Count(d => d[0] == (byte)Msg.Who) > heard, 10);
                    worst = Math.Max(worst, clock.Elapsed.TotalSeconds);
                }
                Check(worst < 1, $"while somebody floods the server another player waits {worst:0.00} s at most");
                Check(r.Received - before < 3 << 20, $"the flood gets {(r.Received - before) >> 10} KB of answers");
                Tell("load");
                await Wait(.5);
            });

            await Part("saves", async () =>
            {
                var r = await LoggedIn(5);
                string id = Guid.NewGuid().ToString("N");
                var draft = GameplaySession.Sketch("Hoarder", RaceId.Human, ClassId.Warrior, GenderId.Male);
                string world = store.Settings.World;
                string text = System.Text.Json.JsonSerializer.Serialize(new CharacterSave { Id = id, Draft = draft, Level = 1, World = world, Zone = "gfaydark" });
                Go(r, "Hoarder", "gfaydark", id);
                await Until(() => r.Has(Msg.Entered));
                r.Say(Msg.Save, w => { w.Write(id); w.Write(1u); w.WriteText(text); });
                await Until(() => r.Has(Msg.Saved));
                using (var answer = Wire.Open(r.Last(Msg.Saved)!)) { answer.ReadByte(); answer.ReadUInt32(); GD.Print($"ATTACK      a small save: \"{answer.ReadString()}\""); }
                // As long as the server takes them. Reading one takes longer than sending it.
                double held = Memory(), most = 0;
                string full = text[..^1] + ",\"Nothing\":\"" + new string('x', ServerStore.MostCharacter - text.Length - 100) + "\"}";
                for (uint i = 100; i < 400; i++) r.Say(Msg.Save, w => { w.Write(id); w.Write(i); w.WriteText(full); });
                for (var clock = Stopwatch.StartNew(); clock.Elapsed.TotalSeconds < 10;) { await Frame(); most = Math.Max(most, Memory() - held); }
                Check(most < 200, $"300 saves of {ServerStore.MostCharacter >> 20} MB each cost {most:0} MB");
                Drop(r);
                r = await LoggedIn(6);
                Go(r, "Hoarder", "gfaydark", id);
                await Wait(1);
                // Packed it is tiny.
                string fat = text[..^1] + ",\"Nothing\":\"" + new string('x', 15 << 20) + "\"}";
                for (uint i = 2; i < 30; i++) r.Say(Msg.Save, w => { w.Write(id); w.Write(i); w.WriteText(fat); });
                await Wait(6);
                long disk = new DirectoryInfo(files).EnumerateFiles("*", SearchOption.AllDirectories).Sum(f => f.Length);
                Check(disk < 8 << 20, $"a character padded with 15 MB leaves the server's folder at {disk >> 20} MB");
            });

            Tell("load");
            await Wait(.5);
        }
        finally
        {
            try { Tell("stop"); if (!server.WaitForExit(20_000)) server.Kill(); } catch (Exception ex) when (ex is InvalidOperationException or IOException) { }
            Check(!Said("Unhandled"), "the server has had no unhandled error");
            folder.Delete(true);
        }
        GD.Print($"ATTACK finished, {failures} failures");
        return failures;
    }
}
