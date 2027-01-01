using System;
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
        /// The team that has to move, or -1 if nobody can right now.
        /// </summary>
        public int TurnTeam = -1;

        /// <summary>
        /// The player who moves for the team that is not the host's, or 0 if the campaign AI does.
        /// </summary>
        public ulong Commander;

        /// <summary>
        /// The board itself. Only the board's own code knows what is in it.
        /// </summary>
        public JSONNode Board = new JSONObject();

        public string Id => $"{Session}-{Version}";

        public string Serialize()
        {
            var json = new JSONObject();
            json["session"] = Session;
            json["version"] = Version;
            json["turn"] = TurnTeam;
            // JSON numbers are doubles, which cannot hold every Steam id.
            json["commander"] = Commander.ToString();
            json["board"] = Board;
            return json.ToString();
        }

        public static CampaignBoardSnapshot Deserialize(string text)
        {
            var json = JSON.Parse(text);
            return new CampaignBoardSnapshot
            {
                Session = json["session"].Value,
                Version = json["version"].AsInt,
                TurnTeam = json["turn"].AsInt,
                Commander = ulong.Parse(json["commander"].Value),
                Board = json["board"],
            };
        }
    }

    /// <summary>
    /// A move on the campaign board that the enemy player asks the host to make.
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
        public string Refuse(CampaignBoardSnapshot current, int hostTeam, ulong sender, bool isRealTime = false)
        {
            if (current == null || Session != current.Session)
                return "The board has been closed.";
            if (current.Commander == 0 || sender != current.Commander)
                return "Someone else is playing the enemy.";
            if (isRealTime)
                return null;
            if (current.TurnTeam != 1 - hostTeam)
                return "It is not your turn.";
            if (Version != current.Version)
                return "The board has changed, please try again.";
            return null;
        }
    }
}
