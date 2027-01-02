using System;
using System.Collections.Generic;
using System.Linq;
using RavenM.Conquest;
using RavenM.Strategy;
using UnityEngine;

namespace RavenM.UI
{
    /// <summary>
    /// What the strategy screen shows and does. Has no part in how the game is synced, so that it can also be drawn
    /// outside of the game.
    /// </summary>
    public class StrategyModel
    {
        /// <summary>
        /// The running game, or null in the setup.
        /// </summary>
        public StrategyState State;
        public bool IsHost;
        public bool HasSave;
        public bool UseWorkshopMaps;
        public bool UseFog = true;

        /// <summary>
        /// The team that this player commands, or -1 if they only watch.
        /// </summary>
        public int Team = -1;

        /// <summary>
        /// The city that this player has chosen for the start, or -1. Nobody else sees it before the start.
        /// </summary>
        public int OwnPick = -1;
        public string Error = string.Empty;
        public string[] Players = { string.Empty, string.Empty };
        public bool CanUseKeys;

        public Arsenal Arsenal = new Arsenal();
        public List<DivisionDesign> Designs = new List<DivisionDesign>();
        public List<DivisionDesign> OwnDesigns = new List<DivisionDesign>();

        public Action Hide, Leave, StartGame, ContinueGame, OpenSetup;
        public Action Fight, Spectate, AutoResolve, SkipResolving, ChangeMap, Surrender;
        public readonly SavesModel Saves = new SavesModel();
        public Action<int> Pick, CancelBuild;
        public Action<float> SetSpeed;
        public Action<int, DivisionDesign> Build;
        public Action<List<int>, BoardPoint, int> Move;
        public Action<List<int>, List<BoardPoint>> MoveToLine;
        public Action<List<int>> Stop, Repair, Disband, HoldFront, Conquer, GuardConvoys;
        public Action<int, string> Rename;
        public Action<List<int>, bool> SetAirSupport, SetAutomatic;

        /// <summary>
        /// Keep a design, in place of the one with the second name. Returns why it is not possible, or null.
        /// </summary>
        public Func<DivisionDesign, string, string> SaveDesign;
        public Func<string, string> DeleteDesign;

        // The pictures of the game, or null where there is none.
        public Func<WeaponKind, Picture> GetWeaponPicture = x => null;
        public Func<VehicleKind, Picture> GetVehiclePicture = x => null;
        public Func<Picture> GetSoldierPicture = () => null;
        public Action RefreshPictures = () => { };

        /// <summary>
        /// The team that only sees what is close to it, or -1 if everything is shown.
        /// </summary>
        public int FogTeam => State != null && State.HasFog && State.IsStarted && State.Winner == -1 ? Team : -1;
        public bool CanSee(StrategyUnit unit) => FogTeam == -1 || State.CanSee(FogTeam, unit);

        public bool CanCommand => State != null && Team != -1 && State.IsStarted && State.Winner == -1 && State.Battle == null;
    }

    /// <summary>
    /// Draws the map of the real-time strategy mode, and turns clicks on it into orders.
    /// </summary>
    public class StrategyView
    {
        private const float SIDEBAR_WIDTH = 460f;
        private const float TOP = 84f;
        private const float MAX_ZOOM = 14f;
        private const float COUNTER_WIDTH = 46f;
        private const float COUNTER_HEIGHT = 34f;
        private const float DRAG_DISTANCE = 6f;

        private static readonly Color BACKGROUND = new Color(0.07f, 0.1f, 0.13f, 1f);
        private static readonly Color SIDEBAR = new Color(0.045f, 0.055f, 0.065f, 1f);
        private static readonly Color ATTACK = new Color(1f, 0.45f, 0.2f);
        private static readonly Color START_BUTTON = new Color(0.12f, 0.35f, 0.14f);
        private static readonly Color[] COUNTERS = { new Color(0.1f, 0.25f, 0.62f), new Color(0.6f, 0.13f, 0.11f) };
        private static readonly string[] TEAMS = { "BLUE", "RED" };

        /// <summary>
        /// Units of one team that are too close together to draw each of them.
        /// </summary>
        private class Stack
        {
            public Vector2 Position;
            public List<StrategyUnit> Units = new List<StrategyUnit>();
            public Rect Area => new Rect(Position.x - COUNTER_WIDTH / 2f, Position.y - COUNTER_HEIGHT - 8f, COUNTER_WIDTH, COUNTER_HEIGHT);
        }

        public readonly DesignerView Designer = new DesignerView();
        public readonly SavesView Saves = new SavesView();
        private readonly BattleView battleView = new BattleView();
        private ControlMap earth;
        private BoardShade shade;

        private readonly HashSet<int> selected = new HashSet<int>();
        private int selectedCity = -1;
        // Divisions of the other side that the player looks at. They can't get any orders.
        private readonly HashSet<int> inspected = new HashSet<int>();
        private bool isHelpOpen;
        // What was selected when the help was opened. Something else closes it.
        private int helpSelection;
        private bool confirmLeave;
        private bool confirmSurrender;
        // The divisions that the player was asked about, as nothing brings them back.
        private readonly HashSet<int> confirmDisband = new HashSet<int>();
        private Vector2 designScroll;

        // The division that gets a new name, or -1.
        private int renamed = -1;
        private string newName = string.Empty;

        // The map: what is in the middle, and how much larger it is than the whole Earth.
        private float zoom = 1f;
        private Vector2 center = new Vector2(EarthBoard.WIDTH / 2f, 0.5f);
        private Rect map;
        private float scale = 1f;

        // The cities whose names are shown, and where.
        private readonly Dictionary<int, Rect> named = new Dictionary<int, Rect>();

        // Which mouse button is held on the map, or -1.
        private int heldButton = -1;
        private Vector2 heldFrom;
        private Vector2 heldCenter;
        private bool isDragging;

        // The line along which the selected divisions are going to spread out, while it is drawn.
        private bool isDrawingLine;
        private readonly List<BoardPoint> line = new List<BoardPoint>();

        private static Color TeamColor(int team) => team == 0 ? MenuGui.BLUE : team == 1 ? MenuGui.RED : MenuGui.DIM;

        public void Reset()
        {
            selected.Clear();
            inspected.Clear();
            selectedCity = -1;
            confirmLeave = confirmSurrender = isHelpOpen = false;
            renamed = -1;
            heldButton = -1;
            isDrawingLine = false;
            line.Clear();
            Designer.Close();
            Saves.Close();
        }

        /// <summary>
        /// Look at a place, such as the start of this player.
        /// </summary>
        public void LookAt(BoardPoint point, float newZoom)
        {
            zoom = newZoom;
            center = new Vector2(point.X, point.Y);
        }

        public void SelectUnits(IEnumerable<int> ids)
        {
            selected.Clear();
            selected.UnionWith(ids);
            selectedCity = -1;
        }

        public void SelectCity(int city)
        {
            selected.Clear();
            selectedCity = city;
            confirmSurrender = false;
        }

        public void Draw(StrategyModel model)
        {
            MenuGui.Fill(new Rect(0f, 0f, MenuGui.Width, MenuGui.Height), BACKGROUND);
            if (Designer.IsOpen)
            {
                Designer.Draw(model);
                return;
            }
            if (Saves.IsOpen)
            {
                Saves.Draw();
                return;
            }

            var state = model.State;
            if (selected.Count != 1 || !selected.Contains(renamed))
                renamed = -1;
            selected.RemoveWhere(x => state?.GetUnit(x) == null || state.GetUnit(x).Team != model.Team);
            // Only as long as they can be seen.
            inspected.RemoveWhere(x => selected.Count > 0 || selectedCity != -1 || state?.GetUnit(x) == null || state.GetUnit(x).IsAboard || !model.CanSee(state.GetUnit(x)));

            // Leaves some space below for the chat.
            map = new Rect(24f, TOP, MenuGui.Width - SIDEBAR_WIDTH - 48f, MenuGui.Height - TOP - 190f);
            bool hasDialog = state != null && (state.Winner != -1 || state.Battle != null);
            bool wasEnabled = GUI.enabled;
            // The map must not react to clicks on a message in front of it.
            GUI.enabled = wasEnabled && !hasDialog;
            DrawMap(model);
            GUI.enabled = wasEnabled;

            DrawTop(model);
            var sidebar = new Rect(MenuGui.Width - SIDEBAR_WIDTH, 0f, SIDEBAR_WIDTH, MenuGui.Height);
            MenuGui.Fill(sidebar, SIDEBAR);
            if (state == null)
                DrawSetup(model, sidebar);
            else
                DrawSidebar(model, sidebar);

            if (state != null && state.Winner != -1)
                DrawWinner(model);
            else if (state?.Battle != null)
                DrawBattle(model);
        }

        #region Map

        private Vector2 ToScreen(BoardPoint point)
        {
            // The Earth is round, so there is always a shorter way from the middle of the map.
            return new Vector2(map.center.x + BoardPoint.DeltaX(center.x, point.X) * scale, map.center.y + (point.Y - center.y) * scale);
        }

