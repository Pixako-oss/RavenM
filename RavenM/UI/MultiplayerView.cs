using System;
using System.Collections.Generic;
using System.Linq;
using RavenM.Voice;
using UnityEngine;

namespace RavenM.UI
{
    public enum MultiplayerPage { Servers, Host, Lobby, Voice, Help }

    /// <summary>
    /// One lobby in the server browser.
    /// </summary>
    public class LobbyEntry
    {
        public ulong Id;
        public string Name = string.Empty;
        public string Host = string.Empty;
        public string Map = string.Empty;
        public string Mode = string.Empty;
        public string Mods = string.Empty;
        public string Bots = string.Empty;
        public string Note = string.Empty;
        public int Members;
        public int MemberLimit;
        public bool IsFriend;
        public bool IsStarted;
        public bool IsCampaign;
        public bool CanJoinMidgame;
        public bool IsSameVersion;
        public bool HasPassword;
        public bool IsLoaded;
        public Texture Avatar;
    }

    /// <summary>
    /// One player in our lobby.
    /// </summary>
    public class MemberEntry
    {
        public ulong Id;
        public string Name = string.Empty;
        public string Team = string.Empty;
        public string Status = string.Empty;
        public bool IsReady;
        public bool IsHost;
        public bool IsUs;
        public Texture Avatar;
    }

    /// <summary>
    /// The settings for a new lobby.
    /// </summary>
    public class HostSettings
    {
        public string Name = string.Empty;
        public string Note = string.Empty;
        public string MemberLimit = string.Empty;
        public bool FriendsOnly;
        public bool ShowInBrowser;
        public bool JoinMidgame;
        public bool NameTags;
        public bool NameTagsTeamOnly;
        public bool GodInspect;
        public bool Wallhack;
    }

    /// <summary>
    /// What the multiplayer screen shows and does. Has no part in how a lobby works, so that it can also be drawn
    /// outside of the game.
    /// </summary>
    public class MultiplayerModel
    {
        public bool IsInLobby;
        public bool IsConnecting;
        public bool IsHost;
        public bool IsRefreshing;
        public bool IsReady = true;
        public bool HasErrorLog;
        public string Version = string.Empty;
        public string Warning = string.Empty;
        public string Tips = string.Empty;

        public List<LobbyEntry> Lobbies = new List<LobbyEntry>();
        public LobbyEntry Lobby = new LobbyEntry();
        public List<MemberEntry> Members = new List<MemberEntry>();
        public HostSettings Settings = new HostSettings();
        public IVoiceControls Voice;
        public string[] TeamNames = { "EAGLE", "RAVEN" };
        public string LobbyCode = string.Empty;
        public string LobbyStatus = string.Empty;
        public string Download = string.Empty;
        public string Chat = string.Empty;
        public bool CanShowBoard;
        public bool CanStart;
        /// <summary>
        /// The host can drag players to the other side.
        /// </summary>
        public bool CanMoveMembers;

        public Action Close, Refresh, CreateLobby, LeaveLobby, InviteFriends, SwitchSide, ShowBoard, StartMatch;
        public Action OpenInstantAction, OpenCampaigns, OpenConquest, OpenStrategy, CopyCode;
        public Action OpenWebpage, OpenDataFolder, SaveErrorLog, SaveLobbyInfo, ResetConnection;
        public Action<ulong> JoinLobby, SelectLobby, KickMember;
        public Action<string> FindLobby, SendChat;
        public Action<ulong, int> MoveMember;
    }

    /// <summary>
    /// Draws the multiplayer screen.
    /// </summary>
    public class MultiplayerView
    {
        private const float CONTENT_WIDTH = 1700f;
        private const float TOP = 180f;
        private const string CHAT_CONTROL = "RavenM.LobbyChat";

        public MultiplayerPage Page = MultiplayerPage.Servers;
        public ulong Selected;

        private string search = string.Empty;
        private string code = string.Empty;
        private string chatInput = string.Empty;
        private bool hideStarted;
        private bool hideOtherVersions;
        private bool friendsOnly;
        private bool confirmLeave;
        private ulong confirmKick;
        private Vector2 lobbyScroll;
        private Vector2 noteScroll;
        private Vector2 chatScroll;
        private readonly Vector2[] teamScroll = new Vector2[2];

        private static readonly int DRAG_HASH = "RavenM.DragMember".GetHashCode();
        private const float DRAG_THRESHOLD = 8f;
        private ulong pressedMember;
        private ulong draggedMember;
        private bool isDragging;
        private Vector2 dragStart;

        private string shownChat;
        private bool shownVoice;
        private Vector2 inputScroll;
        private Vector2 outputScroll;
        private Vector2 voiceScroll;

        private static float Left => (MenuGui.Width - CONTENT_WIDTH) / 2f;
        private static float Bottom => MenuGui.Height - 110f;

        public void Reset()
        {
            confirmLeave = false;
            confirmKick = 0;
            draggedMember = 0;
            isDragging = false;
        }

