using System;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using Lua;
using MoonSharp.Interpreter;
using SimpleJSON;
using Steamworks;

namespace RavenM
{
    /// <summary>
    /// The Conquest board of the host. The game runs it in Ravenscript, so we add `CampaignBoard.lua` to its scripts.
    /// </summary>
    public class CampaignLuaBoard : ICampaignBoard
    {
        private static readonly string[] REQUIRED_SCRIPTS =
        {
            "LobbyManager", "EnemyAIManager", "EnemyLoadout", "UnitMoveHandler", "LobbyCanvas",
        };

        private readonly ScriptedBehaviour source;
        private readonly Script script;
        private readonly Table functions;

        // The player always is the blue team in Conquest.
        public int HostTeam => 0;


        private CampaignLuaBoard(ScriptedBehaviour source, Table environment)
        {
            this.source = source;
            script = environment.OwnerScript;

            environment.Set("RavenMHasCommander", DynValue.NewCallback(
                (context, args) => DynValue.NewBoolean(CampaignBoardSync.GetPlayers(CampaignBoardMap.ENEMY_TEAM).Count > 0)));
            environment.Set("RavenMCommanderName", DynValue.NewCallback(
                (context, args) => DynValue.NewString(CommanderName())));

            using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("RavenM.assets.CampaignBoard.lua");
            using var reader = new StreamReader(stream, Encoding.UTF8);
            string code = reader.ReadToEnd();

            Invoke(() => script.DoString(code, environment, "RavenM CampaignBoard"));
            functions = environment.Get("RavenMBoard").Table;
        }

        /// <summary>
        /// Returns null if the current level is not a Conquest board, or not one that we know.
        /// </summary>
        public static CampaignLuaBoard TryCreate()
        {
            var manager = UnityEngine.Object.FindObjectsOfType<ScriptedBehaviour>()
                .FirstOrDefault(x => x.source != null && x.source.name == "LobbyManager");
            if (manager == null)
                return null;

            // The script is loaded already. This only gets its environment.
            var environment = RavenscriptManager.engine.IncludeTextAsset(manager.source).environment;
            foreach (string name in REQUIRED_SCRIPTS)
            {
                if (environment.Get(name).Type != DataType.Table)
                {
                    Plugin.logger.LogError($"The campaign board has no \"{name}\" script. Friends cannot play the enemy.");
                    return null;
                }
            }
            return new CampaignLuaBoard(manager, environment);
        }

        public void Update()
        {
            Call("Update");
        }

        public JSONNode Capture(out int turnTeam)
        {
            turnTeam = -1;
            var result = Call("Capture");
            if (result.Type != DataType.Table)
                return null;

            var json = ToJson(result);
            turnTeam = json["turn"].AsInt;
            return json;
        }

        /// <summary>
        /// The host plays their own side in the campaign of the game, which only has room for one player.
        /// </summary>
        public bool IsHostTeamShared => false;

        public string TryMove(int team, JSONNode move)
        {
            var from = new Table(script);
            // Comes from another player. One more than allowed is enough to be refused.
            foreach (var unit in move["from"].AsArray?.Children.Take(4) ?? Enumerable.Empty<JSONNode>())
                from.Append(DynValue.NewNumber(unit.AsInt));

            var error = Call("TryMove", DynValue.NewString(move["type"].Value), DynValue.NewNumber(move["to"].AsInt), DynValue.NewTable(from));
            return error.IsNil() ? null : error.CastToString();
        }

        private DynValue Call(string name, params DynValue[] args)
        {
            return Invoke(() => script.Call(functions.Get(name), args));
        }

        /// <summary>
        /// Some of the game's functions need to know which script has called them.
        /// </summary>
        private DynValue Invoke(Func<DynValue> call)
        {
            var previous = ScriptedBehaviour.currentInvokingBuiltInMethodSource;
            ScriptedBehaviour.currentInvokingBuiltInMethodSource = source;
            try
            {
                return call();
            }
            catch (InterpreterException e)
            {
                throw new Exception(e.DecoratedMessage ?? e.Message, e);
            }
            finally
            {
                ScriptedBehaviour.currentInvokingBuiltInMethodSource = previous;
            }
        }

        private static string CommanderName()
        {
            // The turn log supports rich text.
            return CampaignBoardSync.GetPlayerNames(CampaignBoardMap.ENEMY_TEAM, string.Empty).Replace("<", "").Replace(">", "");
        }

        private static JSONNode ToJson(DynValue value)
        {
            switch (value.Type)
            {
                case DataType.Boolean:
                    return new JSONBool(value.Boolean);
                case DataType.Number:
                    return new JSONNumber(value.Number);
                case DataType.String:
                    return new JSONString(value.String);
                case DataType.Table:
                    break;
                default:
                    return JSONNull.CreateOrGet();
            }

            // An empty table is a list, as we only use objects with fixed fields.
            if (value.Table.Pairs.All(x => x.Key.Type == DataType.Number))
            {
                var list = new JSONArray();
                for (int i = 1; i <= value.Table.Length; i++)
                    list.Add(ToJson(value.Table.Get(i)));
                return list;
            }

            var json = new JSONObject();
            foreach (var pair in value.Table.Pairs)
                json[pair.Key.CastToString()] = ToJson(pair.Value);
            return json;
        }
    }
}