        /// <summary>
        /// May be over the edge of the board, where it goes on from the other side.
        /// </summary>
        private BoardPoint ToBoard(Vector2 position)
        {
            return new BoardPoint((position.x - map.center.x) / scale + center.x, (position.y - map.center.y) / scale + center.y);
        }

        private static Vector2 MousePosition => Event.current.mousePosition / MenuGui.Scale;

        private static Rect Expand(Rect rect, float amount)
        {
            return new Rect(rect.x - amount, rect.y - amount, rect.width + amount * 2f, rect.height + amount * 2f);
        }

        private void UpdateCamera()
        {
            zoom = Mathf.Clamp(zoom, 1f, MAX_ZOOM);
            scale = Mathf.Min(map.width / EarthBoard.WIDTH, map.height) * zoom;
            // It goes around the Earth, but not over the poles. If there is room to spare there, it is centered.
            float height = map.height / scale / 2f;
            center.x = Mathf.Repeat(center.x, EarthBoard.WIDTH);
            center.y = height * 2f >= 1f ? 0.5f : Mathf.Clamp(center.y, height, 1f - height);
        }

        private void DrawMap(StrategyModel model)
        {
            var state = model.State;
            // There is one repaint in each frame.
            if (Event.current.type == EventType.Repaint && Input.mouseScrollDelta.y != 0f && MenuGui.IsHovered(map))
            {
                var place = ToBoard(MousePosition);
                zoom = Mathf.Clamp(zoom * Mathf.Pow(1.2f, Input.mouseScrollDelta.y), 1f, MAX_ZOOM);
                UpdateCamera();
                // Keep what is under the mouse where it is.
                var moved = ToBoard(MousePosition);
                center += new Vector2(place.X - moved.X, place.Y - moved.Y);
            }
            UpdateCamera();

            var stacks = state != null ? CreateStacks(model) : new List<Stack>();
            if (Event.current.type == EventType.Repaint)
            {
                DrawEarth(model);
                if (state != null)
                {
                    if (state.IsStarted)
                    {
                        DrawRoutes(model);
                        DrawAirRange(state);
                    }
                    foreach (var spot in StrategyState.Spots)
                        DrawSpot(state, spot);
                    ChooseNames(model);
                    for (int i = 0; i < state.Cities.Count; i++)
                        DrawCity(model, i);
                    foreach (var name in named)
                        Shadowed(new Rect(name.Value.center.x - 100f, name.Value.y, 200f, 22f), state.Cities[name.Key].Name, 17);
                    foreach (var stack in stacks)
                        DrawStack(model, stack);
                    if (state.Battle != null)
                        DrawBattlePlace(state.Battle);
                    if (line.Count > 0)
                        DrawLine(model);
                    else if (isDragging && heldButton == 0)
                        Outline(DragArea(), 2f, Color.white);
                    DrawHint(model, stacks);
                }
                // Cover what reaches over the edges.
                MenuGui.Fill(new Rect(0f, 0f, MenuGui.Width, map.y), BACKGROUND);
                MenuGui.Fill(new Rect(0f, map.yMax, MenuGui.Width, MenuGui.Height - map.yMax), BACKGROUND);
                MenuGui.Fill(new Rect(0f, 0f, map.x, MenuGui.Height), BACKGROUND);
                MenuGui.Fill(new Rect(map.xMax, 0f, MenuGui.Width - map.xMax, MenuGui.Height), BACKGROUND);
            }
            if (state != null)
                HandleMouse(model, stacks);
        }

        private void DrawEarth(StrategyModel model)
        {
            var state = model.State;
            // It also knows what this side can see.
            var shadow = state != null && state.IsStarted ? (shade ??= new BoardShade()).GetTexture(state, model.FogTeam) : null;
            var control = (earth ??= new ControlMap()).GetTexture(state, model.FogTeam, x => shade.IsSeen(x));
            // Never more than once around.
            float left = Mathf.Max(center.x - EarthBoard.WIDTH / 2f, ToBoardX(map.x)), right = Mathf.Min(center.x + EarthBoard.WIDTH / 2f, ToBoardX(map.xMax));
            float top = Mathf.Max(0f, ToBoardY(map.y)), bottom = Mathf.Min(1f, ToBoardY(map.yMax));
            var area = Rect.MinMaxRect(map.center.x + (left - center.x) * scale, map.center.y + (top - center.y) * scale,
                map.center.x + (right - center.x) * scale, map.center.y + (bottom - center.y) * scale);
            // Textures start at the bottom. To the left and the right they repeat.
            var part = new Rect(left / EarthBoard.WIDTH, 1f - bottom, (right - left) / EarthBoard.WIDTH, bottom - top);
            GUI.DrawTextureWithTexCoords(MenuGui.ToPixels(area), earth.Earth, part);
            GUI.DrawTextureWithTexCoords(MenuGui.ToPixels(area), control, part);
            if (shadow != null)
                GUI.DrawTextureWithTexCoords(MenuGui.ToPixels(area), shadow, part);
        }

        private float ToBoardX(float x) => (x - map.center.x) / scale + center.x;
        private float ToBoardY(float y) => (y - map.center.y) / scale + center.y;

        private List<Stack> CreateStacks(StrategyModel model)
        {
            var stacks = new List<Stack>();
            foreach (var unit in model.State.Units.Where(x => !x.IsAboard && model.CanSee(x)).OrderBy(x => x.Id))
            {
                var position = ToScreen(unit.Position);
                var stack = stacks.Find(x => x.Units[0].Team == unit.Team && Mathf.Abs(x.Position.x - position.x) < COUNTER_WIDTH * 0.8f
                    && Mathf.Abs(x.Position.y - position.y) < COUNTER_HEIGHT * 0.8f);
                if (stack == null)
                    stacks.Add(stack = new Stack { Position = position });
                stack.Units.Add(unit);
            }
            // Two enemies in the same place stand next to each other.
            foreach (var blue in stacks.Where(x => x.Units[0].Team == 0))
            {
                foreach (var red in stacks.Where(x => x.Units[0].Team == 1 && blue.Area.Overlaps(x.Area)))
                {
                    float push = (COUNTER_WIDTH + 4f - Mathf.Abs(blue.Position.x - red.Position.x)) / 2f * (blue.Position.x <= red.Position.x ? 1f : -1f);
                    blue.Position.x -= push;
                    red.Position.x += push;
                }
            }
            return stacks;
        }

        private static void Outline(Rect rect, float width, Color color)
        {
            MenuGui.Fill(new Rect(rect.x, rect.y, rect.width, width), color);
            MenuGui.Fill(new Rect(rect.x, rect.yMax - width, rect.width, width), color);
            MenuGui.Fill(new Rect(rect.x, rect.y, width, rect.height), color);
            MenuGui.Fill(new Rect(rect.xMax - width, rect.y, width, rect.height), color);
        }

        private void DrawRoutes(StrategyModel model)
        {
            foreach (var unit in model.State.Units.Where(x => x.Team == model.Team && !x.IsAboard))
            {
                bool isSelected = selected.Contains(unit.Id);
                var color = unit.Target != -1 ? ATTACK : isSelected ? MenuGui.YELLOW : new Color(1f, 1f, 1f, 0.45f);
                var from = unit.Position;
                foreach (var next in unit.Path)
                {
                    Dots(from, next, isSelected ? 5f : 3f, color);
                    from = next;
                }
                if (unit.IsMoving)
                {
                    var end = ToScreen(from);
                    Outline(new Rect(end.x - 6f, end.y - 6f, 12f, 12f), 2f, color);
                }
            }
        }

        private void DrawLine(StrategyModel model)
        {
            for (int i = 1; i < line.Count; i++)
                Dots(line[i - 1], line[i], 4f, MenuGui.YELLOW);
            int count = selected.Count(x => !model.State.DesignOf(model.State.GetUnit(x)).IsAir);
            foreach (var place in StrategyState.SpreadOut(line, count).Select(ToScreen))
                Outline(new Rect(place.x - 9f, place.y - 9f, 18f, 18f), 3f, Color.white);
        }

        /// <summary>
        /// The mouse has moved on. Curves don't need more points than this.
        /// </summary>
        private void ExtendLine(Vector2 mouse)
        {
            mouse = new Vector2(Mathf.Clamp(mouse.x, map.x, map.xMax), Mathf.Clamp(mouse.y, map.y, map.yMax));
            var point = ToBoard(mouse).Wrapped();
            point.Y = Mathf.Clamp(point.Y, 0f, 0.999f);
            if (line.Count > 0 && Vector2.Distance(ToScreen(line[line.Count - 1]), mouse) < 12f)
                return;
            line.Add(point);
            if (line.Count <= StrategyState.MAX_LINE_POINTS)
                return;
            // Leave out every other one, but keep both ends.
            for (int i = line.Count - 2; i > 0; i -= 2)
                line.RemoveAt(i);
        }

