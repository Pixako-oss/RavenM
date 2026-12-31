using System.Collections.Generic;

namespace RavenM.Voice
{
    public class VoiceDevice
    {
        /// <summary>
        /// Stays the same after a restart. Empty for the system's default.
        /// </summary>
        public string Id = string.Empty;
        public string Name = string.Empty;
    }

    /// <summary>
    /// All audio is 16 bit with `VoiceEngine.RATE`, in frames of `VoiceEngine.FRAME` samples. Input is mono, and output stereo.
    /// </summary>
    public interface IVoiceInput
    {
        /// <returns>false if there is no full frame yet</returns>
        bool Read(short[] frame);
        void Close();
    }

    public interface IVoiceOutput
    {
        bool NeedsFrame { get; }
        /// <summary>
        /// How often there was nothing left to play.
        /// </summary>
        int Underruns { get; }
        void Write(short[] frame);
        void Close();
    }

    /// <summary>
    /// Opening throws an exception if the device can't be used. Only called by the thread of the engine.
    /// </summary>
    public interface IVoiceDevices
    {
        List<VoiceDevice> GetInputs();
        List<VoiceDevice> GetOutputs();
        IVoiceInput OpenInput(string id);
        IVoiceOutput OpenOutput(string id);
    }
}
