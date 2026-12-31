using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Concentus.Enums;
using Concentus.Structs;

namespace RavenM.Voice
{
    public enum VoiceTransmit { Never, Always, WhenLoud }

    /// <summary>
    /// Records, compresses, mixes and plays voices on its own thread, so that a low frame rate can't be heard.
    /// Knows nothing about the game or Steam.
    /// </summary>
    public class VoiceEngine
    {
        public const int RATE = 48000;
        /// 20 ms
        public const int FRAME = RATE / 50;

        /// <summary>
        /// The speaker that plays our own voice for a test.
        /// </summary>
        public const ulong SELF = 0;

        public const float MAX_GAIN = 4f;

        private const byte VERSION = 1;
        private const byte FLAG_LAST = 1;
        private const int HEADER = 4;
        private const int MAX_PACKET = 1000;
        private const int BITRATE = 32000;
        /// How long to go on after the last loud frame, or after the key was released
        private const int HOLD_LOUD = 25;
        private const int HOLD_KEY = 8;
        private const int MAX_OUTGOING = 25;
        private const int DEVICE_TIMEOUT = 2000;
        /// How much louder than the noise a voice is, about 8 dB
        private const float ABOVE_NOISE = 0.13f;
        /// The noise drops with every pause between two words, but only slowly gets louder
        private const float NOISE_FALL = 0.2f;
        private const float NOISE_RISE = 0.0004f;
        /// It is not known yet when the microphone was just opened
        private const float NOISE_RISE_START = 0.02f;
        private const int NOISE_START = 50;
        private const int REPORT_INTERVAL = 30000;

        private readonly IVoiceDevices devices;
        private readonly Action<string> log;
        private readonly Action exchangePackets;
        private readonly Thread thread;
        private volatile bool isStopping;

        /// Set by the main thread
        public volatile bool IsRecording;
        public volatile bool IsPlaying;
        public volatile bool IsTestingSelf;
        public volatile bool IsMuted;
        public volatile VoiceTransmit Transmit;
        public volatile string InputDevice = string.Empty;
        public volatile string OutputDevice = string.Empty;
        public volatile float InputGain = 1f;
        public volatile float OutputGain = 1f;
        public volatile float Threshold = 0.25f;

        /// Set by our thread
        public volatile float Level;
        public volatile bool IsTransmitting;
        public volatile string InputError = string.Empty;
        public volatile string OutputError = string.Empty;
        public volatile List<VoiceDevice> Inputs = new List<VoiceDevice>();
        public volatile List<VoiceDevice> Outputs = new List<VoiceDevice>();

        private volatile bool shouldListDevices;
        private bool hasPacketError;
        private readonly Queue<byte[]> outgoing = new Queue<byte[]>();
        private readonly Dictionary<ulong, VoiceSpeaker> speakers = new Dictionary<ulong, VoiceSpeaker>();

        private IVoiceInput input;
        private IVoiceOutput output;
        private string openInput, openOutput;
        private int inputTime, outputTime;
        private int nextInputTry, nextOutputTry;

        private readonly OpusEncoder encoder;
        private readonly short[] recorded = new short[FRAME];
        private readonly byte[] encoded = new byte[MAX_PACKET];
        private readonly short[] decoded = new short[FRAME];
        private readonly float[] mix = new float[FRAME * 2];
        private readonly short[] mixed = new short[FRAME * 2];
        private short[] previous = new short[FRAME];
        private ushort number;
        private int hold;
        private float noise;
        private int noiseFrames;
        private int lastRun, longestPause, nextReport, reportedUnderruns;

        /// <param name="exchangePackets">sends and receives, called by our thread all the time</param>
        public VoiceEngine(IVoiceDevices devices, Action<string> log, Action exchangePackets = null)
        {
            this.exchangePackets = exchangePackets;
            this.devices = devices;
            this.log = log;
            encoder = OpusEncoder.Create(RATE, 1, OpusApplication.OPUS_APPLICATION_VOIP);
            encoder.Bitrate = BITRATE;
            encoder.Complexity = 4;
            encoder.SignalType = OpusSignal.OPUS_SIGNAL_VOICE;
            thread = new Thread(Run) { IsBackground = true, Name = "RavenM voice", Priority = ThreadPriority.AboveNormal };
            thread.Start();
        }

        public void Stop()
        {
            isStopping = true;
            thread.Join(1000);
        }

        public void ListDevices() => shouldListDevices = true;

        #region Packets

        /// <returns>null if there are none left to send</returns>
        public byte[] GetPacket()
        {
            lock (outgoing)
                return outgoing.Count > 0 ? outgoing.Dequeue() : null;
        }

        public void AddPacket(ulong id, byte[] packet)
        {
            if (packet.Length < HEADER || packet.Length > HEADER + MAX_PACKET || packet[0] != VERSION)
                return;

            VoiceSpeaker speaker;
            lock (speakers)
            {
                if (!speakers.TryGetValue(id, out speaker))
                    speakers[id] = speaker = new VoiceSpeaker();
            }
            var data = new byte[packet.Length - HEADER];
            Buffer.BlockCopy(packet, HEADER, data, 0, data.Length);
            speaker.Add((ushort)(packet[2] | packet[3] << 8), (packet[1] & FLAG_LAST) != 0, data);
        }