        private void Dots(BoardPoint from, BoardPoint to, float size, Color color)
        {
            float x = BoardPoint.DeltaX(from.X, to.X), y = to.Y - from.Y;
            int count = Mathf.Max(1, Mathf.RoundToInt(from.DistanceTo(to) * scale / 11f));
            for (int i = 1; i <= count; i++)
            {
                var point = ToScreen(new BoardPoint(from.X + x * i / count, from.Y + y * i / count).Wrapped());
                if (map.Contains(point))
                    MenuGui.Fill(new Rect(point.x - size / 2f, point.y - size / 2f, size, size), color);
            }
        }

        private static Rect NameArea(Vector2 place, string name)
        {
            float width = name.Length * 8.5f;
            return new Rect(place.x - width / 2f, place.y + 8f, width, 20f);
        }

        /// <summary>
        /// Only the names that have enough room. The others show up closer to the ground, or under the mouse.
        /// </summary>
        private void ChooseNames(StrategyModel model)
        {
            var cities = model.State.Cities;
            int hovered = MenuGui.IsHovered(map) && !isDragging ? CityAt(model.State, MousePosition) : -1;
            named.Clear();
            bool IsImportant(int x) => x == hovered || x == selectedCity || !model.State.IsStarted && x == model.OwnPick;
            foreach (int i in Enumerable.Range(0, cities.Count).OrderByDescending(IsImportant).ThenByDescending(x => cities[x].Income))
            {
                var place = ToScreen(cities[i].Position);
                if (!Expand(map, 30f).Contains(place))
                    continue;
                var area = NameArea(place, cities[i].Name);
                if (IsImportant(i) || named.All(x => !x.Value.Overlaps(area)))
                    named[i] = area;
            }
        }

        private void DrawCity(StrategyModel model, int index)
        {
            var state = model.State;
            var city = state.Cities[index];
            var place = ToScreen(city.Position);
            if (!Expand(map, 30f).Contains(place))
                return;

            bool isPicked = !state.IsStarted && model.OwnPick == index;
            if (index == selectedCity || isPicked)
                MenuGui.Fill(new Rect(place.x - 11f, place.y - 11f, 22f, 22f), isPicked ? MenuGui.GREEN : Color.white);
            MenuGui.Fill(new Rect(place.x - 8f, place.y - 8f, 16f, 16f), Color.black);
            MenuGui.Fill(new Rect(place.x - 6f, place.y - 6f, 12f, 12f), city.Owner == -1 ? new Color(0.85f, 0.85f, 0.8f) : TeamColor(city.Owner));
            if (city.Capturer != -1 && (model.FogTeam == -1 || city.Capturer == model.Team || state.CanSee(model.FogTeam, city.Position)))
            {
                var bar = new Rect(place.x - 22f, place.y + 30f, 44f, 6f);
                MenuGui.Fill(bar, Color.black);
                MenuGui.Fill(new Rect(bar.x + 1f, bar.y + 1f, (bar.width - 2f) * Mathf.Clamp01(city.Capture), 4f), TeamColor(city.Capturer));
            }
        }

        /// <summary>
        /// Above the city if there is one in the same place.
        /// </summary>
        private Rect SpotArea(StrategyState state, StrategySpot spot)
        {
            var place = ToScreen(spot.Position);
            bool isAtCity = state.Cities.Any(x => Vector2.Distance(ToScreen(x.Position), place) < 20f);
            return new Rect(place.x - 10f, place.y - (isAtCity ? 32f : 10f), 20f, 20f);
        }

        private void DrawSpot(StrategyState state, StrategySpot spot)
        {
            var area = SpotArea(state, spot);
            if (!Expand(map, 30f).Overlaps(area))
                return;
            int owner = state.IsStarted ? state.OwnerOf(spot) : -1;
            MenuGui.Fill(Expand(area, 1f), new Color(0f, 0f, 0f, 0.9f));
            MenuGui.Fill(area, owner == -1 ? new Color(0.3f, 0.3f, 0.28f) : COUNTERS[owner]);
            Icons.Draw(Expand(area, -2f), spot.IsStrait ? "strait" : "oil", spot.IsStrait ? Color.white : MenuGui.YELLOW);
        }

        private static string Describe(StrategyModel model, StrategySpot spot)
        {
            int owner = model.State.IsStarted ? model.State.OwnerOf(spot) : -1;
            return $"{spot.Name}: " + (owner == -1 ? "nobody controls it" : owner == model.Team ? "yours" : $"controlled by {model.Players[owner]}");
        }

        private static void Shadowed(Rect area, string text, int size, TextAnchor anchor = TextAnchor.UpperCenter)
        {
            MenuGui.Label(new Rect(area.x + 1.5f, area.y + 1.5f, area.width, area.height), text, size, new Color(0f, 0f, 0f, 0.9f), anchor);
            MenuGui.Label(area, text, size, MenuGui.TEXT, anchor);
        }

        private void DrawStack(StrategyModel model, Stack stack)
        {
            if (!Expand(map, 30f).Contains(stack.Position))
                return;
            var state = model.State;
            var area = stack.Area;
            int team = stack.Units[0].Team;
            bool isSelected = stack.Units.Any(x => selected.Contains(x.Id) || inspected.Contains(x.Id));
            bool isRetreating = stack.Units.All(x => x.Retreat > 0f);

            // The point where it really is.
            MenuGui.Fill(new Rect(stack.Position.x - 1f, area.yMax, 2f, 8f), Color.black);
            if (stack.Units.Count > 1)
            {
                var behind = new Rect(area.x + 4f, area.y - 4f, area.width, area.height);
                MenuGui.Fill(Expand(behind, 1f), Color.black);
                MenuGui.Fill(behind, COUNTERS[team] * new Color(0.7f, 0.7f, 0.7f, 1f));
            }
            MenuGui.Fill(Expand(area, isSelected ? 3f : 1f), isSelected ? Color.white : Color.black);
            MenuGui.Fill(area, isRetreating ? new Color(0.35f, 0.35f, 0.35f) : COUNTERS[team]);

            // The strongest one on top.
            var unit = stack.Units.OrderByDescending(x => state.GetStrength(x)).ThenBy(x => x.Id).First();
            DivisionIcons.Draw(new Rect(area.x + 3f, area.y + 3f, area.width - 6f, 24f), state.DesignOf(unit), Color.white);
            float health = stack.Units.Sum(x => (float)state.GetStrength(x)) / Mathf.Max(1f, stack.Units.Sum(x => (float)state.DesignOf(x).Price));
            MenuGui.Fill(new Rect(area.x + 2f, area.yMax - 5f, area.width - 4f, 3f), Color.black);
            MenuGui.Fill(new Rect(area.x + 2f, area.yMax - 5f, (area.width - 4f) * health, 3f), health > 0.6f ? MenuGui.GREEN : health > 0.3f ? MenuGui.YELLOW : MenuGui.RED);

            int cargo = stack.Units.Where(x => state.DesignOf(x).IsNaval).Sum(x => state.CargoOf(x).Count() + state.WingsOf(x).Count());
            if (stack.Units.Count > 1)
                Badge(new Rect(area.xMax - 6f, area.y - 12f, 20f, 18f), stack.Units.Count.ToString(), Color.black);
            if (cargo > 0)
                Badge(new Rect(area.x - 12f, area.y - 10f, 26f, 18f), "+" + cargo, new Color(0.45f, 0.35f, 0.05f));
            if (stack.Units.Any(x => x.Supply < 1f && state.IsCutOff(x)))
                Badge(new Rect(area.xMax - 4f, area.yMax - 12f, 16f, 18f), "!", new Color(0.75f, 0.3f, 0.02f));
        }

        private static void Badge(Rect area, string text, Color color)
        {
            MenuGui.Fill(area, color);
            MenuGui.Label(area, text, 15, MenuGui.TEXT, TextAnchor.MiddleCenter);
        }

        private void DrawBattlePlace(StrategyBattle battle) => Circle(battle.Position, StrategyState.BATTLE_RADIUS, 48, ATTACK);

        private void Circle(BoardPoint middle, float radius, int count, Color color)
        {
            var place = ToScreen(middle);
            for (int i = 0; i < count; i++)
            {
                float angle = i / (float)count * Mathf.PI * 2f;
                var point = new Vector2(place.x + Mathf.Cos(angle) * radius * scale, place.y + Mathf.Sin(angle) * radius * scale);
                if (map.Contains(point))
                    MenuGui.Fill(new Rect(point.x - 2f, point.y - 2f, 4f, 4f), color);
            }
        }

        /// <summary>
        /// Where the selected planes can join battles.
        /// </summary>
        private void DrawAirRange(StrategyState state)
        {
            foreach (var place in selected.Select(state.GetUnit).Where(x => state.DesignOf(x).IsAir && !x.IsMoving).GroupBy(x => x.Position).Select(x => x.First()))
                Circle(place.Position, StrategyState.AIR_RANGE, 90, state.IsReadyToFly(place) ? new Color(0.55f, 0.85f, 1f, 0.9f) : new Color(1f, 1f, 1f, 0.35f));
        }

        private static string Count(int count, string one, string many) => $"{count} {(count == 1 ? one : many)}";

