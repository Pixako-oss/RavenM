using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

namespace RavenM.Voice
{
    /// <summary>
    /// For Linux. Works with PulseAudio and PipeWire, which both convert the sample rate and let us choose the devices.
    /// </summary>
    public class PulseVoiceDevices : IVoiceDevices
    {
        private const string LIBRARY = "libpulse.so.0";
        private const int TIMEOUT = 2000;

        private const int CONTEXT_NOAUTOSPAWN = 1;
        private const int CONTEXT_READY = 4;
        private const int STREAM_READY = 2;
        private const int OPERATION_RUNNING = 0;
        private const int STREAM_ADJUST_LATENCY = 0x2000;
        private const int SAMPLE_S16LE = 3;
        private const uint DEFAULT = uint.MaxValue;

        [StructLayout(LayoutKind.Sequential)]
        private struct SampleSpec
        {
            public int Format;
            public uint Rate;
            public byte Channels;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct BufferAttributes
        {
            public uint MaxLength;
            public uint TargetLength;
            public uint PreBuffer;
            public uint MinRequest;
            public uint FragmentSize;
        }

        /// The beginning of both pa_sink_info and pa_source_info
        [StructLayout(LayoutKind.Sequential)]
        private struct DeviceInfo
        {
            public IntPtr Name;
            public uint Index;
            public IntPtr Description;
        }

        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate void DeviceCallback(IntPtr context, IntPtr info, int end, IntPtr data);
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)] private delegate void StreamCallback(IntPtr stream, IntPtr data);

        [DllImport(LIBRARY)] private static extern IntPtr pa_mainloop_new();
        [DllImport(LIBRARY)] private static extern void pa_mainloop_free(IntPtr loop);
        [DllImport(LIBRARY)] private static extern IntPtr pa_mainloop_get_api(IntPtr loop);
        [DllImport(LIBRARY)] private static extern int pa_mainloop_iterate(IntPtr loop, int block, IntPtr result);
        [DllImport(LIBRARY)] private static extern IntPtr pa_context_new(IntPtr api, [MarshalAs(UnmanagedType.LPStr)] string name);
        [DllImport(LIBRARY)] private static extern int pa_context_connect(IntPtr context, IntPtr server, int flags, IntPtr api);
        [DllImport(LIBRARY)] private static extern int pa_context_get_state(IntPtr context);
        [DllImport(LIBRARY)] private static extern int pa_context_errno(IntPtr context);
        [DllImport(LIBRARY)] private static extern void pa_context_disconnect(IntPtr context);
        [DllImport(LIBRARY)] private static extern void pa_context_unref(IntPtr context);
        [DllImport(LIBRARY)] private static extern IntPtr pa_context_get_sink_info_list(IntPtr context, DeviceCallback callback, IntPtr data);
        [DllImport(LIBRARY)] private static extern IntPtr pa_context_get_source_info_list(IntPtr context, DeviceCallback callback, IntPtr data);
        [DllImport(LIBRARY)] private static extern int pa_operation_get_state(IntPtr operation);
        [DllImport(LIBRARY)] private static extern void pa_operation_cancel(IntPtr operation);
        [DllImport(LIBRARY)] private static extern void pa_operation_unref(IntPtr operation);
        [DllImport(LIBRARY)] private static extern IntPtr pa_stream_new(IntPtr context, [MarshalAs(UnmanagedType.LPStr)] string name, ref SampleSpec format, IntPtr map);
        [DllImport(LIBRARY)] private static extern int pa_stream_connect_playback(IntPtr stream, IntPtr device, ref BufferAttributes buffer, int flags, IntPtr volume, IntPtr sync);
        [DllImport(LIBRARY)] private static extern int pa_stream_connect_record(IntPtr stream, IntPtr device, ref BufferAttributes buffer, int flags);
        [DllImport(LIBRARY)] private static extern int pa_stream_get_state(IntPtr stream);
        [DllImport(LIBRARY)] private static extern UIntPtr pa_stream_writable_size(IntPtr stream);
        [DllImport(LIBRARY)] private static extern int pa_stream_write(IntPtr stream, short[] data, UIntPtr bytes, IntPtr free, long offset, int seek);
        [DllImport(LIBRARY)] private static extern int pa_stream_peek(IntPtr stream, out IntPtr data, out UIntPtr bytes);
        [DllImport(LIBRARY)] private static extern int pa_stream_drop(IntPtr stream);
        [DllImport(LIBRARY)] private static extern int pa_stream_disconnect(IntPtr stream);
        [DllImport(LIBRARY)] private static extern void pa_stream_unref(IntPtr stream);
        [DllImport(LIBRARY)] private static extern void pa_stream_set_underflow_callback(IntPtr stream, StreamCallback callback, IntPtr data);
        [DllImport(LIBRARY)] private static extern IntPtr pa_stream_set_buffer_attr(IntPtr stream, ref BufferAttributes buffer, IntPtr callback, IntPtr data);

