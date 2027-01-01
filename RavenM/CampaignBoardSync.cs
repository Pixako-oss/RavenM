using System;
using System.Collections.Generic;
using System.Linq;
using RavenM.Conquest;
using SimpleJSON;
using Steamworks;
using UnityEngine;

namespace RavenM
{
    /// <summary>
    /// The campaign board that runs on the host. This is the only part that has to know how the campaign works.
    /// </summary>
    public interface ICampaignBoard
    {
        int HostTeam { get; }

        /// <summary>
        /// Can friends on the host's side move too?
        /// </summary>
        bool IsHostTeamShared { get; }

        /// <summary>
        /// Called regularly while the host is on the board.
        /// </summary>
        void Update();

        /// <summary>
        /// The state everyone should see. Leave out anything that changes without a move, as each change is sent.
        /// </summary>
        /// <param name="turnTeam">The team that has to move, `BOTH_TEAMS`, or -1 while nobody can, such as during an animation</param>
        /// <returns>null while the board is not ready</returns>
        JSONNode Capture(out int turnTeam);

        /// <summary>
        /// Check a move of another player against the campaign's rules, and make it if it is legal.
        /// </summary>
        /// <returns>why it is not legal, or null if it was made</returns>
        string TryMove(int team, JSONNode move);
    }

    /// <summary>
    /// Shows the host's campaign board to the lobby, and lets the players of both sides move on it.
    /// The board goes through the lobby data, which only the host can write and which late joiners get too. Moves
    /// go through lobby messages. There is no match connection between battles.
    /// </summary>
    public static class CampaignBoardSync
    {
        private const string LOBBYDATA_BOARD_HEADER = "campaignBoard";
        private const string LOBBYDATA_BOARD_CHUNK = "campaignBoard_";
        private const string LOBBYDATA_MOVE_RESULT = "campaignMoveResult_";
        private const string MESSAGE_VERSION = "campaignBoardVersion:";
        private const string MESSAGE_REQUEST = "campaignBoardRequest:";
        private const string MESSAGE_DATA = "campaignBoardData:";
        private const float HOST_INTERVAL = 0.5f;
        private const float ANNOUNCE_INTERVAL = 5f;
        private const float SEND_INTERVAL = 2f;
        private const float REQUEST_DELAY = 3f;
        private const float MOVE_TIMEOUT = 10f;

        // Host
        private static ICampaignBoard board;
        private static CampaignBoardSnapshot published;
        private static string publishedContent;
        private static float nextUpdate;
        private static bool boardFailed;
        private static List<string> publishedMessages;
        private static float nextAnnounce;
        private static float nextSend;

        // Client
        private static string receivedHeader;
        private static LobbyBlobMessages receivedMessages = new LobbyBlobMessages(MESSAGE_DATA);
        // Boards that the host has left. Late data must not bring them back.
        private static readonly HashSet<string> oldSessions = new HashSet<string>();
        private static string announcedSession = string.Empty;
        private static int announcedVersion;
        private static float missingSince = -1f;
        private static int lastMoveNumber;
        private static float lastMoveTime;

        /// <summary>
        /// The latest board from the host, or null if there is none yet. Client only.
        /// </summary>
        public static CampaignBoardSnapshot Received { get; private set; }

        public static bool IsWaitingForMove { get; private set; }

        /// <summary>
        /// Why the host refused our last move, or empty.
        /// </summary>
        public static string MoveError { get; private set; } = string.Empty;

        /// <summary>
        /// The team that this player moves for, or -1 if they only watch. Client only.
        /// </summary>
        public static int OwnTeam => Received?.TeamOf(SteamUser.GetSteamID().m_SteamID) ?? -1;

        public static bool IsOurTurn => Received != null
            && Received.CanMove(OwnTeam)
            && LobbySystem.instance.GetLobbyData(CampaignBattle.LOBBYDATA_STATE) == CampaignBattle.LOBBYDATA_STATE_BOARD;