        private static string Describe(StrategyState state, StrategyUnit unit)
        {
            var design = state.DesignOf(unit);
            if (design.IsAir)
                return $"{state.NameOf(unit)}: {unit.VehicleCount}/{design.VehicleCount} planes, {Count(unit.SoldierCount, "pilot", "pilots")}";
            string text = $"{state.NameOf(unit)}: {unit.SoldierCount}/{design.SoldierCount} soldiers";
            if (design.VehicleCount > 0)
                text += $", {unit.VehicleCount}/{design.VehicleCount} {(design.IsNaval ? "ships" : "vehicles")}";
            return text;
        }

        private void DrawHint(StrategyModel model, List<Stack> stacks)
        {
            if (!MenuGui.IsHovered(map) || isDragging)
                return;
            var mouse = MousePosition;
            var stack = stacks.LastOrDefault(x => x.Area.Contains(mouse));
            var lines = new List<string>();
            if (stack != null)
            {
                lines.AddRange(stack.Units.Take(8).Select(x => Describe(model.State, x) + (x.Supply < 1f && model.State.IsCutOff(x) ? ", cut off" : string.Empty)));
                if (stack.Units.Count > lines.Count)
                    lines.Add($"and {stack.Units.Count - lines.Count} more");
            }
            else
            {
                var spot = StrategyState.Spots.FirstOrDefault(x => SpotArea(model.State, x).Contains(mouse));
                if (spot == null)
                    return;
                lines.Add(Describe(model, spot));
                lines.Add(spot.IsStrait ? "Ships of the other side can't pass." : $"Land vehicles and planes cost {StrategyState.OIL_DISCOUNT * 100f:0}% less.");
            }
            var area = new Rect(Mathf.Min(mouse.x + 18f, map.xMax - 430f), Mathf.Min(mouse.y + 18f, map.yMax - lines.Count * 24f - 12f), 430f, lines.Count * 24f + 12f);
            MenuGui.Fill(area, new Color(0f, 0f, 0f, 0.88f));
            for (int i = 0; i < lines.Count; i++)
                MenuGui.Label(new Rect(area.x + 10f, area.y + 6f + i * 24f, area.width - 16f, 24f), lines[i], 17, MenuGui.TEXT);
        }

        #endregion

        #region Mouse

        private Rect DragArea()
        {
            var mouse = MousePosition;
            return Rect.MinMaxRect(Mathf.Max(map.x, Mathf.Min(heldFrom.x, mouse.x)), Mathf.Max(map.y, Mathf.Min(heldFrom.y, mouse.y)),
                Mathf.Min(map.xMax, Mathf.Max(heldFrom.x, mouse.x)), Mathf.Min(map.yMax, Mathf.Max(heldFrom.y, mouse.y)));
        }

        private void HandleMouse(StrategyModel model, List<Stack> stacks)
        {
            var current = Event.current;
            var mouse = MousePosition;
            if (!GUI.enabled)
            {
                heldButton = -1;
                isDragging = false;
                line.Clear();
                return;
            }
            isDrawingLine &= model.CanCommand && selected.Count > 0;

            if (model.CanUseKeys && renamed == -1 && current.type == EventType.KeyDown && current.keyCode == KeyCode.Space && model.CanCommand)
            {
                model.SetSpeed(model.State.Speed > 0f ? 0f : 1f);
                current.Use();
                return;
            }
            if (current.type == EventType.MouseDown && MenuGui.IsHovered(map))
            {
                heldButton = current.button;
                heldFrom = mouse;
                heldCenter = center;
                isDragging = false;
                line.Clear();
                if (isDrawingLine && heldButton == 0)
                    ExtendLine(mouse);
                current.Use();
                return;
            }
            if (heldButton == -1)
                return;

            if (current.type == EventType.MouseDrag)
            {
                isDragging |= Vector2.Distance(mouse, heldFrom) > DRAG_DISTANCE;
                if (line.Count > 0)
                    ExtendLine(mouse);
                // The left button draws a frame or a line, and the others move the map.
                if (isDragging && heldButton != 0)
                    center = heldCenter - (mouse - heldFrom) / scale;
                current.Use();
                return;
            }
            if (current.rawType != EventType.MouseUp || current.button != heldButton)
                return;

            int button = heldButton;
            bool wasDragging = isDragging;
            heldButton = -1;
            isDragging = false;
            current.Use();
            if (line.Count > 0)
            {
                if (wasDragging)
                {
                    model.MoveToLine(selected.ToList(), line.ToList());
                    isDrawingLine = false;
                }
                line.Clear();
            }
            else if (isDrawingLine && button == 1 && !wasDragging)
                isDrawingLine = false;
            else if (button == 0 && wasDragging)
                SelectArea(model, stacks);
            else if (button == 0)
                SelectAt(model, stacks, mouse);
            else if (button == 1 && !wasDragging && map.Contains(mouse))
                CommandAt(model, stacks, mouse);
        }

        private void SelectArea(StrategyModel model, List<Stack> stacks)
        {
            var area = DragArea();
            if (!Event.current.shift)
                selected.Clear();
            foreach (var stack in stacks.Where(x => x.Units[0].Team == model.Team && area.Overlaps(x.Area)))
                selected.UnionWith(stack.Units.Select(x => x.Id));
            selectedCity = -1;
        }

        private int CityAt(StrategyState state, Vector2 mouse)
        {
            int best = -1;
            float distance = 14f;
            for (int i = 0; i < state.Cities.Count; i++)
            {
                var away = ToScreen(state.Cities[i].Position) - mouse;
                if (Mathf.Max(Mathf.Abs(away.x), Mathf.Abs(away.y)) >= distance)
                    continue;
                distance = Mathf.Max(Mathf.Abs(away.x), Mathf.Abs(away.y));
                best = i;
            }
            // The names of some cities are right next to another one.
            if (best != -1 && distance <= 8f)
                return best;
            foreach (var name in named)
            {
                if (name.Value.Contains(mouse))
                    return name.Key;
            }
            return best;
        }

        private void SelectAt(StrategyModel model, List<Stack> stacks, Vector2 mouse)
        {
            confirmSurrender = false;
            var stack = stacks.LastOrDefault(x => x.Units[0].Team == model.Team && x.Area.Contains(mouse));
            if (stack != null)
            {
                var ids = stack.Units.Select(x => x.Id).ToList();
                if (!Event.current.shift)
                    selected.Clear();
                else if (ids.All(selected.Contains))
                {
                    selected.ExceptWith(ids);
                    return;
                }
                selected.UnionWith(ids);
                selectedCity = -1;
                return;
            }
            selected.Clear();
            inspected.Clear();
            var other = stacks.LastOrDefault(x => x.Area.Contains(mouse));
            selectedCity = other == null ? CityAt(model.State, mouse) : -1;
            if (other != null)
                inspected.UnionWith(other.Units.Select(x => x.Id));
        }

        private void CommandAt(StrategyModel model, List<Stack> stacks, Vector2 mouse)
        {
            if (!model.CanCommand || selected.Count == 0)
                return;
            var state = model.State;
            var point = ToBoard(mouse).Wrapped();
            int target = -1;
            var enemy = stacks.LastOrDefault(x => x.Units[0].Team != model.Team && x.Area.Contains(mouse));
            if (enemy != null)
                target = enemy.Units[0].Id;
            else
            {
                // Troops that click on their ships want to go on board.
                var ships = stacks.LastOrDefault(x => x.Units[0].Team == model.Team && x.Area.Contains(mouse));
                bool needsConvoy = selected.Any(id => !state.DesignOf(state.GetUnit(id)).IsAir);
                var ship = ships?.Units.Where(x => state.DesignOf(x).IsNaval && !selected.Contains(x.Id)).OrderBy(x => needsConvoy && !state.IsConvoy(x) ? 1 : 0).ThenBy(x => selected.Any(id => state.DesignOf(state.GetUnit(id)).IsAir) ? -state.GetPlaneRoom(x) : 0)
                    .ThenBy(x => state.CargoOf(x).Count()).FirstOrDefault();
                if (ship != null)
                    target = ship.Id;
                int city = CityAt(state, mouse);
                if (city != -1)
                    point = state.Cities[city].Position;
            }
            if (point.Y >= 0f && point.Y < 1f)
                model.Move(selected.ToList(), point, target);
        }

        #endregion

        #region Top

