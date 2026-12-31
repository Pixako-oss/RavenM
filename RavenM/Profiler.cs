using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

namespace RavenM
{
    /// <summary>
    /// Records how long frames take, how much of that is due to us, and what goes over the network.
    /// One key starts and stops it, and the result is written to a text file.
    /// </summary>
    public class Profiler : MonoBehaviour
    {
        public enum Section
        {
            Receive,
            Relay,
            SendFlags,
            SendActors,
            SendVehicles,
            SendProjectiles,
            SendDestructibles,
            SendGameState,
            ChatGui,
            IngameGui,
            NameTags,
            LobbyUpdate,
            LobbyGui,
        }

        private class SectionStats
        {
            public long Started;
            public long Total;
            public long Worst;
            public int Calls;
        }

        private class PacketStats
        {
            public int Count;
            public long RawBytes;
            public long WireBytes;
        }

        private const float MAX_DURATION = 600f;

        public static bool IsRecording { get; private set; }

        private static readonly SectionStats[] sections = Enum.GetValues(typeof(Section)).Cast<Section>().Select(_ => new SectionStats()).ToArray();
        private static readonly Dictionary<PacketType, PacketStats> packetsIn = new Dictionary<PacketType, PacketStats>();
        private static readonly Dictionary<PacketType, PacketStats> packetsOut = new Dictionary<PacketType, PacketStats>();
        private static readonly PacketStats relayed = new PacketStats();
        private static readonly List<float> frames = new List<float>();

        private float startTime;
        private int startCollections;
        private long lastMemory;
        private long allocated;
        private int worstPing;

        private string message = string.Empty;
        private float messageUntil = 0f;

        // The main thread is the only one that uses these.
        public static void Begin(Section section)
        {
            if (IsRecording)
                sections[(int)section].Started = Stopwatch.GetTimestamp();
        }

        public static void End(Section section)
        {
            var stats = sections[(int)section];
            if (!IsRecording || stats.Started == 0)
                return;

            long elapsed = Stopwatch.GetTimestamp() - stats.Started;
            stats.Started = 0;
            stats.Total += elapsed;
            stats.Worst = Math.Max(stats.Worst, elapsed);
            stats.Calls++;
        }

        public static void CountPacketIn(PacketType type, int bytes)
        {
            if (IsRecording)
                Count(packetsIn, type, bytes, bytes);
        }

        public static void CountPacketOut(PacketType type, int rawBytes, int wireBytes)
        {
            if (IsRecording)
                Count(packetsOut, type, rawBytes, wireBytes);
        }

        public static void CountRelayed(int bytes)
        {
            if (!IsRecording)
                return;

            relayed.Count++;
            relayed.WireBytes += bytes;
        }

        private static void Count(Dictionary<PacketType, PacketStats> packets, PacketType type, int rawBytes, int wireBytes)
        {
            if (!packets.TryGetValue(type, out var stats))
                packets[type] = stats = new PacketStats();

            stats.Count++;
            stats.RawBytes += rawBytes;
            stats.WireBytes += wireBytes;
        }

        private void Update()
        {
            if (Input.GetKeyDown(Settings.profilerKeybind.Value.MainKey))
            {
                if (IsRecording)
                    StopRecording();
                else
                    StartRecording();
                return;
            }

            if (!IsRecording)
                return;

            frames.Add(Time.unscaledDeltaTime * 1000f);

            // Only what was allocated is of interest, so skip the frames where memory was freed.
            long memory = GC.GetTotalMemory(false);
            if (memory > lastMemory)
                allocated += memory - lastMemory;
            lastMemory = memory;

            worstPing = Math.Max(worstPing, IngameNetManager.instance.Ping);

            if (Time.realtimeSinceStartup - startTime > MAX_DURATION)
                StopRecording();
        }

        private void OnGUI()
        {
            if (IsRecording)
                GUI.Label(new Rect(10, 10, 600, 25), $"Recording performance, press {Settings.profilerKeybind.Value.MainKey} to stop");
            else if (Time.realtimeSinceStartup < messageUntil)
                GUI.Label(new Rect(10, 10, 1200, 25), message);
        }

        private void StartRecording()
        {
            foreach (var stats in sections)
            {
                stats.Started = 0;
                stats.Total = 0;
                stats.Worst = 0;
                stats.Calls = 0;
            }
            packetsIn.Clear();
            packetsOut.Clear();
            relayed.Count = 0;
            relayed.WireBytes = 0;
            frames.Clear();

            startTime = Time.realtimeSinceStartup;
            startCollections = GC.CollectionCount(0);
            lastMemory = GC.GetTotalMemory(false);
            allocated = 0;
            worstPing = 0;

            IsRecording = true;
        }