        public void Draw(MultiplayerModel model)
        {
            MenuGui.Fill(new Rect(0f, 0f, MenuGui.Width, MenuGui.Height), MenuGui.BACKGROUND);
            MenuGui.Label(new Rect(0f, 20f, MenuGui.Width, 80f), "MULTIPLAYER", 62, MenuGui.TEXT, TextAnchor.MiddleCenter);
            MenuGui.Label(new Rect(MenuGui.Width - 516f, 20f, 500f, 30f), model.Version, 18, MenuGui.DIM, TextAnchor.MiddleRight);

            bool isInLobby = model.IsInLobby || model.IsConnecting;
            if (isInLobby && Page != MultiplayerPage.Help && Page != MultiplayerPage.Voice)
                Page = MultiplayerPage.Lobby;
            else if (!isInLobby && Page == MultiplayerPage.Lobby)
                Page = MultiplayerPage.Servers;

            float x = Left;
            if (isInLobby)
            {
                DrawTab(ref x, "LOBBY", MultiplayerPage.Lobby);
            }
            else
            {
                DrawTab(ref x, "FIND GAME", MultiplayerPage.Servers);
                DrawTab(ref x, "HOST GAME", MultiplayerPage.Host);
            }
            DrawTab(ref x, "VOICE", MultiplayerPage.Voice);
            DrawTab(ref x, "HELP", MultiplayerPage.Help);
            if (Page != MultiplayerPage.Voice)
                shownVoice = false;

            if (model.Warning != string.Empty)
                MenuGui.Label(new Rect(x, 100f, Left + CONTENT_WIDTH - x, 50f), model.Warning, 20, MenuGui.YELLOW, TextAnchor.MiddleRight);

            if (MenuGui.Button(new Rect(16f, MenuGui.Height - 84f, 248f, 68f), isInLobby ? "HIDE" : "BACK", 28))
                model.Close();

            switch (Page)
            {
                case MultiplayerPage.Servers: DrawServers(model); break;
                case MultiplayerPage.Host: DrawHost(model); break;
                case MultiplayerPage.Lobby: DrawLobby(model); break;
                case MultiplayerPage.Voice: DrawVoice(model); break;
                case MultiplayerPage.Help: DrawHelp(model); break;
            }
        }

        private void DrawTab(ref float x, string text, MultiplayerPage page)
        {
            if (MenuGui.Tab(ref x, 100f, text, Page == page))
                Page = page;
        }

        /// <summary>
        /// In the place of the game's PLAY button.
        /// </summary>
        private static bool MainButton(string text, bool enabled = true)
        {
            return MenuGui.Button(new Rect(MenuGui.Width - 336f, MenuGui.Height - 84f, 320f, 68f), text, 28, enabled);
        }

        #region Find game

        private void DrawServers(MultiplayerModel model)
        {
            float x = Left;
            search = MenuGui.TextField(new Rect(x, TOP, 420f, ROW), search, 40, "SEARCH");
            friendsOnly = MenuGui.Toggle(new Rect(x + 450f, TOP, 180f, ROW), "FRIENDS", friendsOnly);
            hideStarted = MenuGui.Toggle(new Rect(x + 630f, TOP, 260f, ROW), "NOT STARTED", hideStarted);
            hideOtherVersions = MenuGui.Toggle(new Rect(x + 880f, TOP, 260f, ROW), "SAME VERSION", hideOtherVersions);

            var list = new Rect(x, TOP + 70f, 1160f, Bottom - TOP - 70f);
            DrawLobbyList(model, list);
            DrawLobbyDetails(model, new Rect(x + 1200f, TOP, 500f, Bottom - TOP));

            var selected = model.Lobbies.FirstOrDefault(l => l.Id == Selected);
            bool canJoin = model.IsReady && selected != null && selected.IsLoaded && !selected.HasPassword;
            if (MainButton(selected != null && selected.IsLoaded && !selected.IsSameVersion ? "JOIN CHAT ONLY" : "JOIN", canJoin))
                model.JoinLobby(selected.Id);
            if (MenuGui.Button(new Rect(MenuGui.Width - 616f, MenuGui.Height - 84f, 264f, 68f), model.IsRefreshing ? "SEARCHING..." : "REFRESH", 28, !model.IsRefreshing))
                model.Refresh();
        }

        private const float ROW = MenuGui.ROW;

        private static readonly float[] COLUMNS = { 16f, 340f, 560f, 790f, 930f, 1015f, 1136f };

        private static void Cell(float y, int column, string text, Color color, int size = 20)
        {
            MenuGui.Label(new Rect(COLUMNS[column], y, COLUMNS[column + 1] - COLUMNS[column] - 12f, ROW), text, size, color);
        }

        private void DrawLobbyList(MultiplayerModel model, Rect rect)
        {
            MenuGui.Fill(rect, MenuGui.PANEL);

            string[] titles = { "LOBBY", "HOST", "MAP", "MODE", "PLAYERS", "STATUS" };
            for (int i = 0; i < titles.Length; i++)
                MenuGui.Label(new Rect(rect.x + COLUMNS[i], rect.y, COLUMNS[i + 1] - COLUMNS[i], 44f), titles[i], 18, MenuGui.DIM);

            var rows = model.Lobbies.Where(IsShown)
                .OrderByDescending(l => l.IsFriend).ThenByDescending(l => l.IsSameVersion).ThenByDescending(l => l.Members).ToList();

            var area = new Rect(rect.x, rect.y + 44f, rect.width, rect.height - 44f);
            if (rows.Count == 0)
            {
                string text = model.IsRefreshing ? "Searching for lobbies..."
                    : model.Lobbies.Count > 0 ? "No lobby matches your filters."
                    : "No lobbies found. Host a game, or enter a friend's lobby code.";
                MenuGui.Label(area, text, 24, MenuGui.DIM, TextAnchor.MiddleCenter);
                return;
            }

            lobbyScroll = MenuGui.BeginScroll(area, lobbyScroll, rows.Count * (ROW + 2f));
            for (int i = 0; i < rows.Count; i++)
            {
                var lobby = rows[i];
                float y = i * (ROW + 2f);
                var row = new Rect(0f, y, rect.width - 24f, ROW);
                MenuGui.Fill(row, lobby.Id == Selected ? new Color(0.2f, 0.45f, 1f, 0.45f) : new Color(0f, 0f, 0f, 0.5f));
                if (MenuGui.Clickable(row))
                {
                    Selected = lobby.Id;
                    model.SelectLobby(lobby.Id);
                }

                if (!lobby.IsLoaded)
                {
                    Cell(y, 0, "Loading...", MenuGui.DIM);
                    continue;
                }

                var color = lobby.IsSameVersion ? MenuGui.TEXT : MenuGui.DIM;
                Cell(y, 0, lobby.Name, color);
                Cell(y, 1, lobby.Host, lobby.IsFriend ? MenuGui.GREEN : color);
                Cell(y, 2, lobby.Map, color);
                Cell(y, 3, lobby.Mode, color);
                Cell(y, 4, $"{lobby.Members}/{lobby.MemberLimit}", color);
                Cell(y, 5, Status(lobby, out var statusColor), statusColor);
            }
            MenuGui.EndScroll();
        }

