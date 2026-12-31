using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RavenM.Voice
{
    /// <summary>
    /// For Mac, and for Linux without a sound server. Unity only lets us choose the microphone there. Its functions have to be called by the main
    /// thread, so this only passes the audio on.
    /// </summary>
    public class UnityVoiceDevices : MonoBehaviour, IVoiceDevices
    {
        private const int MAX_QUEUED = 6;

        private class Input : IVoiceInput
        {
            public readonly Queue<short[]> Frames = new Queue<short[]>();
            public volatile bool IsClosed;

            public bool Read(short[] frame)
            {
                lock (Frames)
                {
                    if (Frames.Count == 0)
                        return false;
                    Array.Copy(Frames.Dequeue(), frame, frame.Length);
                    return true;
                }
            }

            public void Close() => IsClosed = true;
        }

        private class Output : IVoiceOutput
        {
            private readonly Queue<short[]> frames = new Queue<short[]>();
            private short[] current;
            /// In frames of the 48 kHz audio, with a fraction if Unity uses another rate
            private double position;
            private bool hasFrame;
            private volatile int underruns;

            public int Underruns => underruns;

            public bool NeedsFrame { get { lock (frames) return frames.Count < MAX_QUEUED; } }

            public void Write(short[] frame)
            {
                lock (frames)
                    frames.Enqueue((short[])frame.Clone());
            }

            public void Fill(float[] data, int channels, double step)
            {
                lock (frames)
                {
                    for (int i = 0; i + channels <= data.Length; i += channels)
                    {
                        if (current == null && frames.Count > 0)
                            current = frames.Dequeue();
                        if (hasFrame && current == null)
                            underruns++;
                        hasFrame = current != null;

                        for (int channel = 0; channel < channels; channel++)
                        {
                            int index = (int)position * 2 + channel;
                            data[i + channel] = hasFrame && channel < 2 ? current[index] / 32768f : 0f;
                        }
                        if (hasFrame && (position += step) >= VoiceEngine.FRAME)
                        {
                            position -= VoiceEngine.FRAME;
                            current = null;
                        }
                    }
                }
            }

            public void Close() { }
        }

        private List<VoiceDevice> inputs = new List<VoiceDevice>();
        private volatile Input input;
        private volatile Output output;
        private volatile string wantedDevice;

        private AudioSource source;
        private AudioClip recording;
        private string recordingDevice;
        private int readPosition;
        private float nextRefresh;
        private double step;

        public List<VoiceDevice> GetInputs()
        {
            lock (this)
                return inputs;
        }

        public List<VoiceDevice> GetOutputs() => new List<VoiceDevice>();

        public IVoiceInput OpenInput(string id)
        {
            wantedDevice = id;
            return input = new Input();
        }

        public IVoiceOutput OpenOutput(string id) => output = new Output();

        private void Start()
        {
            source = gameObject.AddComponent<AudioSource>();
            source.clip = AudioClip.Create("RavenM voice", VoiceEngine.RATE, 2, VoiceEngine.RATE, false);
            source.loop = true;
            source.spatialBlend = 0f;
            source.ignoreListenerPause = true;
            source.ignoreListenerVolume = true;
            step = (double)VoiceEngine.RATE / AudioSettings.outputSampleRate;
            source.Play();
        }

        /// <summary>
        /// Replaces the silence of the clip. Unity reads clips far in advance and in large pieces, so what we want to play
        /// can't be in the clip itself.
        /// </summary>
        private void OnAudioFilterRead(float[] data, int channels)
        {
            var target = output;
            if (target != null && step > 0)
                target.Fill(data, channels, step);
        }

        private void Update()
        {
            if (Time.unscaledTime >= nextRefresh)
            {
                nextRefresh = Time.unscaledTime + 3f;
                var devices = Microphone.devices.Select(name => new VoiceDevice { Id = name, Name = name }).ToList();
                lock (this)
                    inputs = devices;
            }

            var target = input;
            bool isOpen = target != null && !target.IsClosed;
            string device = inputs.Any(x => x.Id == wantedDevice) ? wantedDevice : null;
            if (recording != null && (!isOpen || device != recordingDevice))
            {
                Microphone.End(recordingDevice);
                Destroy(recording);
                recording = null;
            }
            if (!isOpen || inputs.Count == 0)
                return;
            if (recording == null)
            {
                recordingDevice = device;
                recording = Microphone.Start(device, true, 1, VoiceEngine.RATE);
                readPosition = 0;
                if (recording == null)
                    return;
            }

            int available = (Microphone.GetPosition(recordingDevice) - readPosition + recording.samples) % recording.samples;
            var data = new float[VoiceEngine.FRAME * recording.channels];
            for (; available >= VoiceEngine.FRAME; available -= VoiceEngine.FRAME)
            {
                recording.GetData(data, readPosition);
                readPosition = (readPosition + VoiceEngine.FRAME) % recording.samples;

                var frame = new short[VoiceEngine.FRAME];
                for (int i = 0; i < frame.Length; i++)
                    frame[i] = (short)(Mathf.Clamp(data[i * recording.channels], -1f, 1f) * short.MaxValue);
                lock (target.Frames)
                {
                    target.Frames.Enqueue(frame);
                    while (target.Frames.Count > MAX_QUEUED)
                        target.Frames.Dequeue();
                }
            }
        }
    }
}
