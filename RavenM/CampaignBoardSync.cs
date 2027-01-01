using System;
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
        /// Can both sides move at any time? The board then changes while a move is on its way.
        /// </summary>
        bool IsRealTime { get; }

        /// <summary>
        /// Called regularly while the host is on the board.
        /// </summary>
        void Update();

        /// <summary>
        /// The state everyone should see. Leave out anything that changes without a move, as each change is sent.
        /// </summary>
        /// <param name="turnTeam">The team that has to move, or -1 while nobody can, such as during an animation</param>
        /// <returns>null while the board is not ready</returns>
        JSONNode Capture(out int turnTeam);

        /// <summary>
        /// Check a move of the enemy player against the campaign's rules, and make it if it is legal.
        /// </summary>
        /// <returns>why it is not legal, or null if it was made</returns>
        string TryMove(JSONNode move);
    }

    /// <summary>
    /// Shows the host's campaign board to the lobby, and lets one enemy player move on it.
    /// The board goes through the lobby data, which only the host can write and which late joiners get too. Moves
    /// go through lobby messages. There is no match connection between battles.
    /// </summary>
    public static class CampaignBoardSync
    {
        private const string LOBBYDATA_BOARD_HEADER = "campaignBoard";
        private const string LOBBYDATA_BOARD_CHUNK = "campaignBoard_";
        private const string LOBBYDATA_MOVE_RESULT = "campaignMoveResult";
        private const float HOST_INTERVAL = 0.5f;

        // Host
        private static ICampaignBoard board;
        private static CampaignBoardSnapshot published;
        private static string publishedContent;
        private static float nextUpdate;
        private static bool boardFailed;

        // Client
        private static string receivedHeader;
        private static int lastMoveNumber;

        /// <summary>
        /// The latest board from the host, or null if there is none yet. Client only.
        /// </summary>
        public static CampaignBoardSnapshot Received { get; private set; }

        public static bool IsWaitingForMove { get; private set; }

        /// <summary>
        /// Why the host refused our last move, or empty.
        /// </summary>
        public static string MoveError { get; private set; } = string.Empty;

        public static bool IsOurTurn => Received != null
            && Received.Commander == SteamUser.GetSteamID().m_SteamID
            && Received.TurnTeam == CampaignBoardMap.ENEMY_TEAM
            && LobbySystem.instance.GetLobbyData(CampaignBattle.LOBBYDATA_STATE) == CampaignBattle.LOBBYDATA_STATE_BOARD;

        private static bool IsHosting => LobbySystem.instance != null
            && LobbySystem.instance.InLobby
            && LobbySystem.instance.LobbyDataReady
            && LobbySystem.instance.IsLobbyOwner;

        /// <summary>
        /// The player who takes the turns of the campaign's enemy, or 0 if the campaign AI has to. Host only.
        /// </summary>
        public static ulong CurrentCommander => IsHosting && board != null ? FindCommander() : 0;

        #region Host

        /// <summary>
        /// The level of the board is gone or reloading. Everyone keeps seeing the last state of it.
        /// </summary>
        public static void Close()
        {
            board = null;
            published = null;
            publishedContent = null;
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
                Commander = FindCommander(),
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
        }

        /// <summary>
        /// One player moves for the enemy. They keep doing so until they leave or change sides.
        /// </summary>
        private static ulong FindCommander()
        {
            var lobby = LobbySystem.instance;
            string enemyTeam = board.HostTeam == 1 ? LobbySystem.HASH_LOBBYDATAM_TEAM_E : LobbySystem.HASH_LOBBYDATAM_TEAM_R;
            ulong first = 0;

            foreach (var member in lobby.GetLobbyMembers())
            {
                if (member == lobby.OwnerID
                    || lobby.GetLobbyMemberData(member, "loaded") != "yes"
                    || lobby.GetLobbyMemberData(member, "team") != enemyTeam)
                    continue;

                if (published != null && published.Commander == member.m_SteamID)
                    return member.m_SteamID;
                if (first == 0)
                    first = member.m_SteamID;
            }
            return first;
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
                    error = request.Refuse(published, board.HostTeam, sender, board.IsRealTime);
                    if (error == null)
                    {
                        error = board.TryMove(request.Move);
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
            LobbySystem.instance.SetLobbyDataDedup(LOBBYDATA_MOVE_RESULT, $"{sender}:{request.Session}:{request.Number}:{error}");
        }

        #endregion

        #region Client

        public static void UpdateClient()
        {
            var lobby = LobbySystem.instance;

            string header = lobby.GetLobbyData(LOBBYDATA_BOARD_HEADER);
            if (header != receivedHeader
                && LobbyBlob.TryDecode(header, i => lobby.GetLobbyData(LOBBYDATA_BOARD_CHUNK + i), out string id, out string content))
            {
                receivedHeader = header;
                var snapshot = CampaignBoardSnapshot.Deserialize(content);
                if (snapshot.Id == id)
                {
                    // The host left the board, so nobody is going to answer.
                    if (Received == null || Received.Session != snapshot.Session)
                        IsWaitingForMove = false;
                    Received = snapshot;
                }
            }

            if (!IsWaitingForMove)
                return;

            string answer = $"{SteamUser.GetSteamID().m_SteamID}:{Received.Session}:{lastMoveNumber}:";
            string result = lobby.GetLobbyData(LOBBYDATA_MOVE_RESULT);
            if (result.StartsWith(answer, StringComparison.Ordinal))
            {
                IsWaitingForMove = false;
                MoveError = result.Substring(answer.Length);
            }
        }

        /// <summary>
        /// Ask the host to make a move for the enemy.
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
            IsWaitingForMove = false;
            MoveError = string.Empty;
        }

        /// <param name="sender">As reported by Steam, not by the message</param>
        /// <returns>true if this was a move and not something to show in the chat</returns>
        public static bool OnLobbyMessage(CSteamID sender, string message)
        {
            if (!message.StartsWith(CampaignMoveRequest.CHAT_PREFIX, StringComparison.Ordinal))
                return false;

            if (CampaignMoveRequest.TryParse(message, out var request))
                OnMoveRequest(sender.m_SteamID, request);
            return true;
        }
    }
}