        private bool IsShown(LobbyEntry lobby)
        {
            if (friendsOnly && !lobby.IsFriend || hideStarted && lobby.IsStarted || hideOtherVersions && !lobby.IsSameVersion)
                return false;
            return new[] { lobby.Name, lobby.Host, lobby.Map, lobby.Mode }
                .Any(text => text.IndexOf(search.Trim(), StringComparison.OrdinalIgnoreCase) >= 0);
        }

        private static string Status(LobbyEntry lobby, out Color color)
        {
            color = MenuGui.DIM;
            if (!lobby.IsSameVersion)
                return "VERSION";
            color = MenuGui.YELLOW;
            if (lobby.Members >= lobby.MemberLimit)
                return "FULL";
            if (lobby.IsCampaign)
                return "CAMPAIGN";
            if (lobby.IsStarted)
                return "PLAYING";
            color = MenuGui.GREEN;
            return "OPEN";
        }

        private void DrawLobbyDetails(MultiplayerModel model, Rect rect)
        {
            // A code from a friend works without the list.
            MenuGui.Label(new Rect(rect.x, rect.y - 4f, 200f, 28f), "LOBBY CODE", 18, MenuGui.DIM);
            code = MenuGui.TextField(new Rect(rect.x, rect.y + 26f, 350f, ROW), code, 20, "123456789");
            if (MenuGui.Button(new Rect(rect.x + 360f, rect.y + 26f, 140f, ROW), "FIND", 24, code.Trim() != string.Empty))
                model.FindLobby(code.Trim());

            var panel = new Rect(rect.x, rect.y + 96f, rect.width, rect.height - 96f);
            MenuGui.Fill(panel, MenuGui.PANEL);

            var lobby = model.Lobbies.FirstOrDefault(l => l.Id == Selected);
            if (lobby == null || !lobby.IsLoaded)
            {
                MenuGui.Label(panel, lobby == null ? "Select a lobby." : "Loading...", 24, MenuGui.DIM, TextAnchor.MiddleCenter);
                return;
            }

            float x = panel.x + 24f;
            float width = panel.width - 48f;
            Avatar(new Rect(x, panel.y + 24f, 72f, 72f), lobby.Avatar);
            MenuGui.Label(new Rect(x + 90f, panel.y + 22f, width - 90f, 40f), lobby.Name, 28, MenuGui.TEXT);
            MenuGui.Label(new Rect(x + 90f, panel.y + 60f, width - 90f, 36f), "Host: " + lobby.Host, 20, MenuGui.DIM);

            float y = panel.y + 120f;
            Info(x, ref y, width, "MAP", lobby.Map);
            Info(x, ref y, width, "MODE", lobby.Mode);
            Info(x, ref y, width, "PLAYERS", $"{lobby.Members}/{lobby.MemberLimit}");
            Info(x, ref y, width, "BOTS", lobby.Bots);
            Info(x, ref y, width, "MODS", lobby.Mods);

            string warning = lobby.HasPassword ? "This lobby has a password, which RavenM can't use yet."
                : !lobby.IsSameVersion ? "The host has another version of RavenM or the game. You can chat, but not play."
                : lobby.IsStarted && !lobby.CanJoinMidgame && !lobby.IsCampaign ? "The match has started, and nobody can join it midgame. You can chat until it ends."
                : string.Empty;
            y += 10f;
            if (warning != string.Empty)
            {
                float height = MenuGui.TextHeight(warning, 20, width) + 4f;
                MenuGui.Label(new Rect(x, y, width, height), warning, 20, MenuGui.YELLOW, TextAnchor.UpperLeft, wrap: true);
                y += height + 14f;
            }

            if (lobby.Note != string.Empty && panel.yMax - y > 60f)
            {
                var area = new Rect(x, y, width, panel.yMax - y - 16f);
                float height = MenuGui.TextHeight(lobby.Note, 20, width - 28f) + 4f;
                noteScroll = MenuGui.BeginScroll(area, noteScroll, height);
                MenuGui.Label(new Rect(0f, 0f, width - 28f, height), lobby.Note, 20, MenuGui.TEXT, TextAnchor.UpperLeft, wrap: true);
                MenuGui.EndScroll();
            }
        }

        private static void Info(float x, ref float y, float width, string title, string text)
        {
            MenuGui.Label(new Rect(x, y, 130f, 34f), title, 18, MenuGui.DIM);
            MenuGui.Label(new Rect(x + 130f, y, width - 130f, 34f), string.IsNullOrEmpty(text) ? "-" : text, 22, MenuGui.TEXT);
            y += 38f;
        }

        private static void Avatar(Rect rect, Texture texture)
        {
            MenuGui.Fill(rect, new Color(1f, 1f, 1f, 0.08f));
            if (texture != null)
                MenuGui.Texture(rect, texture, Color.white);
        }

        #endregion

        #region Host game