        private void DrawTop(StrategyModel model)
        {
            var state = model.State;
            MenuGui.Label(new Rect(24f, 14f, 500f, 56f), "STRATEGY", 42, MenuGui.TEXT);
            int selection = selected.Concat(inspected).Aggregate(selectedCity, (key, id) => key * 31 + id);
            isHelpOpen &= selection == helpSelection;
            if (MenuGui.Button(new Rect(map.xMax - 44f, 20f, 44f, 44f), "?", 24, true, isHelpOpen ? new Color(0.2f, 0.45f, 1f, 0.6f) : (Color?)null))
            {
                isHelpOpen = !isHelpOpen;
                helpSelection = selection;
            }
            if (state == null || !state.IsStarted)
                return;

            int time = (int)StrategyState.ToRealTime(state.Time);
            MenuGui.Label(new Rect(270f, 14f, 160f, 56f), $"{time / 60}:{time % 60:00}", 30, MenuGui.DIM);
            float x = 410f;
            string[] names = { "PAUSE", "1x", "2x", "4x", "8x" };
            for (int i = 0; i < StrategyState.SPEEDS.Length; i++)
            {
                float width = i == 0 ? 110f : 62f;
                bool isCurrent = state.Speed == StrategyState.SPEEDS[i];
                if (MenuGui.Button(new Rect(x, 20f, width, 44f), names[i], 20, model.CanCommand, isCurrent ? new Color(0.2f, 0.45f, 1f, 0.6f) : (Color?)null) && !isCurrent)
                    model.SetSpeed(StrategyState.SPEEDS[i]);
                x += width + 6f;
            }
            if (state.Speed == 0f)
                MenuGui.Label(new Rect(x + 16f, 14f, 400f, 56f), "PAUSED", 26, MenuGui.YELLOW);
        }

        #endregion

        #region Sidebar

        private static void Text(float x, ref float y, float width, string text, int size, Color color)
        {
            float height = MenuGui.TextHeight(text, size, width) + 4f;
            MenuGui.Label(new Rect(x, y, width, height), text, size, color, TextAnchor.UpperLeft, wrap: true);
            y += height + 8f;
        }

        /// <summary>
        /// From the bottom to the top.
        /// </summary>
        private static bool BottomButton(float x, ref float y, float width, string text, bool enabled = true, Color? color = null)
        {
            y -= 50f;
            bool clicked = MenuGui.Button(new Rect(x, y, width, 44f), text, 20, enabled, color);
            return clicked;
        }

        private void DrawSidebar(StrategyModel model, Rect area)
        {
            var state = model.State;
            float x = area.x + 24f;
            float width = area.width - 48f;
            float y = 18f;

            for (int team = 0; team < 2; team++)
            {
                MenuGui.Fill(new Rect(x, y, width, 54f), new Color(1f, 1f, 1f, team == model.Team ? 0.12f : 0.05f));
                MenuGui.Fill(new Rect(x, y, 6f, 54f), TeamColor(team));
                MenuGui.Label(new Rect(x + 18f, y + 3f, width - 24f, 26f), model.Players[team] + (team == model.Team ? " (you)" : ""), 20, MenuGui.TEXT);
                string divisions = model.FogTeam != -1 && team != model.Team ? string.Empty : ", " + Count(state.Units.Count(u => u.Team == team), "division", "divisions");
                string info = state.IsStarted ? Count(state.Cities.Count(c => c.Owner == team), "city", "cities") + divisions
                    : state.HasPicked[team] ? "has chosen a city" : "is choosing a city";
                MenuGui.Label(new Rect(x + 18f, y + 28f, width - 24f, 24f), info, 17, MenuGui.DIM);
                y += 60f;
            }

            float bottom = area.yMax - 18f;
            DrawBottom(model, x, ref bottom, width);

            if (state.IsStarted && model.Team != -1)
            {
                float income = state.GetIncome(model.Team);
                MenuGui.Label(new Rect(x, y, width, 40f), $"${(int)state.Money[model.Team]}", 30, MenuGui.YELLOW);
                MenuGui.Label(new Rect(x + 150f, y, width - 150f, 40f), $"{(income < 0f ? "-" : "+")}${Mathf.RoundToInt(Mathf.Abs(income) * StrategyState.PACE)}/min", 20, income < 0f ? MenuGui.YELLOW : MenuGui.DIM, TextAnchor.MiddleRight);
                y += 42f;
                int convoys = state.CountConvoys(model.Team), needed = state.CountNeededConvoys(model.Team);
                Row(x, ref y, width, "Convoys / needed", $"{convoys}/{needed}", convoys < needed ? MenuGui.YELLOW : (Color?)null);
                int oil = state.CountOil(model.Team);
                if (oil > 0)
                    Row(x, ref y, width, "Oil / vehicle price", $"{oil} / -{state.GetOilDiscount(model.Team) * 100f:0}%");
                y += 8f;
            }
            if (model.Error != string.Empty)
                Text(x, ref y, width, model.Error, 19, MenuGui.YELLOW);

            if (isHelpOpen)
                DrawHelp(model, x, ref y, width);
            else if (!state.IsStarted)
                DrawPick(model, x, ref y, width);
            else if (selected.Count > 0)
                DrawUnits(model, x, ref y, width, bottom);
            else if (inspected.Count > 0)
                DrawInspected(model, x, ref y, width, bottom);
            else if (state.GetCity(selectedCity) != null)
                DrawSelectedCity(model, x, ref y, width, bottom);
            else
                DrawOverview(model, x, ref y, width, bottom);
        }

        private void DrawBottom(StrategyModel model, float x, ref float y, float width)
        {
            float half = (width - 6f) / 2f;
            float row = y;
            if (model.IsHost)
            {
                if (BottomButton(x + half + 6f, ref row, half, confirmLeave ? "SURE? IT IS SAVED" : "STOP THIS GAME"))
                {
                    bool isSure = confirmLeave;
                    confirmLeave = !confirmLeave;
                    if (isSure)
                        model.Leave();
                }
            }
            if (BottomButton(x, ref y, model.IsHost ? half : width, "TO THE LOBBY"))
                model.Hide();

            row = y;
            bool canSurrender = model.Team != -1 && model.State.IsStarted && model.State.Winner == -1;
            if (BottomButton(x + half + 6f, ref row, half, confirmSurrender ? "REALLY GIVE UP?" : "SURRENDER", canSurrender, confirmSurrender ? new Color(0.6f, 0.15f, 0.1f) : (Color?)null))
            {
                bool isSure = confirmSurrender;
                confirmSurrender = !confirmSurrender;
                if (isSure)
                    model.Surrender();
            }
            if (BottomButton(x, ref y, half, "MY DIVISIONS"))
                Designer.Open(model);
            if (model.IsHost && BottomButton(x, ref y, width, "SAVE OR LOAD"))
                Saves.Open(model.Saves);
            y -= 10f;
        }

        private void DrawPick(StrategyModel model, float x, ref float y, float width)
        {
            var state = model.State;
            if (model.Team == -1)
            {
                Text(x, ref y, width, "Both sides are choosing a city", 20, MenuGui.DIM);
                return;
            }
            Text(x, ref y, width, "Choose your first city", 28, MenuGui.TEXT);
            var city = state.GetCity(selectedCity);
            if (city != null)
            {
                Row(x, ref y, width, "Income", PerMinute(city.Income));
                Row(x, ref y, width, "Harbor", city.IsCoastal ? "Yes" : "No");
                y += 8f;
                if (MenuGui.Button(new Rect(x, y, width, 54f), $"START IN {city.Name.ToUpperInvariant()}", 22, model.OwnPick != selectedCity, START_BUTTON))
                    model.Pick(selectedCity);
                y += 66f;
            }
            if (state.HasPicked[model.Team])
                Text(x, ref y, width, "Waiting for the other side", 19, MenuGui.GREEN);
            if (state.Log.Count > 0)
                Text(x, ref y, width, state.Log[state.Log.Count - 1], 19, MenuGui.YELLOW);
        }

        /// <summary>
        /// Everything that a new player has to know. The rest of the sidebar only shows numbers.
        /// </summary>
        private void DrawHelp(StrategyModel model, float x, ref float y, float width)
        {
            Text(x, ref y, width, "Help", 28, MenuGui.TEXT);
            string help = model.Team == -1 && model.State != null ? "You are watching. Choose a side in the lobby to command it.\n\n" : string.Empty;
            help += model.State == null ? "Command divisions on the whole Earth. Take cities, earn money with them, and build divisions of your own design.\n\n"
                    + "Where enemies meet, everything nearby joins a battle with up to 180 soldiers. You fight it yourselves or let the computer do it, and losses are gone until you pay for repairs. The map stands still during a battle.\n\n"
                    + "If no friend is on the red side, the computer plays it.\n\nWorkshop maps are only used for places without a map of their own.\n\nWith fog of war, both sides only see enemies close to them."
                : !model.State.IsStarted ? "Click a city on the map and press the button to start there. The other side only sees it once both have chosen, and you can change it until then.\n\n"
                    + "You start with two infantry divisions, and with boats and a convoy if the city is at the sea."
                : "Left click: select a city or divisions\nShift or a frame: select more\nRight click: move, attack or go on board\nDrag with the right button: move the map\nMouse wheel: zoom\nSpace: pause\n\n"
                    + "Draw a line: hold the left button on the map. The divisions spread out along it.\n\n"
                    + "Hold a city for a few seconds to take it. Divisions take the land that they move through. Oil makes vehicles cheaper.\n\n"
                    + "Supplies come over your land from your cities. Divisions that are cut off fight with fewer soldiers, and later lose some.\n\n"
                    + "Repairs are quick at your cities, and slow on land with supplies. Divisions have to stand still. Deleting one that isn't cut off pays back a tenth.\n\n"
                    + "Convoys carry troops and supplies over the sea on their own. Warships can guard them.\n\nPlanes join battles in their range. They only land in your cities and on aircraft carriers.\n\nYou lose when your last city falls.";
            Text(x, ref y, width, help, 18, MenuGui.DIM);
        }