        private static bool IsHosting => LobbySystem.instance != null
            && LobbySystem.instance.InLobby
            && LobbySystem.instance.LobbyDataReady
            && LobbySystem.instance.IsLobbyOwner;

        /// <summary>
        /// The players who move for a team. The campaign AI has to play the enemy if there are none.
        /// </summary>
        public static List<ulong> GetPlayers(int team)
        {
            if (LobbySystem.instance.IsLobbyOwner)
                return IsHosting && board != null ? FindPlayers()[team] : new List<ulong>();
            return Received?.Players[team] ?? new List<ulong>();
        }

        /// <summary>
        /// Everyone who moves for a team, or a name for the AI if there is nobody.
        /// </summary>
        public static string GetPlayerNames(int team, string nobody)
        {
            var names = GetPlayers(team).Select(x => SteamFriends.GetFriendPersonaName(new CSteamID(x))).ToArray();
            return names.Length == 0 ? nobody : string.Join(", ", names);
        }

        #region Host

        /// <summary>
        /// The level of the board is gone or reloading. Everyone keeps seeing the last state of it.
        /// </summary>
        public static void Close()
        {
            board = null;
            published = null;
            publishedContent = null;
            publishedMessages = null;
            boardFailed = false;
            nextUpdate = 0f;
        }

        public static void UpdateHost()
        {
            if (boardFailed || !IsHosting || Time.unscaledTime < nextUpdate || !CampaignBattle.IsOnBoard())
                return;

            nextUpdate = Time.unscaledTime + HOST_INTERVAL;
            try
            {
                board ??= BoardGame.Current ?? (ICampaignBoard)CampaignLuaBoard.TryCreate();
                if (board == null)
                    return;

                board.Update();
                Publish();
                Announce();
            }
            catch (Exception e)
            {
                // Trying again would only fill the log. Without a board there is no commander, so the campaign AI plays.
                Plugin.logger.LogError($"Cannot share the campaign board: {e}");
                board = null;
                boardFailed = true;
            }
        }

        private static void Publish()
        {
            var state = board.Capture(out int turnTeam);
            if (state == null)
                return;

            var snapshot = new CampaignBoardSnapshot
            {
                Session = published?.Session ?? Guid.NewGuid().ToString("N"),
                TurnTeam = turnTeam,
                Players = FindPlayers(),
                Board = state,
            };

            // Compare without the version, which would always differ.
            string content = snapshot.Serialize();
            if (published != null && content == publishedContent)
                return;

            snapshot.Version = published == null ? 1 : published.Version + 1;

            var lobby = LobbySystem.instance;
            var chunks = LobbyBlob.Encode(snapshot.Id, snapshot.Serialize(), out string header);
            for (int i = 0; i < chunks.Count; i++)
                lobby.SetLobbyDataDedup(LOBBYDATA_BOARD_CHUNK + i, chunks[i]);
            lobby.SetLobbyDataDedup(LOBBYDATA_BOARD_HEADER, header);

            published = snapshot;
            publishedContent = content;
            publishedMessages = LobbyBlobMessages.Create(MESSAGE_DATA, header, chunks);
        }

        /// <summary>
        /// Steam doesn't tell us when lobby data gets lost, so everyone is told what they should have.
        /// </summary>
        private static void Announce()
        {
            if (published == null || Time.unscaledTime < nextAnnounce || LobbySystem.instance.GetLobbyMembers().Count < 2)
                return;
            nextAnnounce = Time.unscaledTime + ANNOUNCE_INTERVAL;
            ChatManager.instance.SendLobbyChat($"{MESSAGE_VERSION}{published.Session}:{published.Version}");
        }