        private void DrawHost(MultiplayerModel model)
        {
            var settings = model.Settings;
            float x = Left;
            float y = TOP;

            MenuGui.Label(new Rect(x, y, 760f, 36f), "LOBBY NAME", 24, MenuGui.TEXT);
            settings.Name = MenuGui.TextField(new Rect(x, y + 40f, 760f, 56f), settings.Name, 40);
            y += 126f;
            MenuGui.Label(new Rect(x, y, 760f, 36f), "MOST PLAYERS (2 TO 250)", 24, MenuGui.TEXT);
            string limit = MenuGui.TextField(new Rect(x, y + 40f, 200f, 56f), settings.MemberLimit, 3);
            settings.MemberLimit = new string(limit.Where(c => c >= '0' && c <= '9').ToArray());
            y += 126f;
            MenuGui.Label(new Rect(x, y, 760f, 36f), "NOTE FOR OTHER PLAYERS", 24, MenuGui.TEXT);
            settings.Note = MenuGui.TextField(new Rect(x, y + 40f, 760f, 200f), settings.Note, 500, multiline: true);

            x += 900f;
            y = TOP;
            MenuGui.Label(new Rect(x, y, 800f, 36f), "WHO CAN JOIN", 24, MenuGui.TEXT);
            settings.FriendsOnly = Option(x, ref y, "FRIENDS ONLY", settings.FriendsOnly);
            settings.ShowInBrowser = Option(x, ref y, "SHOW IN THE LOBBY LIST", settings.ShowInBrowser);
            settings.JoinMidgame = Option(x, ref y, "CAN JOIN AFTER THE MATCH HAS STARTED", settings.JoinMidgame);

            y += 84f;
            MenuGui.Label(new Rect(x, y, 800f, 36f), "IN THE MATCH", 24, MenuGui.TEXT);
            settings.NameTags = Option(x, ref y, "NAME TAGS", settings.NameTags);
            settings.NameTagsTeamOnly = Option(x, ref y, "NAME TAGS ONLY FOR YOUR OWN TEAM", settings.NameTagsTeamOnly, settings.NameTags);
            settings.GodInspect = Option(x, ref y, "GOD INSPECT (PHOTO MODE)", settings.GodInspect);
            settings.Wallhack = Option(x, ref y, "WALLHACK", settings.Wallhack);

            y += 84f;
            string help = "You choose Instant Action, a campaign, classic Conquest or Earth Strategy after the lobby is open. In a campaign, friends can fight with you or play the enemy.";
            MenuGui.Label(new Rect(x, y, 760f, 90f), help, 22, MenuGui.DIM, TextAnchor.UpperLeft, wrap: true);

            if (MainButton("CREATE LOBBY", model.IsReady && settings.Name.Trim() != string.Empty))
                model.CreateLobby();
        }

        private static bool Option(float x, ref float y, string text, bool value, bool enabled = true)
        {
            y += 54f;
            return MenuGui.Toggle(new Rect(x, y, 760f, ROW), text, value, enabled);
        }

        #endregion

        #region Lobby

        private void DrawLobby(MultiplayerModel model)
        {
            if (!model.IsInLobby)
            {
                MenuGui.Label(new Rect(0f, TOP, MenuGui.Width, Bottom - TOP), "Waiting for Steam...", 30, MenuGui.DIM, TextAnchor.MiddleCenter);
                if (MainButton("CANCEL"))
                    model.LeaveLobby();
                return;
            }

            float x = Left;
            int dragControl = GUIUtility.GetControlID(DRAG_HASH, FocusType.Passive);
            var teamRects = new Rect[2];
            float teamHeight = Mathf.Max(200f, (Bottom - TOP) * 0.52f);
            for (int team = 0; team < 2; team++)
            {
                teamRects[team] = new Rect(x + team * 590f, TOP, 570f, teamHeight);
                DrawTeam(model, team, teamRects[team]);
            }

            DrawChat(model, new Rect(x, TOP + teamHeight + 20f, 1160f, Bottom - TOP - teamHeight - 20f));
            DrawLobbyInfo(model, new Rect(x + 1200f, TOP, 500f, Bottom - TOP));

            if (model.CanShowBoard)
            {
                if (MainButton("SHOW THE BOARD"))
                    model.ShowBoard();
            }
            else if (model.IsHost && MainButton("START MATCH", model.CanStart))
            {
                model.StartMatch();
            }

            // Last, so that the dragged player is in front of everything.
            DragMember(model, dragControl, teamRects);
        }

        private static int TeamIndex(MemberEntry member) => member.Team == "E" ? 0 : member.Team == "R" ? 1 : -1;

        private void DragMember(MultiplayerModel model, int control, Rect[] teamRects)
        {
            var current = Event.current;
            ulong pressed = pressedMember;
            pressedMember = 0;

            if (pressed != 0 && current.type == EventType.MouseDown)
            {
                draggedMember = pressed;
                isDragging = false;
                dragStart = current.mousePosition;
                // Until the button is released, nothing else reacts to the mouse.
                GUIUtility.hotControl = control;
                current.Use();
                return;
            }

            if (draggedMember == 0)
                return;

            var member = model.Members.FirstOrDefault(m => m.Id == draggedMember);
            bool isHeld = GUIUtility.hotControl == control;
            if (!isHeld || !model.CanMoveMembers || member == null || TeamIndex(member) == -1)
            {
                if (isHeld)
                    GUIUtility.hotControl = 0;
                draggedMember = 0;
                isDragging = false;
                return;
            }

            int target = 1 - TeamIndex(member);
            bool isOverTarget = isDragging && MenuGui.IsHovered(teamRects[target]);

            if (current.type == EventType.MouseDrag)
            {
                isDragging |= (current.mousePosition - dragStart).magnitude > DRAG_THRESHOLD * MenuGui.Scale;
                current.Use();
            }
            else if (current.type == EventType.MouseUp)
            {
                GUIUtility.hotControl = 0;
                draggedMember = 0;
                isDragging = false;
                current.Use();
                if (isOverTarget)
                    model.MoveMember(member.Id, target);
            }
            else if (current.type == EventType.Repaint && isDragging)
            {
                var color = target == 0 ? MenuGui.BLUE : MenuGui.RED;
                color.a = isOverTarget ? 0.35f : 0.12f;
                MenuGui.Fill(teamRects[target], color);

                var mouse = current.mousePosition * (1f / MenuGui.Scale);
                var card = new Rect(mouse.x - 40f, mouse.y - 36f, 380f, 72f);
                MenuGui.Fill(new Rect(card.x - 2f, card.y - 2f, card.width + 4f, card.height + 4f), MenuGui.DIM);
                MenuGui.Fill(card, new Color(0.08f, 0.08f, 0.085f, 1f));
                Avatar(new Rect(card.x + 10f, card.y + 11f, 50f, 50f), member.Avatar);
                MenuGui.Label(new Rect(card.x + 74f, card.y + 4f, card.width - 84f, 36f), member.Name, 22, MenuGui.TEXT);
                MenuGui.Label(new Rect(card.x + 74f, card.y + 38f, card.width - 84f, 28f),
                    isOverTarget ? "Release to move to " + model.TeamNames[target] : "Drag to " + model.TeamNames[target], 18, MenuGui.DIM);
            }
        }