        /// <summary>
        /// A name on the left and its value on the right.
        /// </summary>
        private static void Row(float x, ref float y, float width, string name, string value, Color? color = null)
        {
            MenuGui.Label(new Rect(x, y, width, 28f), name, 18, MenuGui.DIM);
            MenuGui.Label(new Rect(x, y, width, 28f), value, 18, color ?? MenuGui.TEXT, TextAnchor.MiddleRight);
            y += 28f;
        }

        private static string PerMinute(float money) => $"{(money < 0f ? "-" : "+")}${Mathf.Abs(money) * StrategyState.PACE:0.#}/min";

        private static string Seconds(float time) => $"{Mathf.CeilToInt(StrategyState.ToRealTime(time))} s";

        /// <summary>
        /// The numbers of the whole side, while nothing is selected.
        /// </summary>
        private void DrawOverview(StrategyModel model, float x, ref float y, float width, float bottom)
        {
            var state = model.State;
            if (model.Team != -1)
            {
                var units = state.Units.Where(u => u.Team == model.Team).ToList();
                float upkeep = units.Sum(state.GetUpkeep);
                Row(x, ref y, width, "Cities", PerMinute(state.GetIncome(model.Team) + upkeep));
                Row(x, ref y, width, "Upkeep", PerMinute(-upkeep));
                y += 8f;
                Row(x, ref y, width, "Soldiers", $"{units.Sum(u => u.SoldierCount)}/{units.Sum(u => state.DesignOf(u).SoldierCount)}");
                Row(x, ref y, width, "Land divisions", units.Count(state.IsLand).ToString());
                Row(x, ref y, width, "Naval divisions", units.Count(u => state.DesignOf(u).IsNaval).ToString());
                Row(x, ref y, width, "Air divisions", units.Count(u => state.DesignOf(u).IsAir).ToString());
                int builds = state.Cities.Where(c => c.Owner == model.Team).Sum(c => c.Builds.Count), repairs = units.Count(u => u.Repair > 0f), cutOff = units.Count(u => u.Supply < 1f && state.IsCutOff(u));
                y += 8f;
                Row(x, ref y, width, "Being built", builds.ToString());
                Row(x, ref y, width, "In repair", repairs.ToString());
                Row(x, ref y, width, "Cut off", cutOff.ToString(), cutOff > 0 ? MenuGui.YELLOW : (Color?)null);
            }
            var log = state.Log;
            // As many of the latest events as there is space for.
            for (int i = log.Count - 1; i >= 0 && bottom - 24f > y; i--)
            {
                bottom -= 24f;
                MenuGui.Label(new Rect(x, bottom, width, 24f), log[i], 17, i == log.Count - 1 ? MenuGui.TEXT : MenuGui.DIM);
            }
        }

        private void DrawName(StrategyModel model, List<StrategyUnit> units, float x, ref float y, float width)
        {
            if (units.Count != 1 || !model.CanCommand)
            {
                Text(x, ref y, width, units.Count == 1 ? model.State.NameOf(units[0]) : $"{units.Count} divisions", 26, MenuGui.TEXT);
                return;
            }

            var unit = units[0];
            var button = new Rect(x + width - 100f, y, 100f, 40f);
            if (renamed != unit.Id)
            {
                MenuGui.Label(new Rect(x, y, width - 106f, 40f), model.State.NameOf(unit), 24, MenuGui.TEXT);
                if (MenuGui.Button(button, "RENAME", 17))
                {
                    renamed = unit.Id;
                    newName = model.State.NameOf(unit);
                }
            }
            else
            {
                // The text field takes the key away.
                bool isDone = Event.current.type == EventType.KeyDown && (Event.current.keyCode == KeyCode.Return || Event.current.keyCode == KeyCode.KeypadEnter);
                newName = MenuGui.TextField(new Rect(x, y, width - 106f, 40f), newName, DivisionDesign.MAX_NAME, model.State.DesignOf(unit).Name, "RavenM.UnitName");
                if (MenuGui.Button(button, "SAVE", 17, true, START_BUTTON) || isDone)
                {
                    model.Rename(unit.Id, newName == model.State.DesignOf(unit).Name ? string.Empty : newName);
                    renamed = -1;
                }
            }
            y += 50f;
        }

        private void DrawDisband(StrategyModel model, List<StrategyUnit> units, float x, ref float y, float width)
        {
            var state = model.State;
            var able = units.Where(u => state.CheckDisband(u) == null).ToList();
            bool isAsked = able.Count > 0 && confirmDisband.SetEquals(able.Select(u => u.Id));
            if (!isAsked)
                confirmDisband.Clear();
            string what = units.Count == 1 ? string.Empty : able.Count == units.Count || able.Count == 0 ? $" {units.Count} DIVISIONS" : $" {able.Count} OF {units.Count}";
            string text = able.Count == 0 ? $"DELETE{what}" : $"{(isAsked ? "REALLY DELETE" : "DELETE")}{what} (+${able.Sum(state.GetRefund)})";
            if (MenuGui.Button(new Rect(x, y, width, 40f), text, 18, model.CanCommand && able.Count > 0, isAsked ? new Color(0.6f, 0.15f, 0.1f) : (Color?)null))
            {
                if (isAsked)
                {
                    model.Disband(able.Select(u => u.Id).ToList());
                    confirmDisband.Clear();
                }
                else
                    confirmDisband.UnionWith(able.Select(u => u.Id));
            }
            y += 46f;
        }

        private void DrawUnits(StrategyModel model, float x, ref float y, float width, float bottom)
        {
            var state = model.State;
            var units = selected.Select(state.GetUnit).OrderBy(u => u.Id).ToList();
            DrawName(model, units, x, ref y, width);

            int price = units.Sum(state.GetRepairPrice);
            float half = (width - 6f) / 2f;
            if (units.All(u => state.DesignOf(u).IsAir))
            {
                bool joins = units.Any(u => !u.IsGrounded);
                if (MenuGui.Button(new Rect(x, y, half, 46f), joins ? "JOIN BATTLES: YES" : "JOIN BATTLES: NO", 18, model.CanCommand))
                    model.SetAirSupport(units.Select(u => u.Id).ToList(), !joins);
            }
            else if (MenuGui.Button(new Rect(x, y, half, 46f), "STOP", 20, model.CanCommand && units.Any(u => u.IsMoving || u.IsWaiting || u.IsConquering || u.IsGuard || u.HoldsFront)))
                model.Stop(units.Select(u => u.Id).ToList());
            if (MenuGui.Button(new Rect(x + half + 6f, y, half, 46f), price > 0 ? $"REPAIR (${price})" : "REPAIR", 20,
                model.CanCommand && units.Any(u => state.CheckRepair(u) == null), START_BUTTON))
                model.Repair(units.Select(u => u.Id).ToList());
            y += 52f;
            if (units.Any(u => !state.DesignOf(u).IsAir))
            {
                if (MenuGui.Button(new Rect(x, y, half, 46f), isDrawingLine ? "CANCEL THE LINE" : "DRAW A LINE", 18, model.CanCommand,
                    isDrawingLine ? new Color(0.2f, 0.45f, 1f, 0.6f) : (Color?)null))
                    isDrawingLine = !isDrawingLine;
                var second = new Rect(x + half + 6f, y, half, 46f);
                var warships = units.Where(u => state.DesignOf(u).IsNaval && !state.IsConvoy(u)).ToList();
                var convoys = units.Where(state.IsConvoy).ToList();
                if (!units.Any(state.IsLand) && warships.Count > 0)
                {
                    if (MenuGui.Button(second, "GUARD CONVOYS", 18, model.CanCommand && warships.Any(u => !u.IsGuard)))
                        model.GuardConvoys(warships.Select(u => u.Id).ToList());
                }
                else if (!units.Any(state.IsLand))
                {
                    bool isAutomatic = convoys.Any(u => !u.IsManual);
                    if (MenuGui.Button(second, isAutomatic ? "AUTOMATIC: YES" : "AUTOMATIC: NO", 18, model.CanCommand))
                        model.SetAutomatic(convoys.Select(u => u.Id).ToList(), !isAutomatic);
                }
                else if (MenuGui.Button(second, "HOLD THE FRONT", 18, model.CanCommand && units.Any(u => state.IsLand(u) && !u.HoldsFront)))
                {
                    isDrawingLine = false;
                    model.HoldFront(units.Where(u => state.IsLand(u)).Select(u => u.Id).ToList());
                }
                y += 52f;
                if (units.Any(state.IsLand))
                {
                    if (MenuGui.Button(new Rect(x, y, width, 46f), "TAKE LAND ON THEIR OWN", 18, model.CanCommand && units.Any(u => state.IsLand(u) && !u.IsConquering)))
                    {
                        isDrawingLine = false;
                        model.Conquer(units.Where(state.IsLand).Select(u => u.Id).ToList());
                    }
                    y += 52f;
                }
            }
            DrawDisband(model, units, x, ref y, width);
            y += 4f;
            DrawContents(model, units, x, ref y, width);
            Row(x, ref y, width, "Value", $"${units.Sum(state.GetStrength)} / ${units.Sum(u => state.DesignOf(u).Price)}");
            Row(x, ref y, width, "Upkeep", PerMinute(-units.Sum(state.GetUpkeep)));
            if (units.Any(state.IsLand))
            {
                float supply = units.Where(state.IsLand).Min(u => u.Supply);
                Row(x, ref y, width, units.Count > 1 ? "Lowest supplies" : "Supplies", $"{supply * 100f:0}%", supply < 1f ? MenuGui.YELLOW : (Color?)null);
            }
            y += 8f;

            // The planes on a carrier are not on the map.
            var rows = units.SelectMany(u => state.DesignOf(u).IsNaval ? new[] { u }.Concat(state.WingsOf(u)) : new[] { u }).Distinct().ToList();
            int clicked = DrawRows(state, rows, x, ref y, width, bottom, true);
            if (clicked != -1)
                SelectUnits(new[] { clicked });
        }

