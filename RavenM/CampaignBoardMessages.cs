using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SimpleJSON;

namespace RavenM
{
    /// <summary>
    /// A copy of the host's campaign board, as seen by everyone else.
    /// </summary>
    public class CampaignBoardSnapshot
    {
        /// <summary>
        /// Changes whenever the host opens the board, so that moves for an earlier visit are refused.
        /// </summary>
        public string Session = string.Empty;

        /// <summary>
        /// Goes up with every change of the board during a session.
        /// </summary>
        public int Version;

        /// <summary>
        /// Both sides can move at any time. The board then changes while a move is on its way.
        /// </summary>
        public const int BOTH_TEAMS = 2;

        /// <summary>
        /// The team that has to move, `BOTH_TEAMS`, or -1 if nobody can right now.
        /// </summary>
        public int TurnTeam = -1;

        /// <summary>
        /// The players who move for each team. Everyone else only watches.
        /// </summary>
        public List<ulong>[] Players = { new List<ulong>(), new List<ulong>() };

        /// <summary>
        /// The board itself. Only the board's own code knows what is in it.
        /// </summary>
        public JSONNode Board = new JSONObject();

        public string Id => $"{Session}-{Version}";

        /// <returns>the team that this player moves for, or -1</returns>
        public int TeamOf(ulong player) => Array.FindIndex(Players, x => x.Contains(player));

        public bool CanMove(int team) => team != -1 && (TurnTeam == team || TurnTeam == BOTH_TEAMS);

        public string Serialize()
        {
            var json = new JSONObject();
            json["session"] = Session;
            json["version"] = Version;
            json["turn"] = TurnTeam;
            // JSON numbers are doubles, which cannot hold every Steam id.
            json["blue"] = string.Join(",", Players[0].Select(x => x.ToString()).ToArray());
            json["red"] = string.Join(",", Players[1].Select(x => x.ToString()).ToArray());
            json["board"] = Board;
            return json.ToString();
        }

        private static List<ulong> ParsePlayers(string text) => text.Split(',').Where(x => x != string.Empty).Select(ulong.Parse).ToList();

        public static CampaignBoardSnapshot Deserialize(string text)
        {
            var json = JSON.Parse(text);
            return new CampaignBoardSnapshot
            {
                Session = json["session"].Value,
                Version = json["version"].AsInt,
                TurnTeam = json["turn"].AsInt,
                Players = new[] { ParsePlayers(json["blue"].Value), ParsePlayers(json["red"].Value) },
                Board = json["board"],
            };
        }
    }

    /// <summary>
    /// A move on the campaign board that a player asks the host to make.
    /// </summary>
    public class CampaignMoveRequest
    {
        public const string CHAT_PREFIX = "campaignMove:";

        /// <summary>
        /// Lobby messages are limited to 4 KB, including the terminator.
        /// </summary>
        public const int MAX_BYTES = 4000;

        public string Session = string.Empty;
        public int Version;

        /// <summary>
        /// Counts the requests of this player, so that the answer can be matched to it.
        /// </summary>
        public int Number;
        public JSONNode Move = new JSONObject();

        public string Serialize()
        {
            var json = new JSONObject();
            json["session"] = Session;
            json["version"] = Version;
            json["number"] = Number;
            json["move"] = Move;

            string text = CHAT_PREFIX + json.ToString();
            if (Encoding.UTF8.GetByteCount(text) > MAX_BYTES)
                throw new ArgumentException("The move is too large to send.");
            return text;
        }

        /// <summary>
        /// The text comes from another player, so it can be anything.
        /// </summary>
        public static bool TryParse(string text, out CampaignMoveRequest request)
        {
            request = null;
            if (text == null || !text.StartsWith(CHAT_PREFIX, StringComparison.Ordinal))
                return false;

            try
            {
                var json = JSON.Parse(text.Substring(CHAT_PREFIX.Length).TrimEnd('\0'));
                if (json == null || !json.IsObject || !json["move"].IsObject
                    || !json["version"].IsNumber || !json["number"].IsNumber)
                    return false;

                request = new CampaignMoveRequest
                {
                    Session = json["session"].Value,
                    Version = json["version"].AsInt,
                    Number = json["number"].AsInt,
                    Move = json["move"],
                };
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Can this player make this move on this board? Whether the move is legal is up to the board.
        /// </summary>
        /// <returns>why not, or null if they can</returns>
        public string Refuse(CampaignBoardSnapshot current, ulong sender)
        {
            if (current == null || Session != current.Session)
                return "The board has been closed.";
            int team = current.TeamOf(sender);
            if (team == -1)
                return "You are only watching.";
            if (!current.CanMove(team))
                return "It is not your turn.";
            if (current.TurnTeam != CampaignBoardSnapshot.BOTH_TEAMS && Version != current.Version)
                return "The board has changed, please try again.";
            return null;
        }
    }
}