        private void DrawTeam(MultiplayerModel model, int team, Rect rect)
        {
            string id = team == 0 ? "E" : "R";
            var members = model.Members.Where(m => m.Team == id).ToList();

            MenuGui.Fill(rect, MenuGui.PANEL);
            MenuGui.Fill(new Rect(rect.x, rect.y, rect.width, 52f), MenuGui.BAR);
            MenuGui.Fill(new Rect(rect.x, rect.y + 52f, rect.width, 4f), team == 0 ? MenuGui.BLUE : MenuGui.RED);
            MenuGui.Label(new Rect(rect.x + 16f, rect.y, rect.width - 100f, 52f), model.TeamNames[team], 26, MenuGui.TEXT);
            MenuGui.Label(new Rect(rect.xMax - 96f, rect.y, 80f, 52f), members.Count.ToString(), 26, MenuGui.DIM, TextAnchor.MiddleRight);

            if (model.CanMoveMembers && members.Count > 0)
                MenuGui.Label(new Rect(rect.xMax - 300f, rect.y, 240f, 52f), "DRAG TO MOVE", 16, MenuGui.DIM, TextAnchor.MiddleRight);

            var area = new Rect(rect.x, rect.y + 60f, rect.width, rect.height - 60f);
            // Rows that are scrolled out of the area are not visible, but would still be under the mouse.
            bool canGrab = model.CanMoveMembers && MenuGui.IsHovered(area);
            teamScroll[team] = MenuGui.BeginScroll(area, teamScroll[team], members.Count * MEMBER_ROW);
            for (int i = 0; i < members.Count; i++)
            {
                var member = members[i];
                float y = i * MEMBER_ROW;
                float width = rect.width - 24f;
                var row = new Rect(0f, y, width, MEMBER_ROW - 4f);
                MenuGui.Fill(row, MemberColor(model.Voice, member));
                // The host of a campaign always plays the blue side.
                bool isGrabbable = canGrab && MenuGui.IsHovered(row) && !(member.IsHost && model.Lobby.IsCampaign);
                if (isDragging && draggedMember == member.Id || isGrabbable && draggedMember == 0)
                    MenuGui.Fill(row, new Color(1f, 1f, 1f, 0.07f));
                DrawVoiceAvatar(model.Voice, member, new Rect(10f, y + 11f, 50f, 50f));

                bool canKick = model.IsHost && !member.IsUs;
                MenuGui.Label(new Rect(74f, y + 2f, 300f, 38f), member.Name, 22, model.Voice.IsSpeaking(member.Id) ? MenuGui.GREEN : MenuGui.TEXT);
                DrawMemberVolume(model.Voice, member, new Rect(74f, y + 38f, 300f, 26f));
                MenuGui.Label(new Rect(width - 160f, y + 2f, 146f, canKick ? 32f : 68f), member.IsHost ? "HOST" : member.Status, 18,
                    member.IsHost ? MenuGui.YELLOW : member.IsReady ? MenuGui.GREEN : MenuGui.DIM, TextAnchor.MiddleRight);

                if (canKick && MenuGui.Button(new Rect(width - 94f, y + 34f, 80f, 32f), confirmKick == member.Id ? "SURE?" : "KICK", 16))
                {
                    if (confirmKick == member.Id)
                        model.KickMember(member.Id);
                    confirmKick = confirmKick == member.Id ? 0 : member.Id;
                }

                // The controls above have used up the click if it was for them.
                if (isGrabbable && Event.current.type == EventType.MouseDown && Event.current.button == 0)
                    pressedMember = member.Id;
            }
            MenuGui.EndScroll();
        }

        private const float MEMBER_ROW = 76f;

        private static Color MemberColor(IVoiceControls voice, MemberEntry member)
        {
            return voice.IsSpeaking(member.Id) ? new Color(0.2f, 0.55f, 0.2f, 0.45f) : new Color(0f, 0f, 0f, member.IsUs ? 0.75f : 0.4f);
        }

        /// <summary>
        /// With a green border while they are speaking.
        /// </summary>
        private static void DrawVoiceAvatar(IVoiceControls voice, MemberEntry member, Rect rect)
        {
            if (voice.IsSpeaking(member.Id))
                MenuGui.Fill(new Rect(rect.x - 4f, rect.y - 4f, rect.width + 8f, rect.height + 8f), MenuGui.GREEN);
            MenuGui.Fill(rect, new Color(0.15f, 0.15f, 0.155f));
            Avatar(rect, member.Avatar);
        }