        /// <summary>
        /// Divisions of someone else. What they are up to is their secret.
        /// </summary>
        private void DrawInspected(StrategyModel model, float x, ref float y, float width, float bottom)
        {
            var state = model.State;
            var units = inspected.Select(state.GetUnit).OrderBy(u => u.Id).ToList();
            Text(x, ref y, width, units.Count == 1 ? state.NameOf(units[0]) : $"{units.Count} divisions", 26, TeamColor(units[0].Team));
            DrawContents(model, units, x, ref y, width);
            Row(x, ref y, width, "Value", $"${units.Sum(state.GetStrength)} / ${units.Sum(u => state.DesignOf(u).Price)}");
            y += 8f;
            if (units.Count == 1)
                return;
            int clicked = DrawRows(state, units, x, ref y, width, bottom, false);
            if (clicked == -1)
                return;
            inspected.Clear();
            inspected.Add(clicked);
        }

        private class Part
        {
            public string Role;
            public WeaponKind Weapon;
            public string Vehicle;
            public Color Color;
            public int Left, All;
        }

        /// <summary>
        /// What divisions are made of: a picture for each kind of soldier and vehicle, and how many of them are left.
        /// </summary>
        private static void DrawContents(StrategyModel model, List<StrategyUnit> units, float x, ref float y, float width)
        {
            var soldiers = new List<Part>();
            var vehicles = new List<Part>();
            foreach (var unit in units)
            {
                var design = model.State.DesignOf(unit);
                for (int i = 0; i < design.Soldiers.Count; i++)
                {
                    var group = design.Soldiers[i];
                    string role = Icons.GetRole(group, model.Arsenal, out _);
                    // Soldiers of several divisions are counted by what they do, as their weapons may differ.
                    var part = units.Count == 1 ? null : soldiers.Find(p => p.Role == role);
                    if (part == null)
                    {
                        part = new Part { Role = role, Color = DesignerView.GROUP_COLORS[soldiers.Count % DesignerView.GROUP_COLORS.Length] };
                        if (units.Count == 1)
                            part.Weapon = group.Weapons.Select(model.Arsenal.FindWeapon).FirstOrDefault(w => w != null);
                        soldiers.Add(part);
                    }
                    part.Left += unit.Soldiers[i];
                    part.All += group.Count;
                }
                for (int i = 0; i < design.Vehicles.Count; i++)
                {
                    string kind = design.Vehicles[i].Kind;
                    var part = vehicles.Find(p => p.Vehicle == kind);
                    if (part == null)
                        vehicles.Add(part = new Part { Vehicle = kind, Color = new Color(0.85f, 0.87f, 0.9f) });
                    part.Left += unit.Vehicles[i];
                    part.All += design.Vehicles[i].Count;
                }
            }
            DrawParts(model, soldiers, x, ref y, width);
            DrawParts(model, vehicles, x, ref y, width);
            y += 4f;
        }

        private static void DrawParts(StrategyModel model, List<Part> parts, float x, ref float y, float width)
        {
            const int COLUMNS = 3;
            const float GAP = 4f, HEIGHT = 40f;
            float cell = (width - GAP * (COLUMNS - 1)) / COLUMNS;
            for (int i = 0; i < parts.Count; i++)
            {
                var part = parts[i];
                var area = new Rect(x + i % COLUMNS * (cell + GAP), y + i / COLUMNS * (HEIGHT + GAP), cell, HEIGHT);
                MenuGui.Fill(area, new Color(1f, 1f, 1f, 0.06f));
                var color = part.Left > 0 ? part.Color : part.Color * new Color(1f, 1f, 1f, 0.3f);
                if (part.Vehicle != null)
                    Icons.Draw(new Rect(area.x + 6f, area.y + 6f, 62f, 28f), part.Vehicle, color);
                else
                {
                    Icons.Draw(new Rect(area.x + 6f, area.y + 9f, 22f, 22f), part.Role, color);
                    if (part.Weapon != null)
                        DesignerView.DrawWeapon(model, part.Weapon, new Rect(area.x + 32f, area.y + 8f, 40f, 24f));
                }
                MenuGui.Label(new Rect(area.x, area.y, area.width - 8f, area.height), $"{part.Left}/{part.All}", 17,
                    part.Left == 0 ? MenuGui.RED : part.Left < part.All ? MenuGui.YELLOW : MenuGui.TEXT, TextAnchor.MiddleRight);
            }
            y += (parts.Count + COLUMNS - 1) / COLUMNS * (HEIGHT + GAP);
        }

        /// <returns>the id of the one that was clicked, or -1</returns>
        private int DrawRows(StrategyState state, List<StrategyUnit> rows, float x, ref float y, float width, float bottom, bool hasStatus)
        {
            for (int i = 0; i < rows.Count; i++)
            {
                var unit = rows[i];
                // The last place tells how many don't fit.
                if (y + (i < rows.Count - 1 ? 88f : 62f) > bottom)
                {
                    MenuGui.Label(new Rect(x, y, width, 26f), $"and {rows.Count - i} more", 17, MenuGui.DIM);
                    break;
                }
                var row = new Rect(x, y, width, 58f);
                MenuGui.Fill(row, new Color(1f, 1f, 1f, 0.06f));
                MenuGui.Fill(new Rect(x + 6f, y + 11f, 48f, 36f), COUNTERS[unit.Team]);
                DivisionIcons.Draw(new Rect(x + 9f, y + 14f, 42f, 30f), state.DesignOf(unit), Color.white);
                MenuGui.Label(new Rect(x + 62f, hasStatus ? y + 4f : y, width - 70f, hasStatus ? 26f : 58f), Describe(state, unit), 17, MenuGui.TEXT);
                if (hasStatus)
                    MenuGui.Label(new Rect(x + 62f, y + 30f, width - 70f, 24f), GetStatus(state, unit), 16, MenuGui.DIM);
                if (rows.Count > 1 && MenuGui.Clickable(row))
                    return unit.Id;
                y += 62f;
            }
            return -1;
        }

        private static string GetStatus(StrategyState state, StrategyUnit unit)
        {
            if (state.DesignOf(unit).IsAir)
            {
                string place = unit.IsAboard ? "On a carrier" : "At its base";
                return unit.Repair > 0f ? $"In repair, {Mathf.CeilToInt(StrategyState.ToRealTime(unit.Repair))} s"
                    : unit.IsMoving ? "Flying"
                    : state.IsReadyToFly(unit) ? $"{place}, ready for battles"
                    : unit.IsGrounded ? $"{place}, stays out of battles" : $"{place}, needs pilots";
            }
            int cargo = state.CargoOf(unit).Count() + state.WingsOf(unit).Count();
            string carries = cargo > 0 ? $", carries {Count(cargo, "division", "divisions")}" : string.Empty;
            return (unit.Retreat > 0f ? $"Retreating, {Mathf.CeilToInt(StrategyState.ToRealTime(unit.Retreat))} s"
                : unit.Repair > 0f ? $"In repair, {Mathf.CeilToInt(StrategyState.ToRealTime(unit.Repair))} s"
                : unit.Boarding != -1 ? "Going on board"
                : unit.IsWaiting ? "Waiting for a convoy"
                : unit.IsConquering ? unit.IsMoving ? "Taking land" : "Found no more land to take"
                : unit.IsGuard ? "Guarding a convoy"
                : unit.Target != -1 ? state.IsInGroup(unit) ? "Attacking in a group" : "Attacking"
                : unit.HoldsFront ? unit.IsMoving ? "Moving to its place on the front" : "Holding the front"
                : unit.IsMoving ? state.IsInGroup(unit) ? "Moving in a group" : "Moving"
                : state.IsSupplying(unit) ? "Supplying troops" : "Waiting") + carries
                + (unit.Supply >= 1f ? string.Empty : !state.IsCutOff(unit) ? ", getting supplies"
                    : unit.Supply > 0f ? $", cut off, supplies for {Mathf.CeilToInt(StrategyState.ToRealTime(unit.Supply * StrategyState.SUPPLY_TIME))} s" : ", no supplies, losing soldiers");
        }