        /// <returns>false if there is no library or no server</returns>
        public static bool IsAvailable(Action<string> log)
        {
            try
            {
                using (new Connection())
                    return true;
            }
            catch (Exception e)
            {
                log($"Can't use PulseAudio or PipeWire for voices: {e.Message}");
                return false;
            }
        }

        public List<VoiceDevice> GetInputs()
        {
            using var connection = new Connection();
            // Those record what is being played.
            return connection.GetDevices(pa_context_get_source_info_list).FindAll(device => !device.Id.EndsWith(".monitor"));
        }

        public List<VoiceDevice> GetOutputs()
        {
            using var connection = new Connection();
            return connection.GetDevices(pa_context_get_sink_info_list);
        }

        public IVoiceInput OpenInput(string id) => new Input(GetInputs().Exists(device => device.Id == id) ? id : null);

        public IVoiceOutput OpenOutput(string id) => new Output(GetOutputs().Exists(device => device.Id == id) ? id : null);

        /// <summary>
        /// Only does something while `Update` is called, so all callbacks are on the thread of the caller.
        /// </summary>
        private class Connection : IDisposable
        {
            public delegate IntPtr ListFunction(IntPtr context, DeviceCallback callback, IntPtr data);

            public IntPtr Context { get; private set; }
            private IntPtr loop;

            public Connection()
            {
                loop = pa_mainloop_new();
                try
                {
                    Context = pa_context_new(pa_mainloop_get_api(loop), "Ravenfield voice chat");
                    Check(pa_context_connect(Context, IntPtr.Zero, CONTEXT_NOAUTOSPAWN, IntPtr.Zero));
                    WaitFor(() => pa_context_get_state(Context) == CONTEXT_READY);
                }
                catch
                {
                    Dispose();
                    throw;
                }
            }

            public void Check(int result)
            {
                if (result < 0)
                    throw new IOException($"The sound server returned error {pa_context_errno(Context)}.");
            }

            public void Update()
            {
                int result;
                do
                    result = pa_mainloop_iterate(loop, 0, IntPtr.Zero);
                while (result > 0);
                if (result < 0 || pa_context_get_state(Context) > CONTEXT_READY)
                    throw new IOException($"Lost the connection to the sound server (error {pa_context_errno(Context)}).");
            }

            public void WaitFor(Func<bool> isDone)
            {
                int start = Environment.TickCount;
                while (true)
                {
                    Update();
                    if (isDone())
                        return;
                    if (Environment.TickCount - start > TIMEOUT)
                        throw new TimeoutException("The sound server does not answer.");
                    Thread.Sleep(1);
                }
            }

            public List<VoiceDevice> GetDevices(ListFunction list)
            {
                var devices = new List<VoiceDevice>();
                DeviceCallback callback = (context, pointer, end, data) =>
                {
                    if (end != 0 || pointer == IntPtr.Zero)
                        return;
                    var info = (DeviceInfo)Marshal.PtrToStructure(pointer, typeof(DeviceInfo));
                    string name = GetText(info.Name);
                    devices.Add(new VoiceDevice { Id = name, Name = info.Description != IntPtr.Zero ? GetText(info.Description) : name });
                };

                var operation = list(Context, callback, IntPtr.Zero);
                if (operation == IntPtr.Zero)
                    Check(-1);
                try
                {
                    WaitFor(() => pa_operation_get_state(operation) != OPERATION_RUNNING);
                }
                finally
                {
                    pa_operation_cancel(operation);
                    pa_operation_unref(operation);
                    GC.KeepAlive(callback);
                }
                return devices;
            }

            public void Dispose()
            {
                if (Context != IntPtr.Zero)
                {
                    pa_context_disconnect(Context);
                    pa_context_unref(Context);
                }
                if (loop != IntPtr.Zero)
                    pa_mainloop_free(loop);
                Context = loop = IntPtr.Zero;
            }
        }

        private static string GetText(IntPtr pointer)
        {
            int length = 0;
            while (Marshal.ReadByte(pointer, length) != 0)
                length++;
            var bytes = new byte[length];
            Marshal.Copy(pointer, bytes, 0, length);
            return System.Text.Encoding.UTF8.GetString(bytes);
        }

        private abstract class Stream
        {
            protected readonly Connection connection = new Connection();
            protected IntPtr stream;

            protected delegate int ConnectFunction(IntPtr device);

            protected void Open(string id, int channels, ConnectFunction connect)
            {
                var device = IntPtr.Zero;
                try
                {
                    var format = new SampleSpec { Format = SAMPLE_S16LE, Rate = VoiceEngine.RATE, Channels = (byte)channels };
                    stream = pa_stream_new(connection.Context, "Voices", ref format, IntPtr.Zero);
                    if (stream == IntPtr.Zero)
                        connection.Check(-1);
                    if (id != null)
                    {
                        var bytes = System.Text.Encoding.UTF8.GetBytes(id + "\0");
                        device = Marshal.AllocHGlobal(bytes.Length);
                        Marshal.Copy(bytes, 0, device, bytes.Length);
                    }
                    connection.Check(connect(device));
                    connection.WaitFor(() => IsReady);
                }
                catch
                {
                    Close();
                    throw;
                }
                finally
                {
                    Marshal.FreeHGlobal(device);
                }
            }

