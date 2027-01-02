using System;
using System.Collections.Generic;
using System.Linq;
using SimpleJSON;

namespace RavenM.Strategy
{
    public partial class StrategyState
    {
        public static bool IsStrategy(JSONNode json) => json != null && json["kind"].Value == KIND;

        public static int ToFixed(float value) => (int)Math.Round(value * 10000f);
        public static float FromFixed(int value) => value / 10000f;

        /// <summary>
        /// Places are sent with a limited precision, so the host uses the same one.
        /// </summary>
        private static BoardPoint Round(BoardPoint point) => new BoardPoint(FromFixed(ToFixed(point.X)), FromFixed(ToFixed(point.Y)));

        // Seconds and progress, in hundredths.
        private static int ToHundredths(float value) => value <= 0f ? 0 : Math.Max(1, (int)Math.Round(value * 100f));

        private static JSONArray ToJson(IEnumerable<int> values)
        {
            var array = new JSONArray();
            foreach (int value in values)
                array.Add(value);
            return array;
        }

        private static JSONArray ToJson(IEnumerable<string> values)
        {
            var array = new JSONArray();
            foreach (string value in values)
                array.Add(new JSONString(value));
            return array;
        }

        private static JSONArray ToJson(params BoardPoint[] points) => ToJson(points.SelectMany(x => new[] { ToFixed(x.X), ToFixed(x.Y) }));

        private static int[] ToInts(JSONNode array) => array.Children.Select(x => x.AsInt).ToArray();

        private static List<BoardPoint> ToPoints(JSONNode array)
        {
            var values = ToInts(array);
            return Enumerable.Range(0, values.Length / 2).Select(i => new BoardPoint(FromFixed(values[i * 2]), FromFixed(values[i * 2 + 1]))).ToList();
        }

        /// <param name="isPublic">Everyone in the lobby can read it, so leave out what is still secret.</param>
        public JSONNode ToJson(bool isPublic)
        {
            var json = new JSONObject();
            json["kind"] = KIND;
            json["time"] = ToHundredths(Time);
            json["speed"] = Speed;
            json["started"] = IsStarted;
            json["money"] = ToJson(Money.Select(x => (int)Math.Round(x * 10f)));
            json["picked"] = ToJson(HasPicked.Select(x => x ? 1 : 0));
            if (!isPublic || IsStarted)
                json["picks"] = ToJson(Picks);
            json["winner"] = Winner;
            json["surrender"] = IsSurrender;
            json["log"] = ToJson(Log);
            json["workshop"] = UseWorkshopMaps;
            json["fog"] = HasFog;
            if (IsStarted)
            {
                json["land"] = LandToText();
                json["cells"] = Grid.Count;
            }
            json["recent"] = ToJson(RecentMaps);
            json["nextUnit"] = nextUnit;
            json["nextDesign"] = nextDesign;

            var cities = new JSONArray();
            foreach (var city in Cities)
            {
                var item = new JSONObject();
                item["id"] = city.Id;
                item["owner"] = city.Owner;
                if (city.Capturer != -1)
                {
                    item["capturer"] = city.Capturer;
                    item["capture"] = ToHundredths(city.Capture);
                }
                if (city.Unrest > 0f)
                    item["unrest"] = ToHundredths(city.Unrest);
                if (city.Builds.Count > 0)
                {
                    item["builds"] = ToJson(city.Builds.SelectMany(x => new[] { x.Design, ToHundredths(x.Left) }));
                    item["prices"] = ToJson(city.Builds.Select(x => x.Price));
                }
                cities.Add(item);
            }
            json["cities"] = cities;

            var designs = new JSONArray();
            foreach (var design in Designs)
            {
                var item = design.Value.ToJson();
                item["id"] = design.Key;
                designs.Add(item);
            }
            json["designs"] = designs;

            var units = new JSONArray();
            foreach (var unit in Units)
            {
                var item = new JSONObject();
                item["id"] = unit.Id;
                item["team"] = unit.Team;
                item["design"] = unit.Design;
                if (unit.Name != string.Empty)
                    item["name"] = new JSONString(unit.Name);
                item["men"] = ToJson(unit.Soldiers);
                item["cars"] = ToJson(unit.Vehicles);
                item["at"] = ToJson(unit.Position);
                if (unit.Path.Count > 0)
                    item["path"] = ToJson(unit.Path.ToArray());
                if (unit.Target != -1)
                    item["target"] = unit.Target;
                if (unit.Carrier != -1)
                    item["carrier"] = unit.Carrier;
                if (unit.Group != -1)
                    item["group"] = unit.Group;
                if (unit.HoldsFront)
                    item["front"] = true;
                if (unit.Boarding != -1)
                    item["boarding"] = unit.Boarding;
                if (unit.Goal != null)
                    item["goal"] = ToJson(unit.Goal.Value);
                if (unit.Landing != null)
                    item["landing"] = ToJson(unit.Landing.Value);
                if (unit.IsWaiting)
                    item["waiting"] = true;
                if (unit.IsManual)
                    item["manual"] = true;
                if (unit.IsConquering)
                    item["conquer"] = true;
                if (unit.IsGuard)
                    item["guard"] = unit.Guarded;
                if (unit.Supply < 0.9995f)
                    item["supply"] = (int)Math.Round(unit.Supply * 1000f);
                if (unit.IsGrounded)
                    item["grounded"] = true;
                if (unit.Retreat > 0f)
                    item["retreat"] = ToHundredths(unit.Retreat);
                if (unit.Repair > 0f)
                {
                    item["repair"] = ToHundredths(unit.Repair);
                    item["repairPrice"] = unit.RepairPrice;
                }
                units.Add(item);
            }
            json["units"] = units;

            if (Battle != null)
            {
                var battle = new JSONObject();
                battle["attacker"] = Battle.Attacker;
                battle["at"] = ToJson(Battle.Position);
                battle["city"] = Battle.City;
                battle["place"] = Battle.Place;
                battle["key"] = Battle.MapKey;
                battle["ships"] = Battle.HasShips;
                battle["night"] = Battle.IsNight;
                battle["blue"] = ToJson(Battle.Units[0]);
                battle["red"] = ToJson(Battle.Units[1]);
                battle["map"] = Battle.MapId;
                battle["mapName"] = Battle.MapName;
                if (Battle.IsResolving)
                {
                    battle["seed"] = Battle.Seed;
                    battle["ready"] = ToJson(Battle.Ready);
                }
                json["battle"] = battle;
            }
            return json;
        }

