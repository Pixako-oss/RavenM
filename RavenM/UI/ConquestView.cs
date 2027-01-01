using System;
using System.Collections.Generic;
using System.Linq;
using RavenM.Conquest;
using UnityEngine;

namespace RavenM.UI
{
    /// <summary>
    /// What the Conquest screen shows and does. Has no part in how the game is synced, so that it can also be drawn
    /// outside of the game.
    /// </summary>
    public class ConquestModel
    {
        /// <summary>
        /// The running game, or the board that is offered in the setup.
        /// </summary>
        public ConquestState State;
        public bool IsSetup;
        public bool IsHost;
        public bool HasSave;

        /// <summary>
        /// The team that this player moves, or -1 if they only watch.
        /// </summary>
        public int Team = -1;

        /// <summary>
        /// A move was sent, but the host has not answered yet.
        /// </summary>
        public bool IsWaiting;
        public string Error = string.Empty;
        public string[] Players = { string.Empty, string.Empty };

        public Action Hide, Leave, EndTurn, Fight, AutoResolve, ChangeMap;
        public readonly SavesModel Saves = new SavesModel();
        public Action NewBoard, StartGame, ContinueGame, OpenSetup;
        public Action<int> Recruit;
        public Action<int, int, int> Move;

        public bool CanMove => !IsSetup && !IsWaiting && Team != -1 && State.IsWaitingForMove && State.Turn == Team;
    }

    /// <summary>
    /// Draws the board of the classic Conquest.
    /// </summary>
    public class ConquestView
    {
        private const float SIDEBAR_WIDTH = 460f;
        private const int LAND_ROWS = 480;
        private const float PIP = 22f;
        private const float PLATE_WIDTH = 86f;
        private const float PLATE_HEIGHT = 34f;

        private static readonly Color BACKGROUND = new Color(0.07f, 0.1f, 0.13f, 1f);
        private static readonly Color ATTACK = new Color(1f, 0.45f, 0.2f);
        private static readonly Color32 SEA = new Color32(24, 40, 54, 255);
        private static readonly Color32 COAST = new Color32(66, 92, 108, 255);
        private static readonly Color32[] LAND = { new Color32(112, 116, 92, 255), new Color32(58, 82, 136, 255), new Color32(138, 66, 58, 255) };
        private static readonly string[] TEAMS = { "BLUE", "RED" };

        private int selected = -1;
        private int target = -1;
        private int count;
        private bool confirmLeave;
        public readonly SavesView Saves = new SavesView();

        private Texture2D texture;
        private ConquestLandscape landscape;
        private byte[] shades;
        private Color32[] pixels;
        private int shownSeed;
        private string shownOwners;
        private EarthMap earth;

        private static Color TeamColor(int team) => team == 0 ? MenuGui.BLUE : team == 1 ? MenuGui.RED : MenuGui.DIM;

        public void ClearSelection()
        {
            selected = target = -1;
            count = 0;
        }

        public void Reset()
        {
            ClearSelection();
            confirmLeave = false;
            Saves.Close();
        }

        public void Draw(ConquestModel model)
        {
            var state = model.State;
            Validate(model);

            MenuGui.Fill(new Rect(0f, 0f, MenuGui.Width, MenuGui.Height), BACKGROUND);
            if (Saves.IsOpen)
            {
                Saves.Draw();
                return;
            }
            MenuGui.Label(new Rect(40f, 16f, 1000f, 70f), model.IsSetup ? "CLASSIC CONQUEST" : $"CLASSIC CONQUEST - ROUND {state.Round}", 46, MenuGui.TEXT);

            // Leaves some space below for the chat.
            DrawMap(model, new Rect(40f, 96f, MenuGui.Width - SIDEBAR_WIDTH - 80f, MenuGui.Height - 286f));

            var sidebar = new Rect(MenuGui.Width - SIDEBAR_WIDTH, 0f, SIDEBAR_WIDTH, MenuGui.Height);
            MenuGui.Fill(sidebar, MenuGui.PANEL);
            if (model.IsSetup)
                DrawSetup(model, sidebar);
            else
                DrawSidebar(model, sidebar);

            if (!model.IsSetup && state.Winner != -1)
                DrawWinner(model);
            else if (!model.IsSetup && state.Battle != null)
                DrawBattle(model);
        }