        private static void SendBoard(CSteamID member)
        {
            // All of them get the same messages.
            if (!IsHosting || publishedMessages == null || Time.unscaledTime < nextSend)
                return;
            nextSend = Time.unscaledTime + SEND_INTERVAL;

            Plugin.logger.LogWarning($"{member} did not get version {published.Version} of the board from the lobby data. Sending it in {publishedMessages.Count} messages.");
            foreach (string message in publishedMessages)
                ChatManager.instance.SendLobbyChat(message);
        }

        /// <summary>
        /// Everyone moves for the side that they have chosen in the lobby. The host comes first.
        /// </summary>
        private static List<ulong>[] FindPlayers()
        {
            var lobby = LobbySystem.instance;
            var players = new[] { new List<ulong>(), new List<ulong>() };
            players[board.HostTeam].Add(lobby.OwnerID.m_SteamID);

            foreach (var member in lobby.GetLobbyMembers().OrderBy(x => x.m_SteamID))
            {
                if (member == lobby.OwnerID || lobby.GetLobbyMemberData(member, "loaded") != "yes")
                    continue;

                string side = lobby.GetLobbyMemberData(member, "team");
                int team = side == LobbySystem.HASH_LOBBYDATAM_TEAM_E ? 0 : side == LobbySystem.HASH_LOBBYDATAM_TEAM_R ? 1 : -1;
                if (team != -1 && (team != board.HostTeam || board.IsHostTeamShared))
                    players[team].Add(member.m_SteamID);
            }
            return players;
        }

        private static void OnMoveRequest(ulong sender, CampaignMoveRequest request)
        {
            if (!IsHosting)
                return;

            string error;
            if (board == null || !CampaignBattle.IsOnBoard())
                error = "The host is not on the board.";
            else
            {
                try
                {
                    // Judge the move by the board as it is now, which may not have been sent yet.
                    Publish();
                    error = request.Refuse(published, sender);
                    if (error == null)
                    {
                        error = board.TryMove(published.TeamOf(sender), request.Move);
                        Publish();
                    }
                }
                catch (Exception e)
                {
                    Plugin.logger.LogError($"Campaign move {request.Move} failed: {e}");
                    error = "The host could not make this move.";
                }
            }

            Plugin.logger.LogInfo($"Campaign move {request.Number} of {sender}: {error ?? "accepted"}");
            LobbySystem.instance.SetLobbyDataDedup(LOBBYDATA_MOVE_RESULT + sender, $"{request.Session}:{request.Number}:{error}");
        }

        #endregion

        #region Client

        public static void UpdateClient()
        {
            var lobby = LobbySystem.instance;

            string header = lobby.GetLobbyData(LOBBYDATA_BOARD_HEADER);
            if (header != receivedHeader && Receive(header, i => lobby.GetLobbyData(LOBBYDATA_BOARD_CHUNK + i)))
                receivedHeader = header;
            RequestMissing();

            if (!IsWaitingForMove)
                return;

            // Each player has their own place, so that answers to several of them don't get lost.
            string answer = $"{Received.Session}:{lastMoveNumber}:";
            string result = lobby.GetLobbyData(LOBBYDATA_MOVE_RESULT + SteamUser.GetSteamID().m_SteamID);
            if (result.StartsWith(answer, StringComparison.Ordinal))
            {
                IsWaitingForMove = false;
                MoveError = result.Substring(answer.Length);
            }
            else if (Time.unscaledTime > lastMoveTime + MOVE_TIMEOUT)
            {
                IsWaitingForMove = false;
                MoveError = "The host did not answer.";
            }
        }

        /// <returns>false while some of it is missing</returns>
        private static bool Receive(string header, Func<int, string> getChunk)
        {
            if (!LobbyBlob.TryDecode(header, getChunk, out string id, out string content))
                return false;

            var snapshot = CampaignBoardSnapshot.Deserialize(content);
            // The lobby data and the messages can overtake each other.
            if (snapshot.Id != id || oldSessions.Contains(snapshot.Session)
                || Received != null && Received.Session == snapshot.Session && Received.Version >= snapshot.Version)
                return true;

            if (Received == null || Received.Session != snapshot.Session)
            {
                // The host left the board, so nobody is going to answer.
                IsWaitingForMove = false;
                if (Received != null)
                    oldSessions.Add(Received.Session);
            }
            Received = snapshot;
            return true;
        }