        private static void DrawMemberVolume(IVoiceControls voice, MemberEntry member, Rect rect)
        {
            if (member.IsUs)
            {
                if (voice.Mode != VoiceMode.Off)
                {
                    MuteButton(voice, new Rect(rect.xMax - 124f, rect.y, 124f, rect.height), 16);
                    rect.width -= 130f;
                }
                string text = voice.Mode == VoiceMode.Off ? "Microphone off"
                    : voice.IsMuted ? "You are muted"
                    : voice.Mode == VoiceMode.OpenMic ? "Microphone on"
                    : $"Hold {voice.TalkKeyName} to talk";
                MenuGui.Label(rect, text, 18, voice.IsMuted && voice.Mode != VoiceMode.Off ? MenuGui.RED : MenuGui.DIM);
            }
            else if (!voice.HasVoice(member.Id))
            {
                MenuGui.Label(rect, "No voice chat", 18, MenuGui.DIM);
            }
            else
            {
                float volume = voice.GetVolume(member.Id);
                float changed = MenuGui.Slider(new Rect(rect.x, rect.y, rect.width - 80f, rect.height), volume, 0f, VoiceVolumes.MAX, 0.05f);
                if (changed != volume)
                    voice.SetVolume(member.Id, changed);
                MenuGui.Label(new Rect(rect.xMax - 68f, rect.y, 68f, rect.height), Percent(changed), 18, changed == 0f ? MenuGui.RED : MenuGui.DIM);
            }
        }

        private static void MuteButton(IVoiceControls voice, Rect rect, int size)
        {
            string text = $"{(voice.IsMuted ? "UNMUTE" : "MUTE")} ({voice.MuteKeyName})";
            if (MenuGui.Button(rect, text, size, color: voice.IsMuted ? new Color(0.7f, 0.15f, 0.1f, 0.9f) : MenuGui.BAR))
                voice.IsMuted = !voice.IsMuted;
        }

        private static string Percent(float volume) => volume == 0f ? "MUTED" : $"{Mathf.RoundToInt(volume * 100f)}%";

        private void DrawChat(MultiplayerModel model, Rect rect)
        {
            MenuGui.Fill(rect, MenuGui.PANEL);
            var area = new Rect(rect.x + 16f, rect.y + 12f, rect.width - 32f, rect.height - 78f);
            float height = MenuGui.TextHeight(model.Chat, 20, area.width - 28f, rich: true) + 4f;
            if (shownChat != model.Chat)
            {
                shownChat = model.Chat;
                chatScroll.y = float.MaxValue;
            }
            chatScroll = MenuGui.BeginScroll(area, chatScroll, height);
            // The chat log already is rich text.
            MenuGui.Label(new Rect(0f, 0f, area.width - 28f, height), model.Chat, 20, MenuGui.TEXT, TextAnchor.UpperLeft, wrap: true, rich: true);
            MenuGui.EndScroll();

            // The text field would use up the key first.
            var key = Event.current;
            bool send = key.type == EventType.KeyDown && (key.keyCode == KeyCode.Return || key.keyCode == KeyCode.KeypadEnter)
                && GUI.GetNameOfFocusedControl() == CHAT_CONTROL;
            if (send)
                key.Use();

            chatInput = MenuGui.TextField(new Rect(rect.x, rect.yMax - 54f, rect.width - 150f, 54f), chatInput, 300, "WRITE A MESSAGE", CHAT_CONTROL);
            send |= MenuGui.Button(new Rect(rect.xMax - 140f, rect.yMax - 54f, 140f, 54f), "SEND", 24, chatInput.Trim() != string.Empty);
            if (send && chatInput.Trim() != string.Empty)
            {
                model.SendChat(chatInput);
                chatInput = string.Empty;
            }
        }

        private void DrawLobbyInfo(MultiplayerModel model, Rect rect)
        {
            MenuGui.Fill(rect, MenuGui.PANEL);
            float x = rect.x + 24f;
            float width = rect.width - 48f;
            float y = rect.y + 14f;

            MenuGui.Label(new Rect(x, y, width, 42f), model.Lobby.Name, 28, MenuGui.TEXT);
            y += 42f;
            MenuGui.Label(new Rect(x, y, width, 32f), model.LobbyStatus, 20, MenuGui.YELLOW);
            y += 42f;

            if (!model.Lobby.IsCampaign)
            {
                Info(x, ref y, width, "MAP", model.Lobby.Map);
                Info(x, ref y, width, "MODE", model.Lobby.Mode);
                Info(x, ref y, width, "BOTS", model.Lobby.Bots);
            }
            Info(x, ref y, width, "MODS", model.Lobby.Mods);
            Info(x, ref y, width, "PLAYERS", $"{model.Members.Count}/{model.Lobby.MemberLimit}");
            MenuGui.Label(new Rect(x, y, 130f, 34f), "CODE", 18, MenuGui.DIM);
            MenuGui.Label(new Rect(x + 130f, y, width - 230f, 34f), model.LobbyCode, 22, MenuGui.TEXT);
            if (MenuGui.Button(new Rect(x + width - 90f, y, 90f, 34f), "COPY", 18))
                model.CopyCode();
            y += 44f;

            var others = model.Members.Where(m => m.Team != "E" && m.Team != "R").ToList();
            if (others.Count > 0)
            {
                string text = "Not on a side: " + string.Join(", ", others.Select(m => m.Name + (m.Status != string.Empty ? $" ({m.Status.ToLowerInvariant()})" : "")).ToArray());
                float height = Mathf.Min(54f, MenuGui.TextHeight(text, 18, width) + 4f);
                MenuGui.Label(new Rect(x, y, width, height), text, 18, MenuGui.DIM, TextAnchor.UpperLeft, wrap: true);
                y += height + 6f;
            }
            if (model.Download != string.Empty)
                MenuGui.Label(new Rect(x, y, width, 50f), model.Download, 20, MenuGui.YELLOW, TextAnchor.UpperLeft, wrap: true);

            y = rect.yMax - 24f;
            string leave = confirmLeave ? (model.IsHost ? "CLOSE THE LOBBY FOR EVERYONE?" : "REALLY LEAVE?") : "LEAVE LOBBY";
            if (MenuButton(x, ref y, width, leave))
            {
                if (confirmLeave)
                    model.LeaveLobby();
                confirmLeave = !confirmLeave;
            }
            if (MenuButton(x, ref y, width, "INVITE STEAM FRIENDS"))
                model.InviteFriends();
            if (MenuButton(x, ref y, width, "SWITCH SIDE"))
                model.SwitchSide();
            if (model.IsHost)
            {
                float half = (width - 8f) / 2f;
                float row = y;
                if (MenuButton(x, ref row, half, "CAMPAIGNS"))
                    model.OpenCampaigns();
                if (MenuButton(x + half + 8f, ref y, half, "CLASSIC CONQUEST", 20))
                    model.OpenConquest();
                row = y;
                if (MenuButton(x, ref row, half, "INSTANT ACTION"))
                    model.OpenInstantAction();
                if (MenuButton(x + half + 8f, ref y, half, "EARTH STRATEGY", 20))
                    model.OpenStrategy();
            }
        }