        /// <summary>
        /// The board may have changed since something was selected.
        /// </summary>
        private void Validate(ConquestModel model)
        {
            var point = model.State.Get(selected);
            if (selected != -1 && (!model.CanMove || point == null || point.Owner != model.Team))
                ClearSelection();
            if (selected == -1)
                return;
            count = Mathf.Clamp(count, Math.Min(1, point.Movable), point.Movable);
            if (target != -1 && model.State.CheckMove(model.Team, selected, target, count) != null)
                target = -1;
        }

        #region Map

        private void DrawMap(ConquestModel model, Rect area)
        {
            var state = model.State;
            float scale = Mathf.Min(area.width / state.Width, area.height);
            var map = new Rect(area.center.x - state.Width * scale / 2f, area.y, state.Width * scale, scale);

            var positions = new Vector2[state.Points.Count];
            for (int i = 0; i < positions.Length; i++)
            {
                var point = state.Points[i];
                positions[i] = new Vector2(map.x + point.X * scale, map.y + point.Y * scale);
                var city = state.Settings.IsEarth ? EarthBoard.Find(point.City) : null;
                if (city != null)
                    positions[i] += new Vector2(city.OffsetX, city.OffsetY);
            }

            if (Event.current.type == EventType.Repaint)
            {
                if (state.Settings.IsEarth)
                    MenuGui.Texture(map, (earth ??= new EarthMap()).GetTexture(state.Points), Color.white);
                else
                    MenuGui.Texture(map, GetTexture(state), Color.white);

                for (int i = 0; i < state.Points.Count; i++)
                {
                    foreach (int link in state.Points[i].Links)
                    {
                        if (link < i)
                            continue;
                        bool isSea = state.Points[i].SeaLinks.Contains(link);
                        Connect(map, positions[i], positions[link], state.Settings.IsEarth, (from, to) =>
                        {
                            if (isSea)
                                Dashes(from, to, new Color(0.7f, 0.85f, 1f, 0.6f));
                            else
                                MenuGui.Line(from, to, 3f, new Color(0f, 0f, 0f, state.Settings.IsEarth ? 0.55f : 0.4f));
                        });
                    }
                }

                int source = state.Battle?.From ?? selected;
                int destination = state.Battle?.To ?? target;
                if (!model.IsSetup && source != -1 && destination != -1)
                {
                    var color = state.Battle != null || state.IsAttack(model.Team, destination) ? ATTACK : MenuGui.YELLOW;
                    Connect(map, positions[source], positions[destination], state.Settings.IsEarth, (from, to) => MenuGui.Line(from, to, 7f, color));
                }

                if (state.Settings.IsEarth)
                    DrawCities(state, map, scale, positions);
            }

            for (int i = 0; i < state.Points.Count; i++)
                DrawPoint(model, i, positions[i]);
        }

        /// <summary>
        /// Draw the way between two points. On the Earth, the shorter one may leave the map on one side and come back on the other.
        /// </summary>
        private static void Connect(Rect map, Vector2 from, Vector2 to, bool isRound, Action<Vector2, Vector2> draw)
        {
            if (!isRound || Mathf.Abs(to.x - from.x) <= map.width / 2f)
            {
                draw(from, to);
                return;
            }

            if (from.x > to.x)
            {
                var other = from;
                from = to;
                to = other;
            }
            // The left one goes to the left edge.
            float left = from.x - map.x, right = map.xMax - to.x;
            float y = Mathf.Lerp(from.y, to.y, left / (left + right));
            draw(from, new Vector2(map.x, y));
            draw(new Vector2(map.xMax, y), to);
        }