        public void SetGain(ulong id, float left, float right)
        {
            lock (speakers)
            {
                if (!speakers.TryGetValue(id, out var speaker))
                    return;
                speaker.LeftGain = left;
                speaker.RightGain = right;
            }
        }

        public bool IsSpeaking(ulong id)
        {
            lock (speakers)
                return speakers.TryGetValue(id, out var speaker) && speaker.IsSpeaking && speaker.LeftGain + speaker.RightGain > 0f;
        }

        public void RemoveSpeaker(ulong id)
        {
            lock (speakers)
                speakers.Remove(id);
        }

        #endregion

        private static int Now => Environment.TickCount;

        private void Run()
        {
            try
            {
                while (!isStopping)
                {
                    if (shouldListDevices)
                    {
                        shouldListDevices = false;
                        // Takes long enough to be heard.
                        ThreadPool.QueueUserWorkItem(_ => UpdateDevices());
                    }
                    UpdateInput();
                    ExchangePackets();
                    UpdateOutput();
                    Report();
                    Thread.Sleep(input != null || output != null ? 4 : 50);
                }
            }
            catch (Exception e)
            {
                log($"Voice chat has stopped: {e}");
                InputError = OutputError = "Voice chat has stopped because of an error.";
            }
            finally
            {
                CloseInput();
                CloseOutput();
            }
        }

        private void ExchangePackets()
        {
            try
            {
                exchangePackets?.Invoke();
            }
            catch (Exception e)
            {
                if (!hasPacketError)
                    log($"Could not exchange voices: {e}");
                hasPacketError = true;
            }
        }

        /// <summary>
        /// Writes to the log why there may have been gaps.
        /// </summary>
        private void Report()
        {
            if (output == null)
            {
                lastRun = 0;
                reportedUnderruns = 0;
                nextReport = Now + REPORT_INTERVAL;
                return;
            }
            if (lastRun != 0)
                longestPause = Math.Max(longestPause, Now - lastRun);
            lastRun = Now;
            if (Now - nextReport < 0)
                return;
            nextReport = Now + REPORT_INTERVAL;

            int lost = 0, late = 0, dropped = 0;
            lock (speakers)
            {
                foreach (var speaker in speakers.Values)
                {
                    lost += Interlocked.Exchange(ref speaker.Lost, 0);
                    late += Interlocked.Exchange(ref speaker.Late, 0);
                    dropped += Interlocked.Exchange(ref speaker.Dropped, 0);
                }
            }
            int underruns = output.Underruns - reportedUnderruns;
            reportedUnderruns = output.Underruns;
            if (underruns + lost + late + dropped > 0)
                log($"Voice gaps in the last {REPORT_INTERVAL / 1000} s: {underruns} times nothing to play, {lost} packets lost, {late} late, {dropped} dropped. Longest pause: {longestPause} ms.");
            longestPause = 0;
        }

        private void UpdateDevices()
        {
            try
            {
                Inputs = devices.GetInputs();
                Outputs = devices.GetOutputs();
            }
            catch (Exception e)
            {
                log($"Could not list the audio devices: {e}");
            }
        }

        #region Input

        private void CloseInput()
        {
            input?.Close();
            input = null;
            Level = 0f;
            hold = 0;
            noise = 0f;
            noiseFrames = 0;
            // The others would wait for the next packet otherwise.
            if (IsTransmitting)
                Send(new byte[0], 0, true);
            IsTransmitting = false;
        }

        private void UpdateInput()
        {
            if (input != null && (!IsRecording || openInput != InputDevice))
            {
                CloseInput();
                nextInputTry = Now;
            }
            if (!IsRecording)
            {
                InputError = string.Empty;
                nextInputTry = Now;
                return;
            }

            try
            {
                if (input == null)
                {
                    if (Now - nextInputTry < 0)
                        return;
                    openInput = InputDevice;
                    input = devices.OpenInput(openInput);
                    inputTime = Now;
                }

                while (input.Read(recorded))
                {
                    inputTime = Now;
                    InputError = string.Empty;
                    ProcessInput();
                }
                if (Now - inputTime > DEVICE_TIMEOUT)
                    throw new TimeoutException("The microphone does not send anything.");
            }
            catch (Exception e)
            {
                if (InputError == string.Empty)
                    log($"Microphone error: {e}");
                InputError = "The microphone can't be used. Is it plugged in, and may the game use it?";
                CloseInput();
                nextInputTry = Now + DEVICE_TIMEOUT;
            }
        }