        /// <summary>
        /// From the bottom to the top.
        /// </summary>
        private static bool MenuButton(float x, ref float y, float width, string text, int size = 22)
        {
            y -= 54f;
            bool clicked = MenuGui.Button(new Rect(x, y, width, 54f), text, size);
            y -= 8f;
            return clicked;
        }

        #endregion

        #region Voice

        private void DrawVoice(MultiplayerModel model)
        {
            var voice = model.Voice;
            if (!shownVoice)
                voice.ListDevices();
            shownVoice = true;

            float x = Left;
            float y = TOP;
            float listHeight = Mathf.Max(150f, Bottom - TOP - 480f);

            MenuGui.Label(new Rect(x, y, 550f, 36f), "MICROPHONE", 24, MenuGui.TEXT);
            string input = DrawDevices(new Rect(x, y + 44f, 550f, listHeight), ref inputScroll, voice.Inputs, voice.InputDevice);
            if (input != voice.InputDevice)
                voice.InputDevice = input;

            MenuGui.Label(new Rect(x + 590f, y, 550f, 36f), "SPEAKERS OR HEADPHONES", 24, MenuGui.TEXT);
            string output = DrawDevices(new Rect(x + 590f, y + 44f, 550f, listHeight), ref outputScroll, voice.Outputs, voice.OutputDevice);
            if (output != voice.OutputDevice)
                voice.OutputDevice = output;

            y += listHeight + 64f;
            float left = y;
            voice.InputVolume = VolumeSlider(x, ref left, "MICROPHONE VOLUME", voice.InputVolume, VoiceEngine.MAX_GAIN);

            MenuGui.Label(new Rect(x, left, 550f, 30f), "YOUR VOICE", 18, MenuGui.DIM);
            var meter = new Rect(x, left + 34f, 550f, 14f);
            bool isOpenMic = voice.Mode == VoiceMode.OpenMic;
            MenuGui.Fill(meter, MenuGui.BAR);
            MenuGui.Fill(new Rect(meter.x, meter.y, meter.width * voice.Level, meter.height), voice.IsSending ? MenuGui.GREEN : MenuGui.DIM);
            left += 66f;
            if (isOpenMic)
            {
                MenuGui.Label(new Rect(x, left, 550f, 30f), "ONLY SEND WHAT IS LOUDER THAN", 18, MenuGui.DIM);
                voice.Threshold = MenuGui.Slider(new Rect(x, left + 32f, 550f, 30f), voice.Threshold, 0f, 1f, 0.01f);
            }

            float right = y;
            voice.OutputVolume = VolumeSlider(x + 590f, ref right, "VOICE VOLUME", voice.OutputVolume, VoiceVolumes.MAX);
            if (MenuGui.Button(new Rect(x + 590f, right + 8f, 550f, 54f), voice.IsTesting ? "STOP THE TEST" : "HEAR YOURSELF", 22))
                voice.IsTesting = !voice.IsTesting;
            string error = voice.InputError != string.Empty ? voice.InputError : voice.OutputError;
            MenuGui.Label(new Rect(x + 590f, right + 72f, 550f, 60f), error, 20, MenuGui.YELLOW, TextAnchor.UpperLeft, wrap: true);

            y += 226f;
            MenuGui.Label(new Rect(x, y, 550f, 36f), "WHEN CAN OTHERS HEAR YOU?", 24, MenuGui.TEXT);
            if (voice.Mode != VoiceMode.Off)
                MuteButton(voice, new Rect(x + 770f, y - 12f, 370f, 46f), 22);
            y += 44f;
            ModeButton(voice, new Rect(x, y, 370f, 54f), VoiceMode.OpenMic, "WHENEVER YOU SPEAK");
            ModeButton(voice, new Rect(x + 385f, y, 370f, 54f), VoiceMode.PushToTalk, $"HOLD {voice.TalkKeyName}");
            ModeButton(voice, new Rect(x + 770f, y, 370f, 54f), VoiceMode.Off, "NEVER");
            string help = "In the lobby, everyone hears everyone. In a match, only players close to you hear you, on both sides.";
            MenuGui.Label(new Rect(x, y + 62f, 1140f, 34f), help, 20, MenuGui.DIM);

            DrawVoiceMembers(model, new Rect(x + 1200f, TOP, 500f, Bottom - TOP));
        }

        private static void ModeButton(IVoiceControls voice, Rect rect, VoiceMode mode, string text)
        {
            if (MenuGui.Button(rect, text, 22, color: voice.Mode == mode ? SELECTED : MenuGui.BAR))
                voice.Mode = mode;
        }