        /// <summary>
        /// Mark where the cities really are, unless their units are drawn right there.
        /// </summary>
        private static void DrawCities(ConquestState state, Rect map, float scale, Vector2[] positions)
        {
            for (int i = 0; i < positions.Length; i++)
            {
                var place = new Vector2(map.x + state.Points[i].X * scale, map.y + state.Points[i].Y * scale);
                if (Mathf.Abs(place.x - positions[i].x) < PLATE_WIDTH / 2f && Mathf.Abs(place.y - positions[i].y) < PLATE_HEIGHT / 2f)
                    continue;
                MenuGui.Line(place, positions[i], 2f, new Color(1f, 1f, 1f, 0.8f));
                MenuGui.Fill(new Rect(place.x - 5f, place.y - 5f, 10f, 10f), Color.black);
                MenuGui.Fill(new Rect(place.x - 3f, place.y - 3f, 6f, 6f), Color.white);
            }
        }

        private static void Dashes(Vector2 from, Vector2 to, Color color)
        {
            const float length = 12f;
            float distance = Vector2.Distance(from, to);
            var step = (to - from) / distance;
            for (float position = 0f; position < distance; position += length * 2f)
                MenuGui.Line(from + step * position, from + step * Mathf.Min(distance, position + length), 3f, color);
        }

        private void DrawPoint(ConquestModel model, int index, Vector2 center)
        {
            var state = model.State;
            var point = state.Points[index];
            var plate = new Rect(center.x - PLATE_WIDTH / 2f, center.y - PLATE_HEIGHT / 2f, PLATE_WIDTH, PLATE_HEIGHT);
            bool isTarget = selected != -1 && selected != index && state.CheckMove(model.Team, selected, index, count) == null;

            var outline = index == selected || index == target ? Color.white
                : !isTarget ? Color.clear
                : state.IsAttack(model.Team, index) ? ATTACK : MenuGui.YELLOW;
            if (outline.a > 0f)
                MenuGui.Fill(Expand(plate, 4f), outline);
            MenuGui.Fill(plate, new Color(0.05f, 0.05f, 0.06f, 0.92f));

            // One mark for each unit. Those that can't move any more this turn are darker.
            for (int i = 0; i < ConquestState.MAX_UNITS; i++)
            {
                var pip = new Rect(plate.x + 6f + i * (PIP + 4f), plate.y + 6f, PIP, PIP);
                var color = i >= point.Units ? new Color(1f, 1f, 1f, 0.08f)
                    : point.Owner == state.Turn && !model.IsSetup && i >= point.Movable ? TeamColor(point.Owner) * new Color(0.5f, 0.5f, 0.5f, 1f)
                    : TeamColor(point.Owner);
                MenuGui.Fill(pip, color);
                if (index == selected && i < count)
                    MenuGui.Fill(Expand(pip, -7f), Color.white);
            }

            if (point.Headquarters != -1 || point.IsCamp)
            {
                var tag = new Rect(center.x - 34f, plate.y - 26f, 68f, 22f);
                MenuGui.Fill(tag, point.IsCamp ? new Color(0.75f, 0.55f, 0.1f) : TeamColor(point.Headquarters));
                MenuGui.Label(tag, point.IsCamp ? "CAMP" : "HQ", 16, MenuGui.TEXT, TextAnchor.MiddleCenter);
            }
            var label = new Rect(center.x - 100f, plate.yMax + 3f, 200f, 24f);
            MenuGui.Label(new Rect(label.x + 1.5f, label.y + 1.5f, label.width, label.height), point.Name, 18, new Color(0f, 0f, 0f, 0.9f), TextAnchor.UpperCenter);
            MenuGui.Label(label, point.Name, 18, MenuGui.TEXT, TextAnchor.UpperCenter);

            if (model.CanMove && MenuGui.Clickable(plate))
                OnClick(model, index, isTarget);
        }

