using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace RavenM.Voice
{
    /// <summary>
    /// Unity always plays on the default device, and Steam always records the one from its own settings.
    /// Windows' wave functions let us choose both.
    /// </summary>
    public class WindowsVoiceDevices : IVoiceDevices
    {
        private const uint WAVE_MAPPER = 0xFFFFFFFF;
        private const uint WAVE_MAPPED = 4;
        private const uint WHDR_DONE = 1;
        private const uint WHDR_INQUEUE = 16;
        private const int WAVERR_BADFORMAT = 32;
        private const uint DRV_QUERYFUNCTIONINSTANCEID = 0x811;
        private const uint DRV_QUERYFUNCTIONINSTANCEIDSIZE = 0x812;

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode, Pack = 1)]
        private struct WaveCaps
        {
            public ushort Manufacturer;
            public ushort Product;
            public uint DriverVersion;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string Name;
            public uint Formats;
            public ushort Channels;
            public ushort Reserved;
            /// Output only
            public uint Support;
        }

        [StructLayout(LayoutKind.Sequential, Pack = 2)]
        private struct WaveFormat
        {
            public ushort FormatTag;
            public ushort Channels;
            public uint SamplesPerSec;
            public uint AvgBytesPerSec;
            public ushort BlockAlign;
            public ushort BitsPerSample;
            public ushort ExtraSize;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct WaveHeader
        {
            public IntPtr Data;
            public uint BufferLength;
            public uint BytesRecorded;
            public IntPtr User;
            public uint Flags;
            public uint Loops;
            public IntPtr Next;
            public IntPtr Reserved;
        }

        [DllImport("winmm.dll")] private static extern uint waveInGetNumDevs();
        [DllImport("winmm.dll", CharSet = CharSet.Unicode)] private static extern int waveInGetDevCapsW(UIntPtr id, out WaveCaps caps, uint size);
        [DllImport("winmm.dll")] private static extern int waveInMessage(UIntPtr id, uint message, IntPtr param1, IntPtr param2);
        [DllImport("winmm.dll")] private static extern int waveInOpen(out IntPtr handle, uint id, ref WaveFormat format, IntPtr callback, IntPtr instance, uint flags);
        [DllImport("winmm.dll")] private static extern int waveInPrepareHeader(IntPtr handle, IntPtr header, int size);
        [DllImport("winmm.dll")] private static extern int waveInUnprepareHeader(IntPtr handle, IntPtr header, int size);
        [DllImport("winmm.dll")] private static extern int waveInAddBuffer(IntPtr handle, IntPtr header, int size);
        [DllImport("winmm.dll")] private static extern int waveInStart(IntPtr handle);
        [DllImport("winmm.dll")] private static extern int waveInReset(IntPtr handle);
        [DllImport("winmm.dll")] private static extern int waveInClose(IntPtr handle);

        [DllImport("winmm.dll")] private static extern uint waveOutGetNumDevs();
        [DllImport("winmm.dll", CharSet = CharSet.Unicode)] private static extern int waveOutGetDevCapsW(UIntPtr id, out WaveCaps caps, uint size);
        [DllImport("winmm.dll")] private static extern int waveOutMessage(UIntPtr id, uint message, IntPtr param1, IntPtr param2);
        [DllImport("winmm.dll")] private static extern int waveOutOpen(out IntPtr handle, uint id, ref WaveFormat format, IntPtr callback, IntPtr instance, uint flags);
        [DllImport("winmm.dll")] private static extern int waveOutPrepareHeader(IntPtr handle, IntPtr header, int size);
        [DllImport("winmm.dll")] private static extern int waveOutUnprepareHeader(IntPtr handle, IntPtr header, int size);
        [DllImport("winmm.dll")] private static extern int waveOutWrite(IntPtr handle, IntPtr header, int size);
        [DllImport("winmm.dll")] private static extern int waveOutReset(IntPtr handle);
        [DllImport("winmm.dll")] private static extern int waveOutClose(IntPtr handle);

        private static readonly int HEADER_SIZE = Marshal.SizeOf(typeof(WaveHeader));
        private static readonly int FLAGS_OFFSET = (int)Marshal.OffsetOf(typeof(WaveHeader), nameof(WaveHeader.Flags));

        private delegate int CapsFunction(UIntPtr id, out WaveCaps caps, uint size);
        private delegate int MessageFunction(UIntPtr id, uint message, IntPtr param1, IntPtr param2);
        private delegate int OpenFunction(out IntPtr handle, uint id, ref WaveFormat format, IntPtr callback, IntPtr instance, uint flags);

        public List<VoiceDevice> GetInputs() => GetDevices(waveInGetNumDevs(), waveInGetDevCapsW, waveInMessage, "Capture");

        public List<VoiceDevice> GetOutputs() => GetDevices(waveOutGetNumDevs(), waveOutGetDevCapsW, waveOutMessage, "Render");

        public IVoiceInput OpenInput(string id) => new Input(FindIndex(GetInputs(), id));

        public IVoiceOutput OpenOutput(string id) => new Output(FindIndex(GetOutputs(), id));

        /// <summary>
        /// Falls back to the default if the device is not plugged in.
        /// </summary>
        private static uint FindIndex(List<VoiceDevice> devices, string id)
        {
            int index = string.IsNullOrEmpty(id) ? -1 : devices.FindIndex(device => device.Id == id);
            return index == -1 ? WAVE_MAPPER : (uint)index;
        }

        private static List<VoiceDevice> GetDevices(uint count, CapsFunction getCaps, MessageFunction message, string kind)
        {
            var devices = new List<VoiceDevice>();
            for (uint i = 0; i < count; i++)
            {
                var id = new UIntPtr(i);
                string name = getCaps(id, out var caps, (uint)Marshal.SizeOf(typeof(WaveCaps))) == 0 ? caps.Name : $"Device {i + 1}";
                string endpoint = GetEndpoint(id, message);
                devices.Add(new VoiceDevice
                {
                    Id = endpoint ?? name,
                    Name = (endpoint != null ? GetFullName(endpoint, kind) : null) ?? name,
                });
            }
            return devices;
        }

        private static string GetEndpoint(UIntPtr id, MessageFunction message)
        {
            var size = Marshal.AllocHGlobal(8);
            var text = IntPtr.Zero;
            try
            {
                Marshal.WriteInt64(size, 0);
                if (message(id, DRV_QUERYFUNCTIONINSTANCEIDSIZE, size, IntPtr.Zero) != 0)
                    return null;
                int bytes = Marshal.ReadInt32(size);
                if (bytes <= 2 || bytes > 4096)
                    return null;
                text = Marshal.AllocHGlobal(bytes);
                return message(id, DRV_QUERYFUNCTIONINSTANCEID, text, new IntPtr(bytes)) == 0 ? Marshal.PtrToStringUni(text) : null;
            }
            finally
            {
                Marshal.FreeHGlobal(size);
                Marshal.FreeHGlobal(text);
            }
        }

        /// <summary>
        /// The wave functions cut names off after 31 characters, which often makes them the same.
        /// </summary>
        private static string GetFullName(string endpoint, string kind)
        {
            try
            {
                string guid = endpoint.Substring(endpoint.LastIndexOf('{'));
                using var key = Registry.LocalMachine.OpenSubKey($@"SOFTWARE\Microsoft\Windows\CurrentVersion\MMDevices\Audio\{kind}\{guid}\Properties");
                string name = key?.GetValue("{a45c254e-df1c-4efd-8020-67d146a850e0},2") as string;
                string adapter = key?.GetValue("{b3f8fa53-0004-438e-9003-51a46e139bfc},6") as string;
                return string.IsNullOrEmpty(name) ? null : string.IsNullOrEmpty(adapter) ? name : $"{name} ({adapter})";
            }
            catch (Exception)
            {
                return null;
            }
        }

        private static IntPtr Open(OpenFunction open, uint id, int channels)
        {
            var format = new WaveFormat
            {
                FormatTag = 1,
                Channels = (ushort)channels,
                SamplesPerSec = VoiceEngine.RATE,
                AvgBytesPerSec = (uint)(VoiceEngine.RATE * channels * 2),
                BlockAlign = (ushort)(channels * 2),
                BitsPerSample = 16,
            };

            int result = open(out var handle, id, ref format, IntPtr.Zero, IntPtr.Zero, 0);
            // Let Windows convert it if the device can't do this by itself.
            if (result == WAVERR_BADFORMAT && id != WAVE_MAPPER)
                result = open(out handle, id, ref format, IntPtr.Zero, IntPtr.Zero, WAVE_MAPPED);
            Check(result, "open");
            return handle;
        }

        private static void Check(int result, string action)
        {
            if (result != 0)
                throw new IOException($"Could not {action} the audio device (code {result}).");
        }

        private static IntPtr CreateBuffer(int bytes)
        {
            var pointer = Marshal.AllocHGlobal(HEADER_SIZE + bytes);
            Marshal.StructureToPtr(new WaveHeader { Data = pointer + HEADER_SIZE, BufferLength = (uint)bytes }, pointer, false);
            return pointer;
        }

        private static bool HasFlag(IntPtr buffer, uint flag) => ((uint)Marshal.ReadInt32(buffer, FLAGS_OFFSET) & flag) != 0;

        private class Input : IVoiceInput
        {
            private const int BUFFERS = 8;

            private readonly IntPtr handle;
            private readonly List<IntPtr> buffers = new List<IntPtr>();
            private int next;

            public Input(uint id)
            {
                handle = Open(waveInOpen, id, 1);
                try
                {
                    for (int i = 0; i < BUFFERS; i++)
                    {
                        var buffer = CreateBuffer(VoiceEngine.FRAME * 2);
                        buffers.Add(buffer);
                        Check(waveInPrepareHeader(handle, buffer, HEADER_SIZE), "prepare");
                        Check(waveInAddBuffer(handle, buffer, HEADER_SIZE), "record from");
                    }
                    Check(waveInStart(handle), "record from");
                }
                catch
                {
                    Close();
                    throw;
                }
            }

            public bool Read(short[] frame)
            {
                var buffer = buffers[next];
                if (!HasFlag(buffer, WHDR_DONE))
                    return false;

                Marshal.Copy(buffer + HEADER_SIZE, frame, 0, frame.Length);
                Check(waveInAddBuffer(handle, buffer, HEADER_SIZE), "record from");
                next = (next + 1) % buffers.Count;
                return true;
            }

            public void Close()
            {
                waveInReset(handle);
                bool isFree = buffers.All(buffer => waveInUnprepareHeader(handle, buffer, HEADER_SIZE) == 0);
                waveInClose(handle);
                // Windows may still write to them otherwise.
                if (isFree)
                    buffers.ForEach(Marshal.FreeHGlobal);
                buffers.Clear();
            }
        }

        private class Output : IVoiceOutput
        {
            private const int BUFFERS = 10;
            private const int START_QUEUE = 4;

            private readonly IntPtr handle;
            private readonly List<IntPtr> buffers = new List<IntPtr>();
            private int next;
            private int queued;
            /// How many buffers to fill in advance. More if the game stops us for longer than they last.
            private int target = START_QUEUE;

            public int Underruns { get; private set; }

            public Output(uint id)
            {
                handle = Open(waveOutOpen, id, 2);
                try
                {
                    for (int i = 0; i < BUFFERS; i++)
                    {
                        var buffer = CreateBuffer(VoiceEngine.FRAME * 4);
                        buffers.Add(buffer);
                        Check(waveOutPrepareHeader(handle, buffer, HEADER_SIZE), "prepare");
                    }
                }
                catch
                {
                    Close();
                    throw;
                }
            }

            public bool NeedsFrame
            {
                get
                {
                    bool wasPlaying = queued > 0;
                    while (queued > 0 && !HasFlag(buffers[(next - queued + BUFFERS) % BUFFERS], WHDR_INQUEUE))
                        queued--;
                    if (wasPlaying && queued == 0)
                    {
                        Underruns++;
                        target = Math.Min(target + 2, BUFFERS);
                    }
                    return queued < target;
                }
            }

            public void Write(short[] frame)
            {
                var buffer = buffers[next];
                Marshal.Copy(frame, 0, buffer + HEADER_SIZE, frame.Length);
                Check(waveOutWrite(handle, buffer, HEADER_SIZE), "play on");
                next = (next + 1) % BUFFERS;
                queued++;
            }

            public void Close()
            {
                waveOutReset(handle);
                bool isFree = buffers.All(buffer => waveOutUnprepareHeader(handle, buffer, HEADER_SIZE) == 0);
                waveOutClose(handle);
                if (isFree)
                    buffers.ForEach(Marshal.FreeHGlobal);
                buffers.Clear();
            }
        }
    }
}
