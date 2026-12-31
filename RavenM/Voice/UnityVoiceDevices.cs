using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RavenM.Voice
{
    /// <summary>
    /// For Mac and Linux. Unity only lets us choose the microphone there. Its functions have to be called by the main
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
            private int position;
            private bool hasFrame;
            private volatile int underruns;

            public int Underruns => underruns;

            public bool NeedsFrame { get { lock (frames) return frames.Count < MAX_QUEUED; } }

            public void Write(short[] frame)
            {
                lock (frames)
                    frames.Enqueue((short[])frame.Clone());
            }

            public void Fill(float[] data)
            {
                lock (frames)
                {
                    for (int i = 0; i < data.Length; i++)
                    {
                        if (current == null && frames.Count > 0)
                            current = frames.Dequeue();
                        if (hasFrame && current == null)
                            underruns++;
                        hasFrame = current != null;
                        data[i] = current != null ? current[position++] / 32768f : 0f;
                        if (current != null && position == current.Length)
                        {
                            current = null;
                            position = 0;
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
            source.clip = AudioClip.Create("RavenM voice", VoiceEngine.RATE, 2, VoiceEngine.RATE, true, OnAudioRead);
            source.loop = true;
            source.spatialBlend = 0f;
            source.ignoreListenerPause = true;
            source.ignoreListenerVolume = true;
            source.Play();
        }

        private void OnAudioRead(float[] data)
        {
            var target = output;
            if (target != null)
                target.Fill(data);
            else
                Array.Clear(data, 0, data.Length);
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
