using System;
using System.Collections.Generic;
using SimpleJSON;

namespace RavenM
{
    /// <summary>
    /// Everything a client needs to start the same campaign battle as the host.
    /// It is shared through the lobby data, because there is no match connection yet when a battle starts.
    /// </summary>
    public class CampaignBattlePacket
    {
        public string MatchId = string.Empty;

        /// <summary>
        /// Scene name for official maps, file name without its folder for custom maps.
        /// </summary>
        public string MapScene = string.Empty;
        public string MapName = string.Empty;
        public bool MapIsOfficial = true;
        public ulong MapWorkshopId;

        public string GameMode = string.Empty;
        public bool NightMode;
        public bool ConfigFlags;
        public bool PlayerHasAllWeapons;
        public int HostTeam;

        /// <summary>
        /// Game mode settings keyed by kind and id, such as `i:conquestArmies0`.
        /// The values are formatted with the invariant culture.
        /// </summary>
        public Dictionary<string, string> Configuration = new Dictionary<string, string>();

        /// <summary>
        /// One serialized `SerializedTeamInfo` for each team.
        /// </summary>
        public string[] Teams = new string[2] { string.Empty, string.Empty };

        /// <summary>
        /// Serialized `SerializedMutatorInfo` of every active mutator.
        /// </summary>
        public List<string> Mutators = new List<string>();

        /// <summary>
        /// Pack the battle into lobby values. The header has to be stored next to the chunks.
        /// </summary>
        public List<string> Encode(out string header)
        {
            var json = new JSONObject();
            json["id"] = MatchId;
            json["mapScene"] = MapScene;
            json["mapName"] = MapName;
            json["mapOfficial"] = MapIsOfficial;
            // JSON numbers are doubles, which cannot hold every workshop id.
            json["mapWorkshopId"] = MapWorkshopId.ToString();
            json["gameMode"] = GameMode;
            json["night"] = NightMode;
            json["flags"] = ConfigFlags;
            json["allWeapons"] = PlayerHasAllWeapons;
            json["hostTeam"] = HostTeam;

            var configuration = new JSONObject();
            foreach (var field in Configuration)
                configuration[field.Key] = new JSONString(field.Value);
            json["config"] = configuration;

            var teams = new JSONArray();
            foreach (var team in Teams)
                teams.Add(new JSONString(team));
            json["teams"] = teams;

            var mutators = new JSONArray();
            foreach (var mutator in Mutators)
                mutators.Add(new JSONString(mutator));
            json["mutators"] = mutators;

            return LobbyBlob.Encode(MatchId, json.ToString(), out header);
        }

        /// <summary>
        /// Returns false while the lobby data is incomplete, or still mixed with the previous battle.
        /// </summary>
        public static bool TryDecode(string header, Func<int, string> getChunk, out CampaignBattlePacket packet)
        {
            packet = null;

            if (!LobbyBlob.TryDecode(header, getChunk, out string id, out string content))
                return false;

            var json = JSON.Parse(content);

            var result = new CampaignBattlePacket
            {
                MatchId = json["id"].Value,
                MapScene = json["mapScene"].Value,
                MapName = json["mapName"].Value,
                MapIsOfficial = json["mapOfficial"].AsBool,
                MapWorkshopId = ulong.Parse(json["mapWorkshopId"].Value),
                GameMode = json["gameMode"].Value,
                NightMode = json["night"].AsBool,
                ConfigFlags = json["flags"].AsBool,
                PlayerHasAllWeapons = json["allWeapons"].AsBool,
                HostTeam = json["hostTeam"].AsInt,
            };

            foreach (KeyValuePair<string, JSONNode> field in json["config"].AsObject)
                result.Configuration[field.Key] = field.Value.Value;

            for (int i = 0; i < result.Teams.Length; i++)
                result.Teams[i] = json["teams"][i].Value;

            foreach (KeyValuePair<string, JSONNode> mutator in json["mutators"].AsArray)
                result.Mutators.Add(mutator.Value.Value);

            if (result.MatchId != id)
                return false;

            packet = result;
            return true;
        }
    }

    /// <summary>
    /// The same battle as lobby messages, for players who don't get it from the lobby data.
    /// </summary>
    public class CampaignBattleMessages
    {
        public const string REQUEST = "campaignBattleRequest:";
        public const string DATA_PREFIX = "campaignBattleData:";

        private string header;
        private readonly Dictionary<int, string> chunks = new Dictionary<int, string>();

        /// <summary>
        /// A chunk and its header fit into one message, which Steam limits to 4 KB.
        /// </summary>
        public static List<string> Create(string header, List<string> chunks)
        {
            var messages = new List<string>();
            for (int i = 0; i < chunks.Count; i++)
                messages.Add($"{DATA_PREFIX}{i}|{header}|{chunks[i]}");
            return messages;
        }

        /// <returns>the battle once all of its messages are there, or null</returns>
        public CampaignBattlePacket Add(string message)
        {
            string[] parts = message.Substring(DATA_PREFIX.Length).Split('|');
            if (parts.Length != 3 || !int.TryParse(parts[0], out int index))
                return null;

            if (parts[1] != header)
            {
                chunks.Clear();
                header = parts[1];
            }
            chunks[index] = parts[2];
            return CampaignBattlePacket.TryDecode(header, i => chunks.TryGetValue(i, out string chunk) ? chunk : null, out var packet) ? packet : null;
        }
    }
}