        private void OnClick(ConquestModel model, int index, bool isTarget)
        {
            var state = model.State;
            var point = state.Points[index];
            if (isTarget)
            {
                // Attacks can't be taken back, so they need another click.
                if (state.IsAttack(model.Team, index) && target != index)
                    target = index;
                else
                    Send(model, index);
                return;
            }

            if (index == selected)
            {
                // Each click leaves one more behind.
                if (--count <= 0)
                    ClearSelection();
                return;
            }

            ClearSelection();
            if (point.Owner == model.Team && (point.Movable > 0 || state.CanRecruit(model.Team, index)))
            {
                selected = index;
                count = point.Movable;
            }
        }

        private void Send(ConquestModel model, int to)
        {
            int from = selected, units = count;
            ClearSelection();
            model.Move(from, to, units);
        }

        private static Rect Expand(Rect rect, float amount)
        {
            return new Rect(rect.x - amount, rect.y - amount, rect.width + amount * 2f, rect.height + amount * 2f);
        }

        /// <summary>
        /// Paint the land in the colors of its owners. The shape only has to be found once for each board.
        /// </summary>
        private Texture2D GetTexture(ConquestState state)
        {
            bool isNew = texture == null || landscape == null || shownSeed != state.Seed;
            string owners = string.Join(",", state.Points.Select(x => x.Owner.ToString()).ToArray());
            if (!isNew && owners == shownOwners)
                return texture;

            if (isNew)
            {
                landscape = new ConquestLandscape(state.Seed, state.Points, LAND_ROWS);
                shades = CreateShades(landscape);
                pixels = new Color32[landscape.Regions.Length];
                if (texture == null)
                    texture = new Texture2D(landscape.Columns, landscape.Rows, TextureFormat.RGBA32, false)
                    {
                        hideFlags = HideFlags.HideAndDontSave,
                        wrapMode = TextureWrapMode.Clamp,
                    };
            }
            shownSeed = state.Seed;
            shownOwners = owners;

            for (int row = 0; row < landscape.Rows; row++)
            {
                for (int column = 0; column < landscape.Columns; column++)
                {
                    int index = row * landscape.Columns + column;
                    byte region = landscape.Regions[index];
                    var color = region != ConquestLandscape.SEA ? LAND[state.Points[region].Owner + 1] : shades[index] == COAST_SHADE ? COAST : SEA;
                    int shade = region == ConquestLandscape.SEA ? 128 : shades[index];
                    // Unity starts at the bottom.
                    pixels[(landscape.Rows - 1 - row) * landscape.Columns + column] = new Color32(
                        (byte)Math.Min(255, color.r * shade / 128), (byte)Math.Min(255, color.g * shade / 128), (byte)Math.Min(255, color.b * shade / 128), 255);
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply();
            return texture;
        }

        private const byte COAST_SHADE = 1;

        /// <summary>
        /// How bright each spot is, where 128 is normal. Borders are dark, and the sea next to the land is marked.
        /// </summary>
        private static byte[] CreateShades(ConquestLandscape land)
        {
            var shades = new byte[land.Regions.Length];
            for (int row = 0; row < land.Rows; row++)
            {
                for (int column = 0; column < land.Columns; column++)
                {
                    int index = row * land.Columns + column;
                    byte region = land.Regions[index];
                    bool isBorder = false, isCoast = false;
                    for (int y = Math.Max(0, row - 2); y <= Math.Min(land.Rows - 1, row + 2); y++)
                    {
                        for (int x = Math.Max(0, column - 2); x <= Math.Min(land.Columns - 1, column + 2); x++)
                        {
                            byte other = land.Regions[y * land.Columns + x];
                            isCoast |= other != region && (other == ConquestLandscape.SEA || region == ConquestLandscape.SEA);
                            isBorder |= other != region && Math.Abs(x - column) < 2 && Math.Abs(y - row) < 2;
                        }
                    }

                    if (region == ConquestLandscape.SEA)
                        shades[index] = isCoast ? COAST_SHADE : (byte)0;
                    else if (isBorder)
                        shades[index] = 60;
                    else
                    {
                        // Hills, lit from the top left.
                        float px = column / (float)land.Rows * 14f, py = row / (float)land.Rows * 14f;
                        float slope = Height(land, px + 0.25f, py + 0.25f) - Height(land, px, py);
                        shades[index] = (byte)Math.Max(95, Math.Min(165, 128 + slope * 85f));
                    }
                }
            }
            return shades;
        }

        private static float Height(ConquestLandscape land, float x, float y)
        {
            return land.Noise(x, y, 7) + land.Noise(x * 2.7f, y * 2.7f, 8) * 0.35f;
        }

        #endregion

        #region Sidebar

        private static void Text(float x, ref float y, float width, string text, int size, Color color)
        {
            float height = MenuGui.TextHeight(text, size, width) + 4f;
            MenuGui.Label(new Rect(x, y, width, height), text, size, color, TextAnchor.UpperLeft, wrap: true);
            y += height + 8f;
        }

        private static bool Button(float x, ref float y, float width, string text, bool enabled = true, Color? color = null)
        {
            y += 62f;
            return MenuGui.Button(new Rect(x, y - 62f, width, 54f), text, 24, enabled, color);
        }

        private void DrawSidebar(ConquestModel model, Rect area)
        {
            var state = model.State;
            float x = area.x + 30f;
            float width = area.width - 60f;
            float y = 24f;

            string status = state.Winner != -1 ? $"{TEAMS[state.Winner]} HAS WON"
                : state.Battle != null ? "A battle is about to start."
                : state.Turn == model.Team ? (model.IsWaiting ? "Waiting for the host..." : "It is your turn.")
                : $"{model.Players[state.Turn]} is moving.";
            Text(x, ref y, width, status, 28, MenuGui.TEXT);

            for (int team = 0; team < 2; team++)
            {
                MenuGui.Fill(new Rect(x, y, width, 62f), new Color(0f, 0f, 0f, state.Turn == team ? 0.6f : 0.3f));
                MenuGui.Fill(new Rect(x, y, 6f, 62f), TeamColor(team));
                MenuGui.Label(new Rect(x + 20f, y + 4f, width - 30f, 28f), model.Players[team] + (team == model.Team ? " (you)" : ""), 22, MenuGui.TEXT);
                MenuGui.Label(new Rect(x + 20f, y + 32f, width - 30f, 26f),
                    $"{state.Points.Count(p => p.Owner == team)} points, {state.Points.Where(p => p.Owner == team).Sum(p => p.Units)} units, +{state.GetIncome(team)} each turn", 18, MenuGui.DIM);
                y += 70f;
            }
            y += 8f;

            if (model.CanMove)
                DrawMoves(model, x, ref y, width);
            if (model.Error != string.Empty)
                Text(x, ref y, width, model.Error, 20, MenuGui.YELLOW);

            float bottom = area.yMax - 24f;
            if (MenuGui.Button(new Rect(x, bottom - 54f, width, 54f), "BACK TO THE LOBBY", 24))
                model.Hide();
            bottom -= 62f;
            if (model.IsHost)
            {
                if (MenuGui.Button(new Rect(x, bottom - 54f, width, 54f), confirmLeave ? "SURE? IT WILL BE SAVED" : "STOP THIS GAME", 24))
                {
                    bool isSure = confirmLeave;
                    confirmLeave = !confirmLeave;
                    if (isSure)
                        model.Leave();
                }
                bottom -= 62f;
                if (MenuGui.Button(new Rect(x, bottom - 54f, width, 54f), "SAVE OR LOAD", 24))
                    Saves.Open(model.Saves);
                bottom -= 62f;
            }

            const string legend = "Take the enemy HQ to win. Recruits go to your HQ and to camps, and each camp adds one more recruit every turn.";
            float height = MenuGui.TextHeight(legend, 18, width) + 4f;
            if (bottom - height > y)
                MenuGui.Label(new Rect(x, bottom - height, width, height), legend, 18, MenuGui.DIM, TextAnchor.UpperLeft, wrap: true);
            bottom -= height + 12f;

            // As many of the latest events as there is space for.
            for (int i = state.Log.Count - 1; i >= 0 && bottom - 26f > y; i--)
            {
                bottom -= 26f;
                MenuGui.Label(new Rect(x, bottom, width, 26f), state.Log[i], 18, i == state.Log.Count - 1 ? MenuGui.TEXT : MenuGui.DIM);
            }
        }

        private void DrawMoves(ConquestModel model, float x, ref float y, float width)
        {
            var state = model.State;
            int recruits = state.Recruits[model.Team];
            Text(x, ref y, width, $"Recruits to place: {recruits}", 22, recruits > 0 ? MenuGui.YELLOW : MenuGui.DIM);

            if (selected == -1)
            {
                Text(x, ref y, width, "Click one of your points to pick up its units, then click where they should go. Click it again to leave some behind.", 20, MenuGui.DIM);
            }
            else
            {
                var point = state.Points[selected];
                Text(x, ref y, width, point.Name, 26, MenuGui.TEXT);
                if (point.Movable > 0)
                {
                    MenuGui.Label(new Rect(x, y, width - 130f, 48f), $"Move {count} of {point.Units}", 22, MenuGui.TEXT);
                    if (MenuGui.Button(new Rect(x + width - 120f, y, 56f, 48f), "-", 28, count > 1))
                        count--;
                    if (MenuGui.Button(new Rect(x + width - 56f, y, 56f, 48f), "+", 28, count < point.Movable))
                        count++;
                    y += 60f;
                }
                if (target != -1)
                {
                    if (Button(x, ref y, width, $"ATTACK WITH {count} AGAINST {state.GetDefenders(target)}", true, new Color(0.6f, 0.2f, 0.08f)))
                    {
                        Send(model, target);
                        return;
                    }
                }
                if (state.CanRecruit(model.Team, selected) && Button(x, ref y, width, "RECRUIT HERE"))
                {
                    int place = selected;
                    ClearSelection();
                    model.Recruit(place);
                    return;
                }
            }

            if (Button(x, ref y, width, "END TURN"))
            {
                ClearSelection();
                model.EndTurn();
            }
        }

        #endregion

        #region Dialogs

        private static void DrawBattle(ConquestModel model)
        {
            var battle = model.State.Battle;
            int attacker = battle.Attacker;
            int soldiers = model.State.Settings.SoldiersPerUnit;
            string text = $"{model.Players[attacker]} attacks with {Units(battle.Units[attacker])} against {Units(battle.Units[1 - attacker])}.\n\n"
                + $"Map: {battle.MapName}\n"
                + $"Soldiers: {battle.Units[0] * soldiers} blue, {battle.Units[1] * soldiers} red\n\n"
                + (model.IsHost ? "Everyone in the lobby joins the fight. If you leave it early, you come back here and can start it again."
                    : "The host can start the fight or let chance decide it. You will join it automatically.");
            string title = $"BATTLE FOR {model.State.Points[battle.To].Name.ToUpperInvariant()}";

            if (!model.IsHost)
            {
                if (MenuGui.Dialog(title, text, "TO THE LOBBY") == 0)
                    model.Hide();
                return;
            }

            switch (MenuGui.Dialog(title, text, "OTHER MAP", "AUTO-RESOLVE", "FIGHT"))
            {
                case 0: model.ChangeMap(); break;
                case 1: model.AutoResolve(); break;
                case 2: model.Fight(); break;
            }
        }

        private static string Units(int count) => count == 1 ? "1 unit" : $"{count} units";

        private static void DrawWinner(ConquestModel model)
        {
            int winner = model.State.Winner;
            string text = $"{model.Players[winner]} took the enemy headquarters after {model.State.Round} rounds.";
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

        #region Setup

        private static readonly int[] SIZES = { 10, 16, 24 };
        private static readonly string[] BOARD_NAMES = { "EARTH", "SMALL", "MEDIUM", "LARGE" };
        private static readonly string[] LENGTH_NAMES = { "SHORT", "NORMAL", "LONG", "EPIC" };

        private void DrawSetup(ConquestModel model, Rect area)
        {
            var settings = model.State.Settings;
            float x = area.x + 30f;
            float width = area.width - 60f;
            float y = 24f;

            Text(x, ref y, width, "Move your units from point to point and take the enemy HQ. Every fight is an Instant Action battle, and more units mean more soldiers.", 20, MenuGui.DIM);
            y += 8f;

            int board = settings.IsEarth ? 0 : Array.IndexOf(SIZES, settings.Points) + 1;
            int chosen = Choice(x, ref y, width, "BOARD", BOARD_NAMES, board);
            if (chosen != board)
            {
                settings.IsEarth = chosen == 0;
                if (chosen > 0)
                    settings.Points = SIZES[chosen - 1];
                model.NewBoard();
                return;
            }
            Text(x, ref y, width, settings.IsEarth ? "20 cities of the world. The headquarters and camps are different each time." : "Random land with random points.", 18, MenuGui.DIM);

            MenuGui.Label(new Rect(x, y, width, 32f), $"SOLDIERS IN EACH UNIT: {settings.SoldiersPerUnit}", 22, MenuGui.TEXT);
            settings.SoldiersPerUnit = Mathf.RoundToInt(MenuGui.Slider(new Rect(x, y + 34f, width, 34f), settings.SoldiersPerUnit,
                ConquestSettings.MIN_SOLDIERS, ConquestSettings.MAX_SOLDIERS, 1f));
            y += 84f;

            settings.BattleLength = Choice(x, ref y, width, "BATTLE LENGTH", LENGTH_NAMES, settings.BattleLength);
            settings.UseWorkshopMaps = MenuGui.Toggle(new Rect(x, y, width, 50f), "USE WORKSHOP MAPS TOO", settings.UseWorkshopMaps);
            y += 66f;
            Text(x, ref y, width, "Weapons and vehicles are those of your Instant Action setup. If no friend is on the red side, the computer plays it.", 18, MenuGui.DIM);

            float bottom = area.yMax - 24f;
            if (MenuGui.Button(new Rect(x, bottom - 54f, width, 54f), "BACK TO THE LOBBY", 24))
                model.Hide();
            bottom -= 62f;
            if (MenuGui.Button(new Rect(x, bottom - 54f, width, 54f), "START", 24, color: new Color(0.12f, 0.35f, 0.14f)))
            {
                model.StartGame();
                return;
            }
            bottom -= 62f;
            if (MenuGui.Button(new Rect(x, bottom - 54f, width, 54f), "OTHER BOARD", 24))
                model.NewBoard();
            bottom -= 62f;
            if (model.HasSave && MenuGui.Button(new Rect(x, bottom - 54f, width, 54f), "LOAD A GAME", 24))
                Saves.Open(model.Saves);
            bottom -= 62f;
            if (model.HasSave && MenuGui.Button(new Rect(x, bottom - 54f, width, 54f), "CONTINUE THE LAST GAME", 24))
                model.ContinueGame();
        }

        private static int Choice(float x, ref float y, float width, string title, string[] options, int selected)
        {
            MenuGui.Label(new Rect(x, y, width, 32f), title, 22, MenuGui.TEXT);
            float each = (width - 6f * (options.Length - 1)) / options.Length;
            for (int i = 0; i < options.Length; i++)
            {
                if (MenuGui.Button(new Rect(x + i * (each + 6f), y + 36f, each, 46f), options[i], 18, color: i == selected ? new Color(0.2f, 0.45f, 1f, 0.6f) : (Color?)null))
                    selected = i;
            }
            y += 98f;
            return selected;
        }

        #endregion
    }
}