        private static float VolumeSlider(float x, ref float y, string title, float volume, float max)
        {
            MenuGui.Label(new Rect(x, y, 400f, 30f), title, 18, MenuGui.DIM);
            MenuGui.Label(new Rect(x + 400f, y, 150f, 30f), Percent(volume), 18, MenuGui.TEXT, TextAnchor.MiddleRight);
            volume = MenuGui.Slider(new Rect(x, y + 32f, 550f, 30f), volume, 0f, max, 0.05f);
            y += 74f;
            return volume;
        }

        private static readonly Color SELECTED = new Color(0.2f, 0.45f, 1f, 0.45f);

        /// <returns>the ID of the selected device</returns>
        private static string DrawDevices(Rect rect, ref Vector2 scroll, List<VoiceDevice> devices, string selected)
        {
            MenuGui.Fill(rect, MenuGui.PANEL);
            var shown = new List<VoiceDevice> { new VoiceDevice { Name = "System default" } };
            shown.AddRange(devices);
            if (shown.All(device => device.Id != selected))
                shown.Add(new VoiceDevice { Id = selected, Name = "Not connected, using the default" });

            scroll = MenuGui.BeginScroll(rect, scroll, shown.Count * 46f);
            for (int i = 0; i < shown.Count; i++)
            {
                var row = new Rect(0f, i * 46f, rect.width - 24f, 44f);
                MenuGui.Fill(row, shown[i].Id == selected ? SELECTED : new Color(0f, 0f, 0f, 0.5f));
                if (MenuGui.Clickable(row))
                    selected = shown[i].Id;
                MenuGui.Label(new Rect(14f, row.y, row.width - 28f, row.height), shown[i].Name, 20, MenuGui.TEXT);
            }
            MenuGui.EndScroll();
            return selected;
        }

        /// <summary>
        /// Also has those who are not on a side.
        /// </summary>
        private void DrawVoiceMembers(MultiplayerModel model, Rect rect)
        {
            MenuGui.Fill(rect, MenuGui.PANEL);
            MenuGui.Fill(new Rect(rect.x, rect.y, rect.width, 52f), MenuGui.BAR);
            MenuGui.Label(new Rect(rect.x + 16f, rect.y, rect.width - 32f, 52f), "PLAYERS", 26, MenuGui.TEXT);
            var area = new Rect(rect.x, rect.y + 60f, rect.width, rect.height - 60f);
            if (!model.IsInLobby)
            {
                MenuGui.Label(area, "Everyone in your lobby\nwill be listed here.", 22, MenuGui.DIM, TextAnchor.MiddleCenter);
                return;
            }

            voiceScroll = MenuGui.BeginScroll(area, voiceScroll, model.Members.Count * MEMBER_ROW);
            for (int i = 0; i < model.Members.Count; i++)
            {
                var member = model.Members[i];
                float y = i * MEMBER_ROW;
                MenuGui.Fill(new Rect(0f, y, rect.width - 24f, MEMBER_ROW - 4f), MemberColor(model.Voice, member));
                DrawVoiceAvatar(model.Voice, member, new Rect(10f, y + 11f, 50f, 50f));
                MenuGui.Label(new Rect(74f, y + 2f, 386f, 38f), member.Name, 22, model.Voice.IsSpeaking(member.Id) ? MenuGui.GREEN : MenuGui.TEXT);
                DrawMemberVolume(model.Voice, member, new Rect(74f, y + 38f, 386f, 26f));
            }
            MenuGui.EndScroll();
        }

        #endregion

        private void DrawHelp(MultiplayerModel model)
        {
            float x = Left;
            float y = TOP;
            const string help =
                "1. One player opens HOST GAME and creates a lobby.\n"
                + "2. Friends join from FIND GAME, with a Steam invite, or with the lobby code.\n"
                + "3. The host sets up Instant Action, a campaign, classic Conquest or Earth Strategy. Everyone else joins each battle automatically.\n"
                + "4. In both kinds of Conquest and in Earth Strategy, everyone sees the board, and one player on the enemy side moves the enemy's troops.\n\n"
                + "Everyone needs the same version of RavenM and the game. Missing Workshop mods are downloaded when you join.\n"
                + "Press M in the menu to show or hide this screen. Choose your microphone on the VOICE page.";
            MenuGui.Label(new Rect(x, y, 1060f, 420f), help, 24, MenuGui.TEXT, TextAnchor.UpperLeft, wrap: true);

            if (model.Tips != string.Empty)
            {
                MenuGui.Label(new Rect(x, y + 440f, 1060f, 30f), "NEWS FROM THE RAVENM COMMUNITY", 18, MenuGui.DIM);
                MenuGui.Label(new Rect(x, y + 474f, 1060f, Bottom - y - 474f), model.Tips, 20, MenuGui.DIM, TextAnchor.UpperLeft, wrap: true);
            }

            x += 1200f;
            y = TOP - 62f;
            if (HelpButton(x, ref y, "PROJECT WEBPAGE")) model.OpenWebpage();
            if (HelpButton(x, ref y, "OPEN DATA FOLDER")) model.OpenDataFolder();
            if (HelpButton(x, ref y, "SAVE ERROR LOG", model.HasErrorLog)) model.SaveErrorLog();
            if (model.IsInLobby)
            {
                if (HelpButton(x, ref y, "SAVE LOBBY INFO")) model.SaveLobbyInfo();
                if (HelpButton(x, ref y, "RESET CONNECTION")) model.ResetConnection();
            }
        }

        private static bool HelpButton(float x, ref float y, string text, bool enabled = true)
        {
            y += 62f;
            return MenuGui.Button(new Rect(x, y, 500f, 54f), text, 22, enabled);
        }
    }
}
