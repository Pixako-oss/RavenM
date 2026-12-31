using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Concentus.Structs;

namespace RavenM.Voice
{
    /// <summary>
    /// The voice of one other player. Packets are held back for a moment, as they don't arrive at an even pace.
    /// </summary>
    public class VoiceSpeaker
    {
        private const int MIN_DELAY = 3;
        private const int MAX_DELAY = 8;
        private const int MAX_QUEUED = 12;
        private const int MAX_CONCEALED = 3;

        private struct Packet
        {
            public byte[] Data;
            public bool IsLast;
        }

        /// Set by the main thread
        public volatile float LeftGain;
        public volatile float RightGain;

        public float PreviousLeft;
        public float PreviousRight;

        /// <summary>
        /// Was there anything to hear in the last frame?
        /// </summary>
        public volatile bool IsSpeaking;

        /// For the log, since the last time it was written
        public int Lost, Late, Dropped;

        private readonly OpusDecoder decoder = OpusDecoder.Create(VoiceEngine.RATE, 1);
        private readonly SortedList<int, Packet> packets = new SortedList<int, Packet>();
        private int next;
        private int delay = MIN_DELAY;
        private int waited;
        private int concealed;
        private bool hasStarted;
        private bool isBuffering = true;
        private bool hadUnderrun;

        public void Add(ushort number, bool isLast, byte[] data)
        {
            lock (packets)
            {
                // The number starts over after 65535.
                int distance = hasStarted ? (short)(number - (ushort)next) : 0;
                if (!hasStarted || Math.Abs(distance) > 250)
                {
                    packets.Clear();
                    isBuffering = true;
                    waited = 0;
                    next = number;
                    distance = 0;
                    hasStarted = true;
                }
                // Between two sentences, late packets of a new one may still come in the wrong order.
                if (distance < 0 && !(isBuffering && distance > -MIN_DELAY))
                    return;
                packets[next + distance] = new Packet { Data = data, IsLast = isLast };
            }
        }

        /// <returns>false for silence</returns>
        public bool Read(short[] frame)
        {
            Packet packet;
            lock (packets)
            {
                if (isBuffering)
                {
                    if (packets.Count == 0 || packets.Count < delay && waited++ < delay && !packets.Values.Any(x => x.IsLast))
                        return IsSpeaking = false;
                    isBuffering = false;
                    waited = 0;
                    next = packets.Keys[0];
                }

                // Too far behind, such as after a loading screen.
                if (packets.Count > MAX_QUEUED)
                {
                    Interlocked.Add(ref Dropped, packets.Count - delay);
                    while (packets.Count > delay)
                        packets.RemoveAt(0);
                    next = packets.Keys[0];
                }

                if (packets.TryGetValue(next, out packet))
                {
                    packets.Remove(next++);
                    concealed = 0;
                }
                else
                {
                    // Lost if there already are later ones, otherwise just late.
                    if (packets.Count > 0)
                    {
                        if (packets.Keys[0] - next > MAX_CONCEALED)
                            next = packets.Keys[0] - 1;
                        next++;
                        Interlocked.Increment(ref Lost);
                    }
                    else if (++concealed > MAX_CONCEALED)
                    {
                        Interlocked.Increment(ref Late);
                        isBuffering = true;
                        concealed = 0;
                        hadUnderrun = true;
                        delay = Math.Min(delay + 1, MAX_DELAY);
                        return IsSpeaking = false;
                    }
                }

                if (packet.IsLast)
                {
                    isBuffering = true;
                    if (!hadUnderrun)
                        delay = Math.Max(delay - 1, MIN_DELAY);
                    hadUnderrun = false;
                }
            }

            try
            {
                // The decoder makes up the sound of a missing packet.
                decoder.Decode(packet.Data, 0, packet.Data?.Length ?? 0, frame, 0, VoiceEngine.FRAME, false);
            }
            catch (Exception)
            {
                // From another player, so it could be anything.
                Array.Clear(frame, 0, frame.Length);
            }
            return IsSpeaking = true;
        }
    }
}
