using System.Collections.Generic;

namespace RavenM.Voice
{
    public enum VoiceMode { PushToTalk, OpenMic, Off }

    /// <summary>
    /// What the player can see and change about voice chat. The multiplayer screen only knows this part.
    /// </summary>
    public interface IVoiceControls
    {
        VoiceMode Mode { get; set; }
        /// <summary>
        /// Empty for the system's default.
        /// </summary>
        string InputDevice { get; set; }
        string OutputDevice { get; set; }
        float InputVolume { get; set; }
        float OutputVolume { get; set; }
        /// <summary>
        /// How loud we at least have to be for the open microphone, on the same scale as `Level`.
        /// </summary>
        float Threshold { get; set; }
        /// <summary>
        /// Lets us hear our own microphone.
        /// </summary>
        bool IsTesting { get; set; }

        List<VoiceDevice> Inputs { get; }
        List<VoiceDevice> Outputs { get; }
        string InputError { get; }
        string OutputError { get; }
        float Level { get; }
        /// <summary>
        /// Is our voice being sent right now, or would it be if somebody was there?
        /// </summary>
        bool IsSending { get; }
        string TalkKeyName { get; }
        /// <summary>
        /// Nobody hears us until we unmute. Not saved.
        /// </summary>
        bool IsMuted { get; set; }
        string MuteKeyName { get; }

        void ListDevices();
        bool HasVoice(ulong member);
        bool IsSpeaking(ulong member);
        float GetVolume(ulong member);
        void SetVolume(ulong member, float volume);
    }
}