            private bool IsReady
            {
                get
                {
                    int state = pa_stream_get_state(stream);
                    if (state > STREAM_READY)
                        throw new IOException($"The sound server has closed the device (error {pa_context_errno(connection.Context)}).");
                    return state == STREAM_READY;
                }
            }

            protected void Update()
            {
                connection.Update();
                // Throws if the device was unplugged.
                _ = IsReady;
            }

            public void Close()
            {
                if (stream != IntPtr.Zero)
                {
                    pa_stream_disconnect(stream);
                    pa_stream_unref(stream);
                    stream = IntPtr.Zero;
                }
                connection.Dispose();
            }
        }

        private class Input : Stream, IVoiceInput
        {
            private const int FRAME_BYTES = VoiceEngine.FRAME * 2;
            /// How much to keep if nobody reads for a while, 500 ms
            private const int MAX_BYTES = FRAME_BYTES * 25;

            private readonly byte[] buffer = new byte[MAX_BYTES];
            private int length;

            public Input(string id)
            {
                var attributes = new BufferAttributes
                {
                    MaxLength = DEFAULT, TargetLength = DEFAULT, PreBuffer = DEFAULT, MinRequest = DEFAULT,
                    FragmentSize = FRAME_BYTES / 2,
                };
                Open(id, 1, device => pa_stream_connect_record(stream, device, ref attributes, STREAM_ADJUST_LATENCY));
            }

            public bool Read(short[] frame)
            {
                if (length < FRAME_BYTES)
                    Receive();
                if (length < FRAME_BYTES)
                    return false;
                Buffer.BlockCopy(buffer, 0, frame, 0, FRAME_BYTES);
                length -= FRAME_BYTES;
                Buffer.BlockCopy(buffer, FRAME_BYTES, buffer, 0, length);
                return true;
            }

            private void Receive()
            {
                Update();
                while (true)
                {
                    connection.Check(pa_stream_peek(stream, out var data, out var size));
                    int bytes = (int)size;
                    if (bytes == 0)
                        return;
                    // There is no data if the server has skipped something.
                    if (data != IntPtr.Zero)
                    {
                        int count = Math.Min(bytes, MAX_BYTES - length);
                        Marshal.Copy(data, buffer, length, count);
                        length += count;
                    }
                    pa_stream_drop(stream);
                }
            }
        }

        private class Output : Stream, IVoiceOutput
        {
            private const int FRAME_BYTES = VoiceEngine.FRAME * 4;
            private const int START_QUEUE = 4;
            private const int MAX_QUEUE = 10;

            /// Has to exist for as long as the stream
            private readonly StreamCallback underflow;
            /// How many frames to send in advance. More if the game stops us for longer than they last.
            private int target = START_QUEUE;
            private bool hasUnderflow;

            public int Underruns { get; private set; }

            public Output(string id)
            {
                underflow = (stream, data) => hasUnderflow = true;
                var attributes = GetAttributes();
                Open(id, 2, device =>
                {
                    pa_stream_set_underflow_callback(stream, underflow, IntPtr.Zero);
                    return pa_stream_connect_playback(stream, device, ref attributes, STREAM_ADJUST_LATENCY, IntPtr.Zero, IntPtr.Zero);
                });
            }

            private BufferAttributes GetAttributes() => new BufferAttributes
            {
                MaxLength = DEFAULT,
                TargetLength = (uint)(FRAME_BYTES * target),
                PreBuffer = FRAME_BYTES * 2,
                MinRequest = FRAME_BYTES / 2,
                FragmentSize = DEFAULT,
            };

            public bool NeedsFrame
            {
                get
                {
                    Update();
                    if (hasUnderflow)
                    {
                        hasUnderflow = false;
                        Underruns++;
                        if (target < MAX_QUEUE)
                        {
                            target += 2;
                            var attributes = GetAttributes();
                            var operation = pa_stream_set_buffer_attr(stream, ref attributes, IntPtr.Zero, IntPtr.Zero);
                            if (operation != IntPtr.Zero)
                                pa_operation_unref(operation);
                        }
                    }
                    ulong size = pa_stream_writable_size(stream).ToUInt64();
                    if (size == ulong.MaxValue)
                        connection.Check(-1);
                    return size >= FRAME_BYTES;
                }
            }

            public void Write(short[] frame)
            {
                connection.Check(pa_stream_write(stream, frame, new UIntPtr(FRAME_BYTES), IntPtr.Zero, 0, 0));
            }
        }
    }
}
