using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using BepInEx.Configuration;
using RavenM.UI;
using Steamworks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RavenM.Voice
{
    /// <summary>
    /// Voice chat with everyone in the lobby, and with the players around us during a match.
    /// Goes directly from player to player, so it does not need a match or a host.
    /// </summary>
    public class VoiceChat : MonoBehaviour, IVoiceControls
    {
        public static VoiceChat instance;

        /// <summary>
        /// Set by each member who has voice chat: either `IN_LOBBY`, or the ID of their actor during a match.
        /// </summary>
        private const string MEMBERDATA_VOICE = "voice";
        private const string IN_LOBBY = "lobby";

        private const int CHANNEL = 7;
        private const int MAX_MESSAGES = 64;
        private const float UPDATE_INTERVAL = 0.25f;
        private const float SAVE_DELAY = 0.5f;
        /// Meters. Everyone sees the others at a slightly different position.
        private const float SEND_MARGIN = 10f;

        private class Member
        {
            public CSteamID Id;
            public string Name;
            public bool IsInMatch;
            public int ActorId;
            public bool ShouldSend;
        }

        private VoiceEngine engine;
        private VoiceVolumes volumes;
        private readonly Dictionary<ulong, Member> members = new Dictionary<ulong, Member>();
        private readonly HashSet<Actor> speakingActors = new HashSet<Actor>();
        /// Read by the thread of the engine, so they are replaced instead of changed.
        private volatile HashSet<ulong> senders = new HashSet<ulong>();
        private volatile CSteamID[] targets = new CSteamID[0];
        private int nextRelease;

        private readonly IntPtr[] messages = new IntPtr[MAX_MESSAGES];
        private Callback<SteamNetworkingMessagesSessionRequest_t> sessionRequest;

        /// Tried in this order if the player has bound something else to the default key
        private static readonly KeyCode[] MUTE_KEYS = { KeyCode.J, KeyCode.K, KeyCode.O, KeyCode.P, KeyCode.N, KeyCode.Insert, KeyCode.Home, KeyCode.End };
        private static readonly SteelInput.KeyBinds[] GAME_KEYS = (SteelInput.KeyBinds[])Enum.GetValues(typeof(SteelInput.KeyBinds));
        private KeyCode muteKey = KeyCode.J;

        private Texture2D micTexture;
        private int ownActorId = -1;
        private string publishedState;
        private float nextUpdate;
        private float saveTime;
        private float testUntil;

        /// The config file is not up to date
        private bool shouldSave;

        public VoiceMode Mode { get => Settings.voiceMode.Value; set => Change(Settings.voiceMode, value); }
        public string InputDevice { get => Settings.voiceInputDevice.Value; set => Change(Settings.voiceInputDevice, value); }
        public string OutputDevice { get => Settings.voiceOutputDevice.Value; set => Change(Settings.voiceOutputDevice, value); }
        public float InputVolume { get => Settings.voiceInputVolume.Value; set => Change(Settings.voiceInputVolume, value); }
        public float OutputVolume { get => Settings.voiceChatVolume.Value; set => Change(Settings.voiceChatVolume, value); }
        public float Threshold { get => Settings.voiceThreshold.Value; set => Change(Settings.voiceThreshold, value); }

        public bool IsTransmitting => engine.IsTransmitting && Mode != VoiceMode.Off && !IsTesting && IsInLobby;
        public float Level => engine.Level;
        public bool IsSending => engine.IsTransmitting;
        public List<VoiceDevice> Inputs => engine.Inputs;
        public List<VoiceDevice> Outputs => engine.Outputs;
        public string InputError => engine.InputError;
        public string OutputError => engine.OutputError;

        private static KeyCode TalkKey => Settings.voiceChatKeybind.Value.MainKey;
        public string TalkKeyName => TalkKey == KeyCode.CapsLock ? "CAPS LOCK" : TalkKey.ToString().ToUpperInvariant();

        public bool IsMuted { get; set; }
        public string MuteKeyName => muteKey.ToString().ToUpperInvariant();

        private static bool IsInLobby => LobbySystem.instance.InLobby && LobbySystem.instance.LobbyDataReady;

        /// <summary>
        /// Lets us hear our own microphone. Stops by itself, so that it can't be forgotten.
        /// </summary>
        public bool IsTesting
        {
            get => Time.unscaledTime < testUntil;
            set => testUntil = value ? Time.unscaledTime + 15f : 0f;
        }

        private void Awake()
        {
            instance = this;

            volumes = VoiceVolumes.Parse(Settings.voicePlayerVolumes.Value);

            bool isWindows = Application.platform == RuntimePlatform.WindowsPlayer || Application.platform == RuntimePlatform.WindowsEditor;
            bool isLinux = Application.platform == RuntimePlatform.LinuxPlayer || Application.platform == RuntimePlatform.LinuxEditor;
            IVoiceDevices devices = isWindows ? new WindowsVoiceDevices()
                : isLinux && PulseVoiceDevices.IsAvailable(text => Plugin.logger.LogWarning(text)) ? new PulseVoiceDevices()
                : gameObject.AddComponent<UnityVoiceDevices>();
            Plugin.logger.LogInfo($"Voice chat uses {devices.GetType().Name}.");
            engine = new VoiceEngine(devices, text => Plugin.logger.LogWarning(text), ExchangePackets);

            using var resource = Assembly.GetExecutingAssembly().GetManifestResourceStream("RavenM.assets.mic.png");
            using var memory = new MemoryStream();
            resource.CopyTo(memory);
            micTexture = new Texture2D(2, 2);
            micTexture.LoadImage(memory.ToArray());

            sessionRequest = Callback<SteamNetworkingMessagesSessionRequest_t>.Create(OnSessionRequest);
        }

        private void OnApplicationQuit()
        {
            Save();
            engine.Stop();
        }

        private void OnDestroy()
        {
            Save();
            engine.Stop();
            sessionRequest.Dispose();
            Destroy(micTexture);
        }

        #region Settings

        /// <summary>
        /// Writes the config file a moment later, as sliders change something in every frame.
        /// </summary>
        private void Change<T>(ConfigEntry<T> entry, T value)
        {
            if (EqualityComparer<T>.Default.Equals(entry.Value, value))
                return;

            bool previous = Plugin.config.SaveOnConfigSet;
            Plugin.config.SaveOnConfigSet = false;
            entry.Value = value;
            Plugin.config.SaveOnConfigSet = previous;

            shouldSave = true;
            saveTime = Time.unscaledTime + SAVE_DELAY;
        }

        private void Save()
        {
            if (shouldSave)
                Plugin.config.Save();
            shouldSave = false;
        }

        public void ListDevices() => engine.ListDevices();

        public float GetVolume(ulong id) => volumes[id];

        public void SetVolume(ulong id, float volume)
        {
            volumes[id] = volume;
            Change(Settings.voicePlayerVolumes, volumes.ToString());
        }

        #endregion

        public bool HasVoice(ulong id) => members.ContainsKey(id);

        public bool IsSpeaking(ulong id)
        {
            return id == ChatManager.instance.SteamId.m_SteamID ? IsTransmitting : members.ContainsKey(id) && engine.IsSpeaking(id);
        }

        /// <summary>
        /// Is this another player whom we can hear in the match right now?
        /// </summary>
        public bool IsSpeaking(Actor actor) => speakingActors.Contains(actor);

        private void Update()
        {
            if (shouldSave && Time.unscaledTime >= saveTime)
                Save();

            if (Time.unscaledTime >= nextUpdate)
            {
                nextUpdate = Time.unscaledTime + UPDATE_INTERVAL;
                UpdateMembers();
                if (GameManager.instance != null)
                    muteKey = FindMuteKey();
            }

            bool isInLobby = IsInLobby;
            if (isInLobby && Mode != VoiceMode.Off && Input.GetKeyDown(muteKey) && !IsTyping)
                IsMuted = !IsMuted;
            engine.IsMuted = IsMuted && !IsTesting;
            engine.InputDevice = InputDevice;
            engine.OutputDevice = OutputDevice;
            engine.InputGain = InputVolume;
            engine.OutputGain = OutputVolume;
            engine.Threshold = Threshold;
            engine.IsRecording = IsTesting || isInLobby && Mode != VoiceMode.Off;
            engine.IsPlaying = IsTesting || isInLobby;
            engine.IsTestingSelf = IsTesting;
            engine.Transmit = IsTesting && Mode != VoiceMode.OpenMic ? VoiceTransmit.Always
                : Mode == VoiceMode.OpenMic ? VoiceTransmit.WhenLoud
                : Mode == VoiceMode.PushToTalk && Input.GetKey(TalkKey) && !IsTyping ? VoiceTransmit.Always
                : VoiceTransmit.Never;

            UpdateProximity();
            UpdateTargets();
        }

        private static bool IsTyping => ChatManager.instance.TypeIntention
            || MultiplayerScreen.instance != null && MultiplayerScreen.instance.IsTyping
            || IsTypingInGame;

        private static bool IsTypingInGame
        {
            get
            {
                var selected = EventSystem.current != null ? EventSystem.current.currentSelectedGameObject : null;
                return selected != null && (selected.TryGetComponent(out InputField field) && field.isFocused
                    || selected.TryGetComponent(out TMPro.TMP_InputField textField) && textField.isFocused);
            }
        }

        private static KeyCode FindMuteKey()
        {
            var entry = Settings.voiceMuteKeybind;
            var key = entry.Value.MainKey;
            // Whoever has chosen a key wants to have that one.
            if (!entry.Value.Equals(entry.DefaultValue) || !IsUsed(key))
                return key;
            foreach (var other in MUTE_KEYS)
                if (!IsUsed(other))
                    return other;
            return key;
        }

        private static bool IsUsed(KeyCode key)
        {
            if (key == TalkKey || key == Settings.globalChatKeybind.Value.MainKey || key == Settings.teamChatKeybind.Value.MainKey
                || key == Settings.placeMarkerKeybind.Value.MainKey || key == Settings.profilerKeybind.Value.MainKey)
                return true;
            foreach (var bind in GAME_KEYS)
            {
                if (!SteelInput.HasInputBound(bind))
                    continue;
                var input = SteelInput.GetInput(bind);
                if (input.posKeyCode == key || input.negKeyCode == key)
                    return true;
            }
            return false;
        }

        #region Members

        private void UpdateMembers()
        {
            if (!IsInLobby)
            {
                publishedState = null;
                ownActorId = -1;
                foreach (ulong id in members.Keys.ToList())
                    RemoveMember(id);
                return;
            }

            var lobby = LobbySystem.instance;
            ownActorId = GetOwnActorId();
            string state = ownActorId == -1 ? IN_LOBBY : ownActorId.ToString(CultureInfo.InvariantCulture);
            // A different lobby has to be told again.
            string publish = $"{lobby.ActualLobbyID}/{state}";
            if (publishedState != publish)
            {
                publishedState = publish;
                SteamMatchmaking.SetLobbyMemberData(lobby.ActualLobbyID, MEMBERDATA_VOICE, state);
            }

            var current = new HashSet<ulong>();
            foreach (var id in lobby.GetLobbyMembers())
            {
                string data = lobby.GetLobbyMemberData(id, MEMBERDATA_VOICE);
                if (string.IsNullOrEmpty(data) || id == ChatManager.instance.SteamId || lobby.CurrentBannedMembers.Contains(id))
                    continue;

                current.Add(id.m_SteamID);
                if (!members.TryGetValue(id.m_SteamID, out var member))
                {
                    members[id.m_SteamID] = member = new Member { Id = id };
                    // Connecting takes a while, so do it before anybody speaks.
                    Send(id, new byte[] { 0 }, Constants.k_nSteamNetworkingSend_Reliable);
                }
                member.Name = SteamFriends.GetFriendPersonaName(id);
                member.IsInMatch = int.TryParse(data, NumberStyles.Integer, CultureInfo.InvariantCulture, out member.ActorId);
            }

            foreach (ulong id in members.Keys.Where(x => !current.Contains(x)).ToList())
                RemoveMember(id);
        }

        private void RemoveMember(ulong id)
        {
            var identity = GetIdentity(members[id].Id);
            SteamNetworkingMessages.CloseSessionWithUser(ref identity);
            engine.RemoveSpeaker(id);
            members.Remove(id);
        }

        /// <returns>-1 if we are not in a match</returns>
        private static int GetOwnActorId()
        {
            if (!IngameNetManager.instance.IsClient || ActorManager.instance == null || ActorManager.instance.player == null)
                return -1;
            return ActorManager.instance.player.TryGetComponent(out GuidComponent guid) ? guid.guid : -1;
        }

        #endregion

        #region Proximity

        /// <summary>
        /// In the lobby, everyone hears everyone. In a match, players hear those around them. While they are dead, they hear
        /// the others who are waiting to spawn, but not the ones who are still fighting.
        /// </summary>
        private void UpdateProximity()
        {
            var player = ownActorId != -1 && ActorManager.instance != null ? ActorManager.instance.player : null;
            var camera = player != null && !player.dead && FpsActorController.instance != null ? FpsActorController.instance.GetActiveCamera() : null;

            speakingActors.Clear();
            foreach (var member in members.Values)
            {
                var gains = Vector2.zero;
                member.ShouldSend = false;

                if (ownActorId == -1)
                {
                    member.ShouldSend = !member.IsInMatch;
                    gains = member.IsInMatch ? Vector2.zero : Vector2.one;
                }
                else if (player != null && member.IsInMatch
                    && IngameNetManager.instance.ClientActors.TryGetValue(member.ActorId, out var actor) && actor != null
                    && actor.dead == player.dead)
                {
                    if (player.dead)
                    {
                        member.ShouldSend = true;
                        gains = Vector2.one;
                    }
                    else
                    {
                        var offset = actor.Position() - player.Position();
                        member.ShouldSend = offset.magnitude < VoiceProximity.MAX_DISTANCE + SEND_MARGIN;
                        gains = VoiceProximity.GetGains(offset, camera != null ? camera.transform.right : player.transform.right);
                    }
                }

                gains *= volumes[member.Id.m_SteamID];
                engine.SetGain(member.Id.m_SteamID, gains.x, gains.y);
                if (member.IsInMatch && engine.IsSpeaking(member.Id.m_SteamID)
                    && IngameNetManager.instance.ClientActors.TryGetValue(member.ActorId, out var speaker) && speaker != null)
                    speakingActors.Add(speaker);
            }
        }

        #endregion

        #region Steam

        private static SteamNetworkingIdentity GetIdentity(CSteamID id)
        {
            var identity = new SteamNetworkingIdentity();
            identity.SetSteamID(id);
            return identity;
        }

        private void OnSessionRequest(SteamNetworkingMessagesSessionRequest_t request)
        {
            var id = request.m_identityRemote.GetSteamID();
            var lobby = LobbySystem.instance;
            if (IsInLobby && lobby.GetLobbyMembers().Contains(id) && !lobby.CurrentBannedMembers.Contains(id))
                SteamNetworkingMessages.AcceptSessionWithUser(ref request.m_identityRemote);
        }

        private static unsafe void Send(CSteamID id, byte[] data, int flags)
        {
            var identity = GetIdentity(id);
            fixed (byte* pointer = data)
            {
                SteamNetworkingMessages.SendMessageToUser(ref identity, (IntPtr)pointer, (uint)data.Length,
                    flags | Constants.k_nSteamNetworkingSend_AutoRestartBrokenSession, CHANNEL);
            }
        }

        private void UpdateTargets()
        {
            if (!senders.SetEquals(members.Keys))
                senders = new HashSet<ulong>(members.Keys);
            targets = !IsInLobby || Mode == VoiceMode.Off || IsTesting ? new CSteamID[0]
                : members.Values.Where(x => x.ShouldSend).Select(x => x.Id).ToArray();
        }

        /// <summary>
        /// Called by the thread of the engine, as every hitch of the game could be heard otherwise.
        /// </summary>
        private void ExchangePackets()
        {
            // It starts before its constructor returns.
            if (engine == null)
                return;

            byte[] packet;
            while ((packet = engine.GetPacket()) != null)
                foreach (var id in targets)
                    Send(id, packet, Constants.k_nSteamNetworkingSend_UnreliableNoNagle);

            ReceivePackets();

            // Steam only does this by itself for the main thread.
            if (Environment.TickCount - nextRelease >= 0)
            {
                nextRelease = Environment.TickCount + 1000;
                SteamAPI.ReleaseCurrentThreadMemory();
            }
        }

        private void ReceivePackets()
        {
            int count;
            do
            {
                count = SteamNetworkingMessages.ReceiveMessagesOnChannel(CHANNEL, messages, MAX_MESSAGES);
                for (int i = 0; i < count; i++)
                {
                    try
                    {
                        var message = Marshal.PtrToStructure<SteamNetworkingMessage_t>(messages[i]);
                        ulong id = message.m_identityPeer.GetSteamID64();
                        if (!senders.Contains(id) || message.m_cbSize <= 0)
                            continue;
                        var data = new byte[message.m_cbSize];
                        Marshal.Copy(message.m_pData, data, 0, data.Length);
                        engine.AddPacket(id, data);
                    }
                    finally
                    {
                        SteamNetworkingMessage_t.Release(messages[i]);
                    }
                }
            }
            while (count == MAX_MESSAGES);
        }

        #endregion

        private void OnGUI()
        {
            if (Event.current.type != EventType.Repaint || !IsInLobby || GameManager.instance == null || GameManager.IsInLoadingScreen()
                || MultiplayerScreen.instance != null && MultiplayerScreen.instance.IsShown
                || IngameNetManager.instance.IsClient && !Settings.showIngameUI.Value)
                return;

            // Always there while the microphone is open, so that nobody forgets about it.
            if (IsMuted && Mode != VoiceMode.Off)
            {
                var badge = new Rect(315f / MenuGui.Scale, (Screen.height - 60f) / MenuGui.Scale, 220f, 50f);
                MenuGui.Fill(badge, new Color(0f, 0f, 0f, 0.6f));
                MenuGui.Texture(new Rect(badge.x + 5f, badge.y + 5f, 40f, 40f), micTexture, MenuGui.RED);
                MenuGui.Label(new Rect(badge.x + 54f, badge.y, 160f, 50f), $"MUTED ({MuteKeyName})", 20, MenuGui.RED);
            }
            else if (IsTransmitting || Mode == VoiceMode.OpenMic && engine.InputError == string.Empty)
            {
                GUI.color = IsTransmitting ? MenuGui.GREEN : new Color(1f, 1f, 1f, 0.35f);
                GUI.DrawTexture(new Rect(315f, Screen.height - 60f, 50f, 50f), micTexture);
                GUI.color = Color.white;
            }

            // From the chat upwards.
            float y = (Screen.height - ChatManager.instance.chatYOffset) / MenuGui.Scale - 16f;
            if (IsTransmitting)
                DrawSpeaker(ref y, ChatManager.instance.SteamUsername + " (you)");
            foreach (var member in members.Values)
                if (engine.IsSpeaking(member.Id.m_SteamID))
                    DrawSpeaker(ref y, member.Name);
        }

        private void DrawSpeaker(ref float y, string text)
        {
            y -= 44f;
            var rect = new Rect(16f, y, 320f, 40f);
            MenuGui.Fill(rect, new Color(0f, 0f, 0f, 0.6f));
            MenuGui.Fill(new Rect(rect.x, rect.y, 5f, rect.height), MenuGui.GREEN);
            MenuGui.Texture(new Rect(rect.x + 13f, rect.y + 6f, 28f, 28f), micTexture, MenuGui.GREEN);
            MenuGui.Label(new Rect(rect.x + 50f, rect.y, rect.width - 58f, rect.height), text, 20, MenuGui.TEXT);
        }
    }
}
