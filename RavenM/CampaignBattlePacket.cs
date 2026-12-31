using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;
using SimpleJSON;

namespace RavenM
{
    /// <summary>
    /// Everything a client needs to start the same campaign battle as the host.
    /// It is shared through the lobby data, because there is no match connection yet when a battle starts.
    /// </summary>
    public class CampaignBattlePacket
    {
        /// <summary>
        /// Steam refuses lobby values over 8192 bytes. Stay well below that.
        /// </summary>
        public const int MAX_CHUNK_LENGTH = 4000;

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

            using var output = new MemoryStream();
            using (var deflate = new DeflateStream(output, CompressionLevel.Optimal, true))
            {
                byte[] raw = Encoding.UTF8.GetBytes(json.ToString());
                deflate.Write(raw, 0, raw.Length);
            }
            string text = Convert.ToBase64String(output.ToArray());

            var chunks = new List<string>();
            for (int i = 0; i < text.Length; i += MAX_CHUNK_LENGTH)
                chunks.Add(text.Substring(i, Math.Min(MAX_CHUNK_LENGTH, text.Length - i)));

            header = $"{MatchId}:{chunks.Count}:{Checksum(text)}";
            return chunks;
        }

        /// <summary>
        /// Returns false while the lobby data is incomplete, or still mixed with the previous battle.
        /// </summary>
        public static bool TryDecode(string header, Func<int, string> getChunk, out CampaignBattlePacket packet)
        {
            packet = null;

            string[] headerParts = (header ?? string.Empty).Split(':');
            if (headerParts.Length != 3 || !int.TryParse(headerParts[1], out int chunkCount) || chunkCount <= 0)
                return false;

            var builder = new StringBuilder();
            for (int i = 0; i < chunkCount; i++)
            {
                string chunk = getChunk(i);
                if (string.IsNullOrEmpty(chunk))
                    return false;
                builder.Append(chunk);
            }

            string text = builder.ToString();
            if (Checksum(text) != headerParts[2])
                return false;

            using var input = new MemoryStream(Convert.FromBase64String(text));
            using var deflate = new DeflateStream(input, CompressionMode.Decompress);
            using var reader = new StreamReader(deflate, Encoding.UTF8);
            var json = JSON.Parse(reader.ReadToEnd());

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

            if (result.MatchId != headerParts[0])
                return false;

            packet = result;
            return true;
        }

        /// <summary>
        /// FNV-1a. `string.GetHashCode()` is not guaranteed to match between players.
        /// </summary>
        private static string Checksum(string text)
        {
            uint hash = 2166136261;
            unchecked
            {
                foreach (char c in text)
                    hash = (hash ^ c) * 16777619;
            }
            return hash.ToString("x8");
        }
    }
}