        private static void RequestMissing()
        {
            bool isMissing = announcedSession != string.Empty && !oldSessions.Contains(announcedSession)
                && (Received == null || Received.Session != announcedSession || Received.Version < announcedVersion)
                && LobbySystem.instance.GetLobbyData(CampaignBattle.LOBBYDATA_STATE) == CampaignBattle.LOBBYDATA_STATE_BOARD;
            if (!isMissing)
            {
                missingSince = -1f;
                return;
            }
            // It may still be on its way.
            if (missingSince < 0f)
                missingSince = Time.unscaledTime;
            if (Time.unscaledTime < missingSince + REQUEST_DELAY)
                return;

            missingSince = Time.unscaledTime;
            Plugin.logger.LogWarning($"The board is out of date: version {(Received?.Session == announcedSession ? Received.Version : 0)} instead of {announcedVersion}. Asking the host for it.");
            ChatManager.instance.SendLobbyChat(MESSAGE_REQUEST);
        }

        private static void OnHostMessage(string message)
        {
            try
            {
                if (message.StartsWith(MESSAGE_DATA, StringComparison.Ordinal))
                {
                    receivedMessages.Add(message);
                    Receive(receivedMessages.Header, receivedMessages.GetChunk);
                    return;
                }
                string[] parts = message.Substring(MESSAGE_VERSION.Length).Split(':');
                if (parts.Length == 2 && int.TryParse(parts[1], out int version))
                {
                    announcedSession = parts[0];
                    announcedVersion = version;
                }
            }
            catch (Exception e)
            {
                Plugin.logger.LogError($"Cannot read the board from the host: {e}");
            }
        }

        /// <summary>
        /// Ask the host to make a move for our side.
        /// </summary>
        public static void SendMove(JSONNode move)
        {
            if (!IsOurTurn || IsWaitingForMove)
                return;

            var request = new CampaignMoveRequest
            {
                Session = Received.Session,
                Version = Received.Version,
                Number = ++lastMoveNumber,
                Move = move,
            };
            MoveError = string.Empty;
            IsWaitingForMove = true;
            lastMoveTime = Time.unscaledTime;
            ChatManager.instance.SendLobbyChat(request.Serialize());
        }

        #endregion

        /// <summary>
        /// Forget everything about the lobby we were in.
        /// </summary>
        public static void OnLeaveLobby()
        {
            Close();
            Received = null;
            receivedHeader = null;
            receivedMessages = new LobbyBlobMessages(MESSAGE_DATA);
            oldSessions.Clear();
            announcedSession = string.Empty;
            missingSince = -1f;
            IsWaitingForMove = false;
            MoveError = string.Empty;
        }

        /// <param name="sender">As reported by Steam, not by the message</param>
        /// <returns>true if this was not something to show in the chat</returns>
        public static bool OnLobbyMessage(CSteamID sender, string message)
        {
            if (message == MESSAGE_REQUEST)
            {
                SendBoard(sender);
                return true;
            }
            if (message.StartsWith(MESSAGE_VERSION, StringComparison.Ordinal) || message.StartsWith(MESSAGE_DATA, StringComparison.Ordinal))
            {
                if (!LobbySystem.instance.IsLobbyOwner && sender == LobbySystem.instance.OwnerID)
                    OnHostMessage(message);
                return true;
            }

            if (!message.StartsWith(CampaignMoveRequest.CHAT_PREFIX, StringComparison.Ordinal))
                return false;

            if (CampaignMoveRequest.TryParse(message, out var request))
                OnMoveRequest(sender.m_SteamID, request);
            return true;
        }
    }
}