        private void StopRecording()
        {
            IsRecording = false;
            messageUntil = Time.realtimeSinceStartup + 10f;

            if (frames.Count == 0)
            {
                message = "Nothing was recorded";
                return;
            }

            try
            {
                var directory = Path.Combine(BepInEx.Paths.BepInExRootPath, "RavenM-profiles");
                Directory.CreateDirectory(directory);
                var path = Path.Combine(directory, $"profile-{DateTime.Now:yyyyMMdd-HHmmss}.txt");
                File.WriteAllText(path, CreateReport());

                message = $"Saved to {path}";
                Plugin.logger.LogInfo($"Saved performance recording to {path}");
            }
            catch (Exception e)
            {
                message = $"Could not save the recording: {e.Message}";
                Plugin.logger.LogError(e);
            }
        }

        private string CreateReport()
        {
            float seconds = Time.realtimeSinceStartup - startTime;
            var net = IngameNetManager.instance;
            var report = new StringBuilder();

            void Line(FormattableString line) => report.AppendLine(line.ToString(CultureInfo.InvariantCulture));

            Line($"RavenM performance recording, {DateTime.Now:yyyy-MM-dd HH:mm}");
            Line($"RavenM build {Plugin.BuildGUID}");
            Line($"{SystemInfo.processorType}, {SystemInfo.graphicsDeviceName}, {SystemInfo.systemMemorySize} MB");
            Line($"Role: {(net.IsHost ? "host" : net.IsClient ? "client" : "not in a multiplayer match")}, connections: {(net.IsHost ? net.ServerConnections.Count : net.isConnectedToServer ? 1 : 0)}, ping: {net.Ping} ms now, {worstPing} ms at worst");
            Line($"Actors: {(ActorManager.instance != null && ActorManager.instance.actors != null ? ActorManager.instance.actors.Count : 0)} ({net.OwnedActors.Count} ours), vehicles: {net.ClientVehicles.Count} ({net.OwnedVehicles.Count} ours), destructibles: {net.ClientDestructibles.Count}, projectiles: {net.ClientProjectiles.Count}");
            Line($"");

            var sorted = frames.OrderBy(x => x).ToList();
            float Percentile(float p) => sorted[Mathf.Min(sorted.Count - 1, (int)(sorted.Count * p))];
            float average = frames.Average();

            Line($"Recorded {seconds:F1} s, {frames.Count} frames");
            Line($"Frame time (ms): average {average:F2}, median {Percentile(0.5f):F2}, 95% {Percentile(0.95f):F2}, 99% {Percentile(0.99f):F2}, worst {sorted[sorted.Count - 1]:F2}");
            Line($"Average FPS: {1000f / average:F1}, frames over 33 ms: {frames.Count(x => x > 33.4f)}, over 100 ms: {frames.Count(x => x > 100f)}");
            Line($"Memory allocated by the game and all mods: {allocated / 1024f / seconds:F0} KB/s, garbage collections: {GC.CollectionCount(0) - startCollections}");
            Line($"");

            float toMs = 1000f / Stopwatch.Frequency;
            Line($"{"RavenM section",-20}{"calls/s",10}{"avg ms",10}{"worst ms",10}{"ms/frame",10}");
            long total = 0;
            for (int i = 0; i < sections.Length; i++)
            {
                var stats = sections[i];
                if (stats.Calls == 0)
                    continue;

                total += stats.Total;
                Line($"{(Section)i,-20}{stats.Calls / seconds,10:F1}{stats.Total * toMs / stats.Calls,10:F3}{stats.Worst * toMs,10:F2}{stats.Total * toMs / frames.Count,10:F3}");
            }
            float ours = total * toMs / frames.Count;
            Line($"{"Total",-20}{"",30}{ours,10:F3}  ({ours / average * 100f:F1}% of the frame time)");
            report.AppendLine("This does not include our small patches inside of the game's own code.");
            Line($"");

            AppendPackets(report, "Sent", packetsOut, seconds);
            AppendPackets(report, "Received", packetsIn, seconds);

            if (net.IsHost)
                Line($"Relayed to players: {relayed.Count / seconds:F1} packets/s, {relayed.WireBytes / 1024f / seconds:F2} KB/s");

            return report.ToString();
        }

        private static void AppendPackets(StringBuilder report, string title, Dictionary<PacketType, PacketStats> packets, float seconds)
        {
            void Line(FormattableString line) => report.AppendLine(line.ToString(CultureInfo.InvariantCulture));

            Line($"{title,-26}{"packets/s",10}{"KB/s",10}{"avg bytes",10}{"unpacked",10}");
            foreach (var kv in packets.OrderByDescending(x => x.Value.WireBytes))
            {
                var stats = kv.Value;
                // We only know the unpacked size of our own.
                string unpacked = packets == packetsOut ? (stats.RawBytes / stats.Count).ToString() : "-";
                Line($"{kv.Key,-26}{stats.Count / seconds,10:F1}{stats.WireBytes / 1024f / seconds,10:F2}{stats.WireBytes / stats.Count,10}{unpacked,10}");
            }
            Line($"{"Total",-26}{packets.Values.Sum(x => x.Count) / seconds,10:F1}{packets.Values.Sum(x => x.WireBytes) / 1024f / seconds,10:F2}");
            Line($"");
        }
    }
}