        private void DrawSelectedCity(StrategyModel model, float x, ref float y, float width, float bottom)
        {
            var state = model.State;
            var city = state.Cities[selectedCity];
            Text(x, ref y, width, city.Name, 28, MenuGui.TEXT);
            Row(x, ref y, width, "Owner", city.Owner == -1 ? "Nobody" : model.Players[city.Owner]);
            Row(x, ref y, width, "Income", PerMinute(city.Income));
            Row(x, ref y, width, "Harbor", city.IsCoastal ? "Yes" : "No");
            float hour = state.GetHour(city.Position.X);
            Row(x, ref y, width, "Local time", $"{(int)hour}:{(int)(hour * 6f) % 6}0{(StrategyState.IsNight(hour) ? ", night" : "")}");
            if (city.Owner != model.Team || model.Team == -1)
                return;

            if (city.Unrest > 0f)
                Row(x, ref y, width, "Can build in", Seconds(city.Unrest), MenuGui.YELLOW);
            y += 8f;
            if (city.Builds.Count > 0)
            {
                var build = city.Builds[0];
                var design = state.Designs[build.Design];
                float total = StrategyState.GetBuildTime(design);
                MenuGui.Fill(new Rect(x, y, width, 40f), new Color(1f, 1f, 1f, 0.06f));
                MenuGui.Fill(new Rect(x, y, width * Mathf.Clamp01(1f - build.Left / total), 40f), new Color(0.2f, 0.45f, 1f, 0.45f));
                string more = city.Builds.Count > 1 ? $" (+{city.Builds.Count - 1} more)" : string.Empty;
                MenuGui.Label(new Rect(x + 12f, y, width - 130f, 40f), $"{design.Name}, {Mathf.CeilToInt(StrategyState.ToRealTime(build.Left))} s{more}", 18, MenuGui.TEXT);
                if (MenuGui.Button(new Rect(x + width - 110f, y, 110f, 40f), "CANCEL", 17, model.CanCommand))
                {
                    model.CancelBuild(selectedCity);
                    return;
                }
                y += 50f;
            }

            MenuGui.Label(new Rect(x, y, width, 30f), "BUILD", 20, MenuGui.TEXT);
            y += 34f;
            var designs = model.Designs.Concat(model.OwnDesigns).ToList();
            var list = new Rect(x, y, width, Mathf.Max(60f, bottom - y));
            designScroll = MenuGui.BeginScroll(list, designScroll, designs.Count * 60f);
            float rowY = 0f;
            foreach (var design in designs)
            {
                string error = state.CheckBuild(model.Team, selectedCity, design) ?? design.Check(model.Arsenal);
                if (DrawDesign(new Rect(0f, rowY, width - 24f, 56f), design, error == null && model.CanCommand, price: state.GetBuildPrice(model.Team, design)))
                    model.Build(selectedCity, design);
                rowY += 60f;
            }
            MenuGui.EndScroll();
        }

        /// <returns>was it clicked?</returns>
        public static bool DrawDesign(Rect row, DivisionDesign design, bool enabled, bool isSelected = false, int price = -1)
        {
            bool previous = GUI.enabled;
            GUI.enabled = previous && enabled;
            var color = enabled ? MenuGui.TEXT : new Color(1f, 1f, 1f, 0.35f);
            MenuGui.Fill(row, isSelected ? new Color(0.2f, 0.45f, 1f, 0.5f) : new Color(1f, 1f, 1f, 0.06f));
            DivisionIcons.Draw(new Rect(row.x + 6f, row.y + 10f, 48f, 36f), design, color);
            MenuGui.Label(new Rect(row.x + 60f, row.y + 4f, row.width - 150f, 28f), design.Name, 20, color);
            // What it is made of.
            float x = row.x + 60f;
            var dim = color * new Color(1f, 1f, 1f, 0.7f);
            Icons.Draw(new Rect(x, row.y + 33f, 18f, 18f), "soldier", dim);
            MenuGui.Label(new Rect(x + 20f, row.y + 30f, 30f, 24f), design.SoldierCount.ToString(), 16, dim);
            x += 50f;
            foreach (var group in design.Vehicles)
            {
                if (x + 58f > row.xMax - 80f)
                    break;
                Icons.Draw(new Rect(x, row.y + 32f, 40f, 20f), group.Kind, dim);
                MenuGui.Label(new Rect(x + 43f, row.y + 30f, 16f, 24f), group.Count.ToString(), 16, dim);
                x += 62f;
            }
            MenuGui.Label(new Rect(row.xMax - 90f, row.y, 80f, row.height), $"${(price == -1 ? design.Price : price)}", 20, enabled ? MenuGui.YELLOW : color, TextAnchor.MiddleRight);
            bool clicked = MenuGui.Clickable(row);
            GUI.enabled = previous;
            return clicked;
        }

        private void DrawSetup(StrategyModel model, Rect area)
        {
            float x = area.x + 24f;
            float width = area.width - 48f;
            float y = 24f;
            model.UseWorkshopMaps = MenuGui.Toggle(new Rect(x, y, width, 50f), "USE WORKSHOP MAPS TOO", model.UseWorkshopMaps);
            y += 60f;
            model.UseFog = MenuGui.Toggle(new Rect(x, y, width, 50f), "FOG OF WAR", model.UseFog);
            y += 70f;
            if (isHelpOpen)
                DrawHelp(model, x, ref y, width);

            float bottom = area.yMax - 18f;
            if (BottomButton(x, ref bottom, width, "BACK TO THE LOBBY"))
                model.Hide();
            if (BottomButton(x, ref bottom, width, "MY DIVISIONS"))
                Designer.Open(model);
            if (model.HasSave && BottomButton(x, ref bottom, width, "LOAD A GAME"))
                Saves.Open(model.Saves);
            if (model.HasSave && BottomButton(x, ref bottom, width, "CONTINUE THE LAST GAME"))
            {
                model.ContinueGame();
                return;
            }
            if (BottomButton(x, ref bottom, width, model.HasSave ? "START A NEW GAME" : "START", true, START_BUTTON))
                model.StartGame();
        }

        #endregion

        #region Dialogs

        private void DrawBattle(StrategyModel model)
        {
            var state = model.State;
            var battle = state.Battle;
            if (battle.IsResolving)
            {
                if (battle.Simulation != null && battleView.Draw(model, battle.Simulation))
                    model.SkipResolving();
                return;
            }
            string Missing(int team)
            {
                int missing = battle.Units[team].Sum(x => state.GetUnit(x).SoldierCount) - state.CountBattleSoldiers(team);
                return missing > 0 ? $", and {missing} who stay behind without supplies" : string.Empty;
            }
            string Side(int team) => $"{TEAMS[team]} ({model.Players[team]}): {state.CountBattleSoldiers(team)} soldiers{Missing(team)}\n"
                + string.Join(", ", battle.Units[team].Select(state.GetUnit).GroupBy(state.NameOf).Select(x => x.Count() > 1 ? $"{x.Count()} x {x.Key}" : x.Key).ToArray());
            string text = $"{model.Players[battle.Attacker]} attacks.\n\n{Side(0)}\n\n{Side(1)}\n\nMap: {battle.MapName}{(battle.IsNight ? ", at night" : "")}\n\n"
                + (model.IsHost ? "Fight in it yourself, or only watch it. Your friends always fight. Nobody gets reinforcements. If you leave it early, you come back here and can start it again.\n\nAuto resolve lets the computer fight it on a small map, while everyone watches. The stronger side usually wins."
                    : "You fight in this battle. It starts as soon as the host is ready. The host can also let the computer fight it.");
            string title = $"BATTLE: {battle.Place.ToUpperInvariant()}";

            if (!model.IsHost)
            {
                // Everyone goes along, so there is nothing to choose.
                MenuGui.Dialog(title, text);
                return;
            }
            switch (MenuGui.Dialog(title, text, "OTHER MAP", "AUTO RESOLVE", "SPECTATE", "FIGHT"))
            {
                case 0: model.ChangeMap(); break;
                case 1: model.AutoResolve(); break;
                case 2: model.Spectate(); break;
                case 3: model.Fight(); break;
            }
        }

        private static void DrawWinner(StrategyModel model)
        {
            int winner = model.State.Winner;
            string text = (model.State.IsSurrender ? $"{model.Players[1 - winner]} surrendered" : $"{model.Players[1 - winner]} has no cities left")
                + $" after {Mathf.Max(1, (int)(StrategyState.ToRealTime(model.State.Time) / 60f))} minutes.";
            var buttons = model.IsHost ? new[] { "TO THE LOBBY", "PLAY AGAIN" } : new[] { "TO THE LOBBY" };
            int clicked = MenuGui.Dialog($"{TEAMS[winner]} WINS", text, buttons);
            if (clicked == 1)
                model.OpenSetup();
            else if (clicked == 0 && model.IsHost)
                model.Leave();
            else if (clicked == 0)
                model.Hide();
        }

        #endregion
    }
}