        /// <summary>
        /// Throws an exception if this is not a valid board.
        /// </summary>
        public static StrategyState FromJson(JSONNode json)
        {
            if (!IsStrategy(json))
                throw new FormatException("This is not a strategy board.");

            var state = Create();
            state.Time = json["time"].AsInt / 100f;
            state.Speed = json["speed"].AsFloat;
            state.IsStarted = json["started"].AsBool;
            state.Money = ToInts(json["money"]).Select(x => x / 10f).ToArray();
            state.HasPicked = ToInts(json["picked"]).Select(x => x == 1).ToArray();
            if (json.HasKey("picks"))
                state.Picks = ToInts(json["picks"]);
            state.Winner = json["winner"].AsInt;
            state.IsSurrender = json["surrender"].AsBool;
            state.Log = json["log"].Children.Select(x => x.Value).ToList();
            state.UseWorkshopMaps = json["workshop"].AsBool;
            state.HasFog = json["fog"].AsBool;
            state.RecentMaps = json["recent"].Children.Select(x => x.Value).ToList();
            state.nextUnit = json["nextUnit"].AsInt;
            state.nextDesign = json["nextDesign"].AsInt;

            foreach (var item in json["cities"].Children)
            {
                var city = state.Cities.Find(x => x.Id == item["id"].Value) ?? throw new FormatException("This strategy board has an unknown city.");
                city.Owner = item["owner"].AsInt;
                city.Capturer = item.HasKey("capturer") ? item["capturer"].AsInt : -1;
                city.Capture = item["capture"].AsInt / 100f;
                city.Unrest = item["unrest"].AsInt / 100f;
                var builds = ToInts(item["builds"]);
                var prices = ToInts(item["prices"]);
                for (int i = 0; i + 1 < builds.Length; i += 2)
                    city.Builds.Add(new StrategyBuild { Design = builds[i], Left = builds[i + 1] / 100f, Price = i / 2 < prices.Length ? prices[i / 2] : 0 });
            }
            foreach (var item in json["designs"].Children)
                state.Designs[item["id"].AsInt] = DivisionDesign.FromJson(item);

            foreach (var item in json["units"].Children)
            {
                int Id(string key) => item.HasKey(key) ? item[key].AsInt : -1;
                BoardPoint? Point(string key) => item.HasKey(key) ? ToPoints(item[key])[0] : (BoardPoint?)null;
                state.Units.Add(new StrategyUnit
                {
                    Id = item["id"].AsInt,
                    Team = item["team"].AsInt,
                    Design = item["design"].AsInt,
                    Name = item["name"].Value ?? string.Empty,
                    Soldiers = ToInts(item["men"]),
                    Vehicles = ToInts(item["cars"]),
                    Position = ToPoints(item["at"])[0],
                    Path = item.HasKey("path") ? ToPoints(item["path"]) : new List<BoardPoint>(),
                    Target = Id("target"),
                    Carrier = Id("carrier"),
                    Group = Id("group"),
                    HoldsFront = item["front"].AsBool,
                    Boarding = Id("boarding"),
                    Goal = Point("goal"),
                    Landing = Point("landing"),
                    IsWaiting = item["waiting"].AsBool && item.HasKey("goal"),
                    IsManual = item["manual"].AsBool,
                    IsConquering = item["conquer"].AsBool,
                    IsGuard = item.HasKey("guard"),
                    Guarded = Id("guard"),
                    Supply = item.HasKey("supply") ? item["supply"].AsInt / 1000f : 1f,
                    IsGrounded = item["grounded"].AsBool,
                    Retreat = item["retreat"].AsInt / 100f,
                    Repair = item["repair"].AsInt / 100f,
                    RepairPrice = item["repairPrice"].AsInt,
                });
            }

            if (json.HasKey("battle"))
            {
                var battle = json["battle"];
                state.Battle = new StrategyBattle
                {
                    Attacker = battle["attacker"].AsInt,
                    Position = ToPoints(battle["at"])[0],
                    City = battle["city"].AsInt,
                    Place = battle["place"].Value,
                    MapKey = battle["key"].Value,
                    HasShips = battle["ships"].AsBool,
                    IsNight = battle["night"].AsBool,
                    Units = new[] { ToInts(battle["blue"]).ToList(), ToInts(battle["red"]).ToList() },
                    MapId = battle["map"].Value,
                    MapName = battle["mapName"].Value,
                };
            }

            bool isValid = state.Money.Length == 2 && state.HasPicked.Length == 2 && state.Picks.Length == 2
                && state.Cities.All(x => x.Owner >= -1 && x.Owner <= 1 && x.Builds.All(b => state.Designs.ContainsKey(b.Design)))
                && state.Units.All(x => (x.Team == 0 || x.Team == 1) && state.Designs.TryGetValue(x.Design, out var design)
                    && design.Soldiers.Count == x.Soldiers.Length && design.Vehicles.Count == x.Vehicles.Length
                    && (x.Carrier == -1 || state.GetUnit(x.Carrier) != null))
                && (state.Battle == null || state.Battle.Units.All(x => x.Count > 0 && x.All(id => state.GetUnit(id) != null)));
            if (!isValid)
                throw new FormatException("This strategy board is damaged.");
            if (state.Battle != null && json["battle"].HasKey("seed"))
            {
                var ready = ToInts(json["battle"]["ready"]);
                var groups = state.Battle.Units.SelectMany(x => x).Select(state.GetUnit).SelectMany(x => x.Soldiers.Concat(x.Vehicles)).ToList();
                if (ready.Length != groups.Count || ready.Where((x, i) => x < 0 || x > groups[i]).Any())
                    throw new FormatException("The battle of this strategy board is damaged.");
                state.Battle.Seed = json["battle"]["seed"].AsInt;
                state.Battle.Ready = ready;
            }
            // Older games were saved with a coarser grid.
            if (json.HasKey("land") && json["cells"].AsInt == Grid.Count)
                state.LandFromText(json["land"].Value);
            else if (state.IsStarted)
                state.StartLand();
            return state;
        }
    }
}