        private void ProcessInput()
        {
            float gain = InputGain;
            float power = 0f;
            for (int i = 0; i < FRAME; i++)
            {
                float sample = Limit(recorded[i] / 32768f * gain);
                power += sample * sample;
                recorded[i] = (short)(sample * short.MaxValue);
            }
            // From -60 dB to 0 dB
            float level = 1f + 20f * (float)Math.Log10(Math.Sqrt(power / FRAME) + 1e-6) / 60f;
            Level = Math.Max(0f, Math.Min(1f, level));
            bool isLoud = Level >= Math.Max(Threshold, Math.Min(noise + ABOVE_NOISE, 0.9f));
            noise = Level < noise ? noise + (Level - noise) * NOISE_FALL : Math.Min(Level, noise + (noiseFrames++ < NOISE_START ? NOISE_RISE_START : NOISE_RISE));

            if (IsMuted)
            {
                // Neither the rest of the sentence nor the moment before unmuting may be heard.
                hold = 0;
                if (IsTransmitting)
                    Send(new byte[0], 0, true);
                IsTransmitting = false;
                Array.Clear(previous, 0, FRAME);
                return;
            }

            var transmit = Transmit;
            if (transmit == VoiceTransmit.Always)
                hold = HOLD_KEY;
            else if (transmit == VoiceTransmit.WhenLoud && isLoud)
                hold = HOLD_LOUD;
            else if (hold > 0)
                hold--;

            if (hold > 0)
            {
                // The beginning of a word is often too quiet.
                if (!IsTransmitting && transmit == VoiceTransmit.WhenLoud)
                    Encode(previous, false);
                Encode(recorded, false);
                IsTransmitting = true;
            }
            else if (IsTransmitting)
            {
                Encode(recorded, true);
                IsTransmitting = false;
            }
            Array.Copy(recorded, previous, FRAME);
        }

        private void Encode(short[] frame, bool isLast)
        {
            int length = encoder.Encode(frame, 0, FRAME, encoded, 0, encoded.Length);
            Send(encoded, length, isLast);
        }

        private void Send(byte[] data, int length, bool isLast)
        {
            var packet = new byte[HEADER + length];
            packet[0] = VERSION;
            packet[1] = isLast ? FLAG_LAST : (byte)0;
            packet[2] = (byte)number;
            packet[3] = (byte)(number >> 8);
            number++;
            Buffer.BlockCopy(data, 0, packet, HEADER, length);

            if (IsTestingSelf)
            {
                AddPacket(SELF, packet);
                SetGain(SELF, 1f, 1f);
            }

            lock (outgoing)
            {
                outgoing.Enqueue(packet);
                // Nobody takes them while the game is loading.
                while (outgoing.Count > MAX_OUTGOING)
                    outgoing.Dequeue();
            }
        }

        #endregion

        #region Output

        private void CloseOutput()
        {
            output?.Close();
            output = null;
        }

        private void UpdateOutput()
        {
            if (output != null && (!IsPlaying || openOutput != OutputDevice))
            {
                CloseOutput();
                nextOutputTry = Now;
            }
            if (!IsPlaying)
            {
                OutputError = string.Empty;
                nextOutputTry = Now;
                return;
            }

            try
            {
                if (output == null)
                {
                    if (Now - nextOutputTry < 0)
                        return;
                    openOutput = OutputDevice;
                    output = devices.OpenOutput(openOutput);
                    outputTime = Now;
                }

                while (output.NeedsFrame)
                {
                    Mix();
                    output.Write(mixed);
                    outputTime = Now;
                    OutputError = string.Empty;
                }
                if (Now - outputTime > DEVICE_TIMEOUT)
                    throw new TimeoutException("The device does not play anything.");
            }
            catch (Exception e)
            {
                if (OutputError == string.Empty)
                    log($"Voice output error: {e}");
                OutputError = "Voices can't be played on this device.";
                CloseOutput();
                nextOutputTry = Now + DEVICE_TIMEOUT;
            }
        }

        private void Mix()
        {
            Array.Clear(mix, 0, mix.Length);

            KeyValuePair<ulong, VoiceSpeaker>[] all;
            lock (speakers)
                all = speakers.ToArray();

            foreach (var pair in all)
            {
                var speaker = pair.Value;
                if (!speaker.Read(decoded))
                    continue;

                // Changing it at once would click.
                float left = speaker.PreviousLeft, right = speaker.PreviousRight;
                float leftStep = (speaker.LeftGain - left) / FRAME, rightStep = (speaker.RightGain - right) / FRAME;
                for (int i = 0; i < FRAME; i++)
                {
                    float sample = decoded[i] / 32768f;
                    mix[i * 2] += sample * (left += leftStep);
                    mix[i * 2 + 1] += sample * (right += rightStep);
                }
                speaker.PreviousLeft = left;
                speaker.PreviousRight = right;
            }

            float gain = OutputGain;
            for (int i = 0; i < mix.Length; i++)
                mixed[i] = (short)(Limit(mix[i] * gain) * short.MaxValue);
        }

        /// <summary>
        /// Rounds off what is too loud, instead of cutting it off.
        /// </summary>
        private static float Limit(float sample)
        {
            const float START = 0.7f;
            float loudness = Math.Abs(sample);
            if (loudness <= START)
                return sample;
            loudness = START + (1f - START) * (float)Math.Tanh((loudness - START) / (1f - START));
            return sample < 0f ? -loudness : loudness;
        }

        #endregion
    }
}
