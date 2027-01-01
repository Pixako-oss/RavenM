using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RavenM.Voice;
using Steamworks;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace RavenM.UI
{
    /// <summary>
    /// Escape and the game's own back button should first close our screens.
    /// </summary>
    [HarmonyPatch(typeof(MainMenu), nameof(MainMenu.GoBack))]
    public class MultiplayerScreenBackPatch
    {
        static bool Prefix()
        {
            return MultiplayerScreen.instance == null || !MultiplayerScreen.instance.GoBack();
        }
    }

    /// <summary>
    /// The multiplayer page of the main menu. Connects `MultiplayerView` with the lobby.
    /// </summary>
    public class MultiplayerScreen : MonoBehaviour
    {
        public static MultiplayerScreen instance;

        private const float UPDATE_INTERVAL = 0.25f;
        private const float SEARCH_TIMEOUT = 8f;
        private const float LOADING_TIMEOUT = 10f;
        private const float MOVE_TIMEOUT = 5f;

        private readonly MultiplayerModel model = new MultiplayerModel();
        private readonly MultiplayerView view = new MultiplayerView();
        private readonly Dictionary<ulong, Texture2D> avatars = new Dictionary<ulong, Texture2D>();

        private bool isOpen;
        private bool hasJustOpened;
        private bool isTyping;
        private bool wasInMenu;
        private bool wasInLobby;
        private float nextUpdate;
        private GameObject clickBlocker;

        private static LobbySystem Lobby => LobbySystem.instance;

        /// <summary>
        /// Is the screen shown right now? The campaign board is shown in front of it.
        /// </summary>
        public bool IsShown => isOpen && IsMenuReady && !IsBoardShown;

        private static bool IsBoardShown => CampaignBoardUI.IsShown || ConquestScreen.IsShown || StrategyScreen.IsShown;

        /// <summary>
        /// The game opens its first page only once all mods are loaded. Lobbies need them too.
        /// </summary>
        private static bool IsMenuReady => GameManager.instance != null && GameManager.IsInMainMenu() && !GameManager.IsInLoadingScreen()
            && MainMenu.instance != null && LobbySystem.MenuPage > MainMenu.PAGE_SPLASH;

        public bool IsTyping => isTyping;

        private void Awake()
        {
            instance = this;

            model.Voice = VoiceChat.instance;
            model.Close = Close;
            model.Refresh = () => Lobby.RefreshLobbies();
            model.CreateLobby = CreateLobby;
            model.LeaveLobby = () => Lobby.LeaveLobby();
            model.InviteFriends = InviteFriends;
            model.SwitchSide = SwitchSide;
            model.ShowBoard = () => CampaignBoardUI.isVisible = ConquestScreen.isVisible = StrategyScreen.isVisible = true;
            model.OpenConquest = () => ConquestScreen.instance.OpenSetup();
            model.OpenStrategy = () => StrategyScreen.instance.OpenSetup();
            model.StartMatch = () => InstantActionConfigMenu.instance.StartGame();
            model.OpenInstantAction = () => OpenGamePage(MainMenu.PAGE_INSTANT_ACTION);
            model.OpenCampaigns = () => OpenGamePage(MainMenu.PAGE_CAMPAIGN);
            model.CopyCode = () => GUIUtility.systemCopyBuffer = model.LobbyCode;
            model.OpenWebpage = () => Application.OpenURL("https://ravenfieldcommunity.github.io/docs/en/Projects/ravenm.html");
            model.OpenDataFolder = () => Lobby.OpenStorageDirectory();
            model.SaveErrorLog = () => Lobby.SaveAndOpenErrorLogFile();
            model.SaveLobbyInfo = () => Lobby.SaveLobbyInfo();
            model.ResetConnection = () => IngameNetManager.instance.StartCoroutine(IngameNetManager.instance.RepeatTryConnect());
            model.JoinLobby = id => Lobby.JoinLobby(new CSteamID(id));
            model.SelectLobby = id => SteamMatchmaking.RequestLobbyData(new CSteamID(id));
            model.KickMember = id => Lobby.KickMember(new CSteamID(id));
            model.MoveMember = MoveMember;
            model.FindLobby = FindLobby;
            model.SendChat = text => ChatManager.instance.SubmitChat(text, true);
        }

        private void OnDestroy()
        {
            Destroy(clickBlocker);
            foreach (var avatar in avatars.Values)
                Destroy(avatar);
        }

        public void Open()
        {
            isOpen = true;
            hasJustOpened = true;
            ChatManager.instance.TypeIntention = false;
            nextUpdate = 0f;
            view.Reset();
            // The game's menu would still react to the space and enter keys.
            EventSystem.current?.SetSelectedGameObject(null);

            var lobby = Lobby;
            if (!lobby.InLobby && !lobby.hasRequestLobbyListBefore)
                lobby.RefreshLobbies();
            model.Settings = new HostSettings
            {
                Name = lobby.LobbyName,
                Note = lobby.LobbyNote ?? string.Empty,
                MemberLimit = lobby.LobbyMemberCap,
                FriendsOnly = lobby.PrivateLobby,
                ShowInBrowser = lobby.ShowOnList,
                JoinMidgame = lobby.MidgameJoin,
                NameTags = lobby.nameTagsEnabled,
                NameTagsTeamOnly = lobby.nameTagsForTeamOnly,
                GodInspect = lobby.EnableGodInspect,
                Wallhack = lobby.EnableWallhack,
            };
        }

        public void Close()
        {
            isOpen = false;
            isTyping = false;
        }

        /// <returns>false if there was nothing of ours to close</returns>
        public bool GoBack()
        {
            if (!IsMenuReady)
                return false;

            if (ConquestScreen.IsShown)
                ConquestScreen.instance.GoBack();
            else if (StrategyScreen.IsShown)
                StrategyScreen.instance.GoBack();
            else if (CampaignBoardUI.IsShown)
                CampaignBoardUI.isVisible = false;
            else if (isOpen)
                Close();
            else
                return false;
            return true;
        }

        private void OpenGamePage(int page)
        {
            Close();
            MainMenu.instance.OpenPageIndex(page);
        }

        private void CreateLobby()
        {
            var settings = model.Settings;
            var lobby = Lobby;
            lobby.LobbyName = settings.Name.Trim();
            lobby.LobbyNote = settings.Note;
            // Steam allows up to 250.
            lobby.LobbyMemberCap = Mathf.Clamp(int.TryParse(settings.MemberLimit, out int limit) ? limit : 2, 2, 250).ToString();
            lobby.PrivateLobby = settings.FriendsOnly;
            lobby.ShowOnList = settings.ShowInBrowser;
            lobby.MidgameJoin = settings.JoinMidgame;
            lobby.nameTagsEnabled = settings.NameTags;
            lobby.nameTagsForTeamOnly = settings.NameTags && settings.NameTagsTeamOnly;
            lobby.EnableGodInspect = settings.GodInspect;
            lobby.EnableWallhack = settings.Wallhack;
            lobby.HostLobby();
        }

        private void InviteFriends()
        {
            if (SteamUtils.IsOverlayEnabled())
                SteamFriends.ActivateGameOverlayInviteDialog(Lobby.ActualLobbyID);
            else
                Lobby.NotificationText = $"The Steam overlay is turned off for Ravenfield, so invites can't be sent from here. Send your friends this lobby code instead: {model.LobbyCode}";
        }

        private void FindLobby(string code)
        {
            if (!LobbySystem.TryParseLobbyId(code, out var id))
            {
                Lobby.NotificationText = "This is not a lobby code. It is the number that the host sees in the lobby.";
                return;
            }
            Lobby.FindLobby(id);
            view.Selected = id.m_SteamID;
        }

        private void SwitchSide()
        {
            bool isRaven = Lobby.GetLobbyMemberData(SteamUser.GetSteamID(), "team") == LobbySystem.HASH_LOBBYDATAM_TEAM_R;
            Lobby.SetSide(isRaven ? 0 : 1);
            nextUpdate = Time.unscaledTime + 0.1f;
        }

        /// <summary>
        /// The side that the host has just given to a player, who still has to confirm it.
        /// </summary>
        private class PendingMove
        {
            public string Team;
            public float Until;
        }

        private readonly Dictionary<ulong, PendingMove> pendingMoves = new Dictionary<ulong, PendingMove>();

        private void MoveMember(ulong id, int team)
        {
            pendingMoves[id] = new PendingMove
            {
                Team = team == 0 ? LobbySystem.HASH_LOBBYDATAM_TEAM_E : LobbySystem.HASH_LOBBYDATAM_TEAM_R,
                Until = Time.unscaledTime + MOVE_TIMEOUT,
            };
            Lobby.MoveMember(new CSteamID(id), team);
            nextUpdate = 0f;
        }

        private void Update()
        {
            bool isInMenu = GameManager.instance != null && GameManager.IsInMainMenu() && !GameManager.IsInLoadingScreen();
            bool isInLobby = Lobby.InLobby;
            // Back from a match, or invited by a friend.
            if (isInMenu && isInLobby && (!wasInMenu || !wasInLobby))
                Open();
            else if (!isInMenu && wasInMenu)
                Close();
            wasInMenu = isInMenu;
            wasInLobby = isInLobby;

            bool isBoardShown = IsBoardShown;
            BlockClicks(IsShown || isBoardShown || isInMenu && Lobby.HasDialog);

            if (!IsMenuReady || isBoardShown)
                return;

            if (Input.GetKeyDown(KeyCode.M) && !isTyping && !ChatManager.instance.TypeIntention
                && (isOpen || HasOpenButton()))
            {
                if (isOpen)
                    Close();
                else
                    Open();
            }

            if (isOpen && Time.unscaledTime >= nextUpdate)
            {
                nextUpdate = Time.unscaledTime + UPDATE_INTERVAL;
                UpdateModel();
            }
        }

        private static bool HasOpenButton()
        {
            return LobbySystem.MenuPage == MainMenu.PAGE_PLAY || LobbySystem.MenuPage == MainMenu.PAGE_INSTANT_ACTION;
        }

        private void OnGUI()
        {
            if (!IsMenuReady || IsBoardShown)
                return;

            // Behind the lobby's messages.
            GUI.depth = 20;

            if (isOpen)
            {
                // Text fields only take the focus, but never give it back.
                if (hasJustOpened || Event.current.type == EventType.MouseDown)
                    GUIUtility.keyboardControl = 0;
                hasJustOpened = false;

                view.Draw(model);
                isTyping = isOpen && GUIUtility.keyboardControl != 0;
            }
            else if (HasOpenButton())
            {
                DrawOpenButton();
            }
        }

        private void DrawOpenButton()
        {
            // Below the choice between Instant Action and Campaigns, or between the back and the play button.
            var rect = LobbySystem.MenuPage == MainMenu.PAGE_PLAY
                ? new Rect((MenuGui.Width - 768f) / 2f, MenuGui.Height - 122f, 768f, 90f)
                : new Rect((MenuGui.Width - 480f) / 2f, MenuGui.Height - 84f, 480f, 68f);

            string text = !Lobby.InLobby ? "MULTIPLAYER"
                : !Lobby.LobbyDataReady ? "LOBBY"
                : $"LOBBY ({SteamMatchmaking.GetNumLobbyMembers(Lobby.ActualLobbyID)} PLAYERS)";
            if (MenuGui.Button(rect, text, 32, ModManager.instance.contentHasFinishedLoading))
                Open();
        }

        /// <summary>
        /// The menu behind the screen would receive our clicks too.
        /// </summary>
        private void BlockClicks(bool block)
        {
            if (block && clickBlocker == null)
            {
                clickBlocker = new GameObject("RavenM click blocker", typeof(Canvas), typeof(GraphicRaycaster));
                DontDestroyOnLoad(clickBlocker);
                var canvas = clickBlocker.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = short.MaxValue;

                var image = new GameObject("Image", typeof(Image));
                image.transform.SetParent(clickBlocker.transform, false);
                image.GetComponent<Image>().color = Color.clear;
                var rect = image.GetComponent<RectTransform>();
                rect.anchorMin = Vector2.zero;
                rect.anchorMax = Vector2.one;
                rect.offsetMin = rect.offsetMax = Vector2.zero;
            }

            if (clickBlocker != null && clickBlocker.activeSelf != block)
                clickBlocker.SetActive(block);
        }

        #region Model

        private void UpdateModel()
        {
            var lobby = Lobby;
            model.IsInLobby = lobby.InLobby && lobby.LobbyDataReady;
            model.IsConnecting = lobby.InLobby && !lobby.LobbyDataReady;
            model.IsHost = lobby.IsLobbyOwner;
            model.IsReady = ModManager.instance.contentHasFinishedLoading;
            model.IsRefreshing = lobby.IsSearchingLobbies && Time.unscaledTime < lobby.LobbySearchTime + SEARCH_TIMEOUT;
            model.HasErrorLog = Plugin.instance.hasDetectedException;
            model.Version = $"RavenM v{MyPluginInfo.PLUGIN_VERSION}  {Plugin.BuildGUID.Split('-').Last()}";
            model.Warning = GameManager.instance.buildNumber != Plugin.EXPECTED_BUILD_NUMBER
                ? $"This version of RavenM was made for EA{Plugin.EXPECTED_BUILD_NUMBER}, and may not work with your game." : string.Empty;
            model.Tips = Settings.showTipsAnnouncement.Value ? Settings.tipsAnnoucement.Value : string.Empty;

            if (model.IsInLobby)
                UpdateLobby();
            else
                model.Lobbies = lobby.OpenLobbies
                    .Concat(lobby.RequestedLobby != CSteamID.Nil ? new[] { lobby.RequestedLobby } : new CSteamID[0])
                    .Distinct().Select(CreateEntry).Where(x => x != null).ToList();
        }

        /// <returns>null if the lobby should not be shown</returns>
        private LobbyEntry CreateEntry(CSteamID id)
        {
            string Data(string key) => SteamMatchmaking.GetLobbyData(id, key) ?? string.Empty;

            var entry = new LobbyEntry { Id = id.m_SteamID };
            // Lobbies without an owner are either still loading or not made by RavenM.
            if (!ulong.TryParse(Data("owner"), out ulong owner))
                return Time.unscaledTime < Lobby.LobbySearchTime + LOADING_TIMEOUT ? entry : null;

            var ownerId = new CSteamID(owner);
            if (SteamFriends.RequestUserInformation(ownerId, false))
                entry.Host = "...";
            else
                entry.Host = SteamFriends.GetFriendPersonaName(ownerId);

            entry.IsLoaded = true;
            entry.Name = Data("lobbyname") != string.Empty ? Data("lobbyname") : entry.Host;
            entry.Map = Data("map");
            entry.Mode = Data("gameMode");
            entry.Note = Data("lobbyNote");
            entry.Bots = $"{Data("botAmountEagle")} / {Data("botAmountRaven")}";
            entry.Mods = ModsText(Data("mods"), Data("modtotalsize"));
            entry.Members = SteamMatchmaking.GetNumLobbyMembers(id);
            entry.MemberLimit = SteamMatchmaking.GetLobbyMemberLimit(id);
            entry.IsFriend = SteamFriends.GetFriendRelationship(ownerId) == EFriendRelationship.k_EFriendRelationshipFriend;
            entry.IsStarted = Data(LobbySystem.HASH_LOBBYDATA_STARTED) == LobbySystem.HASH_LOBBYDATA_STARTED_YES;
            entry.IsCampaign = Data(CampaignBattle.LOBBYDATA_STATE) != CampaignBattle.LOBBYDATA_STATE_NONE;
            entry.CanJoinMidgame = Data(LobbySystem.HASH_LOBBYDATA_HOTJOIN) == LobbySystem.HASH_LOBBYDATA_TRUE;
            entry.IsSameVersion = Lobby.IsClientIdMatched(id);
            if (entry.IsCampaign)
            {
                // The rest still are the settings for Instant Action.
                entry.Mode = "Campaign";
                entry.Map = entry.Bots = string.Empty;
            }
            entry.HasPassword = LobbySystem.HasPassword(id);
            // Only the details show it.
            if (view.Selected == entry.Id)
                entry.Avatar = GetAvatar(ownerId);
            return entry;
        }

        private static string ModsText(string mods, string size)
        {
            int count = mods == string.Empty ? 0 : mods.Split(',').Length;
            return count == 0 ? "None" : $"{count} ({size.Trim()})";
        }

        private void UpdateLobby()
        {
            var lobby = Lobby;
            model.Lobby = CreateEntry(lobby.ActualLobbyID) ?? new LobbyEntry();
            model.LobbyCode = lobby.ActualLobbyID.GetAccountID().ToString();
            model.Chat = ChatManager.instance.FullChatLink;
            model.CanShowBoard = CampaignBoardUI.IsAvailable || ConquestScreen.IsAvailable || StrategyScreen.IsAvailable;

            string campaign = lobby.GetLobbyData(CampaignBattle.LOBBYDATA_STATE);
            bool isStarted = lobby.GetLobbyData(LobbySystem.HASH_LOBBYDATA_STARTED) == LobbySystem.HASH_LOBBYDATA_STARTED_YES;
            for (int i = 0; i < 2; i++)
            {
                string name = lobby.GetLobbyData(i + "name");
                model.TeamNames[i] = campaign != CampaignBattle.LOBBYDATA_STATE_NONE ? (i == 0 ? "CAMPAIGN PLAYER" : "CAMPAIGN ENEMY")
                    : string.IsNullOrEmpty(name) ? (i == 0 ? "EAGLE" : "RAVEN") : name;
            }

            int modCount = lobby.GetLobbyData("mods") is string mods && mods != string.Empty ? mods.Split(',').Length : 0;
            model.Members = lobby.GetLobbyMembers().Select(id => CreateMember(id, modCount, isStarted)).ToList();

            bool allLoaded = lobby.AreAllMembersLoaded();
            model.CanStart = lobby.IsLobbyOwner && !lobby.returnToPlayPage && InstantActionConfigMenu.instance != null && model.IsReady;
            model.CanMoveMembers = lobby.IsLobbyOwner && !lobby.IsSideFixed;
            model.LobbyStatus = lobby.isChatOnlyLobby ? "You can only chat in this lobby."
                : ConquestScreen.IsAvailable ? "A game of Conquest is running."
                : StrategyScreen.IsAvailable ? "A game of Strategy is running."
                : campaign == CampaignBattle.LOBBYDATA_STATE_BOARD ? "The host is on the campaign board."
                : CampaignBattle.WaitReason != string.Empty ? CampaignBattle.WaitReason
                : campaign == CampaignBattle.LOBBYDATA_STATE_BATTLE ? "A campaign battle is running."
                : isStarted ? "The match is running."
                : !allLoaded ? "Waiting for everyone to load."
                : lobby.IsLobbyOwner ? "Everyone is ready." : "Waiting for the host to start.";

            model.Download = string.Empty;
            if (lobby.ModsToDownload.Count > 0)
            {
                model.Download = $"Downloading mods: {lobby.ServerMods.Count - lobby.ModsToDownload.Count}/{lobby.ServerMods.Count}";
                if (SteamUGC.GetItemDownloadInfo(lobby.ModsToDownload[0], out ulong done, out ulong total) && total > 0)
                    model.Download += $" ({done / 1048576f:0.0} of {total / 1048576f:0.0} MB)";
            }
        }

        private MemberEntry CreateMember(CSteamID id, int modCount, bool isStarted)
        {
            bool isLoaded = Lobby.GetLobbyMemberData(id, "loaded") == "yes";
            string team = Lobby.GetLobbyMemberData(id, "team");
            string status = isLoaded ? "READY" : "LOADING";

            if (!isLoaded && int.TryParse(Lobby.GetLobbyMemberData(id, "modsDownloaded"), out int downloaded) && downloaded < modCount)
                status = $"MODS {downloaded}/{modCount}";
            else if (team == LobbySystem.HASH_LOBBYDATAM_TEAM_GUEST)
                status = "CHAT ONLY";
            else if (team == LobbySystem.HASH_LOBBYDATAM_TEAM_I)
                status = "SPECTATOR";
            else if (isLoaded && isStarted && Lobby.GetLobbyMemberData(id, "ready") == "yes")
                status = "PLAYING";

            // Show the new side right away. If the player doesn't take it, they go back to the old one.
            if (pendingMoves.TryGetValue(id.m_SteamID, out var move))
            {
                if (team == move.Team || Time.unscaledTime > move.Until || !Lobby.IsLobbyOwner)
                {
                    pendingMoves.Remove(id.m_SteamID);
                }
                else
                {
                    team = move.Team;
                    status = "MOVING";
                    isLoaded = false;
                }
            }

            return new MemberEntry
            {
                Id = id.m_SteamID,
                Name = SteamFriends.GetFriendPersonaName(id),
                Team = team,
                Status = status,
                IsReady = isLoaded,
                IsHost = id == Lobby.OwnerID,
                IsUs = id == SteamUser.GetSteamID(),
                Avatar = GetAvatar(id),
            };
        }

        private Texture2D GetAvatar(CSteamID id)
        {
            if (avatars.TryGetValue(id.m_SteamID, out var texture) && texture != null)
                return texture;

            // -1 means that it is still loading, and 0 that there is none.
            int image = SteamFriends.GetMediumFriendAvatar(id);
            if (image <= 0 || !SteamUtils.GetImageSize(image, out uint width, out uint height) || width == 0 || height == 0)
                return null;

            int row = (int)width * 4;
            var pixels = new byte[row * (int)height];
            if (!SteamUtils.GetImageRGBA(image, pixels, pixels.Length))
                return null;

            // Steam starts at the top, and Unity at the bottom.
            var flipped = new byte[pixels.Length];
            for (int y = 0; y < height; y++)
                Buffer.BlockCopy(pixels, y * row, flipped, ((int)height - 1 - y) * row, row);

            texture = new Texture2D((int)width, (int)height, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave };
            texture.LoadRawTextureData(flipped);
            texture.Apply();
            avatars[id.m_SteamID] = texture;
            return texture;
        }

        #endregion
    }
}
