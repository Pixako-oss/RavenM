using System;
using System.Collections.Generic;
using System.Linq;
using Steamworks;
using RavenM.UI;
using UnityEngine;

namespace RavenM
{
    /// <summary>
    /// Shows the host's campaign board in the main menu, and lets the enemy player move on it.
    /// </summary>
    public class CampaignBoardUI : MonoBehaviour
    {
        private const float NODE_SIZE = 64f;
        private const float SIDEBAR_WIDTH = 460f;

        private static readonly Color BACKGROUND = new Color(0.07f, 0.09f, 0.11f, 1f);
        private static readonly Color LINK = new Color(1f, 1f, 1f, 0.25f);
        private static readonly Color HOST_COLOR = new Color(0.25f, 0.5f, 0.95f);
        private static readonly Color ENEMY_COLOR = new Color(0.85f, 0.25f, 0.2f);
        private static readonly Color NEUTRAL_COLOR = new Color(0.45f, 0.45f, 0.45f);
        private static readonly Color REACHABLE_COLOR = new Color(1f, 0.85f, 0.3f);

        /// <summary>
        /// Can be toggled in the lobby.
        /// </summary>
        public static bool isVisible = true;

        private CampaignBoardSnapshot shownSnapshot;
        private CampaignBoardMap map;
        private bool wasOurTurn;

        // One entry for each selected unit.
        private readonly List<int> selected = new List<int>();
        private int target;

        public static bool IsAvailable
        {
            get
            {
                var lobby = LobbySystem.instance;
                return lobby != null && lobby.InLobby && lobby.LobbyDataReady && !lobby.IsLobbyOwner
                    && CampaignBoardSync.Received != null && !Conquest.ConquestState.IsConquest(CampaignBoardSync.Received.Board)
                    && !Strategy.StrategyState.IsStrategy(CampaignBoardSync.Received.Board)
                    && GameManager.instance != null && GameManager.IsInMainMenu()
                    && lobby.GetLobbyData(CampaignBattle.LOBBYDATA_STATE) == CampaignBattle.LOBBYDATA_STATE_BOARD;
            }
        }

        public static bool IsShown => isVisible && IsAvailable && instance.map != null;

        private static CampaignBoardUI instance;

        private void Awake()
        {
            instance = this;
        }

        private void Update()
        {
            bool available = IsAvailable;
            bool isOurTurn = available && CampaignBoardSync.IsOurTurn;

            if (isOurTurn && !wasOurTurn)
                isVisible = true;
            wasOurTurn = isOurTurn;

            if (available && shownSnapshot != CampaignBoardSync.Received)
                Refresh();

            if (!isOurTurn)
                ClearSelection();
        }

        private void Refresh()
        {
            shownSnapshot = CampaignBoardSync.Received;
            try
            {
                map = new CampaignBoardMap(shownSnapshot.Board);
            }
            catch (Exception e)
            {
                Plugin.logger.LogError($"Cannot show the campaign board: {e}");
                map = null;
            }

            // Keep the selection only as far as it still makes sense.
            if (map == null || selected.GroupBy(x => x).Any(x => map.Get(x.Key) == null || map.Get(x.Key).Movable < x.Count()))
                ClearSelection();
        }

        private void ClearSelection()
        {
            selected.Clear();
            target = 0;
        }

        private void OnGUI()
        {
            if (!IsShown)
                return;

            // Behind the chat and the lobby messages.
            GUI.depth = 10;

            MenuGui.Fill(new Rect(0f, 0f, MenuGui.Width, MenuGui.Height), BACKGROUND);
            MenuGui.Label(new Rect(40f, 20f, 900f, 70f), $"CONQUEST - ROUND {map.Round}", 48, MenuGui.TEXT);

            bool isOurTurn = CampaignBoardSync.IsOurTurn && !CampaignBoardSync.IsWaitingForMove;
            // Leaves some space below for the chat.
            DrawMap(new Rect(120f, 140f, MenuGui.Width - SIDEBAR_WIDTH - 240f, MenuGui.Height - 330f), isOurTurn);
            DrawSidebar(new Rect(MenuGui.Width - SIDEBAR_WIDTH, 0f, SIDEBAR_WIDTH, MenuGui.Height), isOurTurn);
        }

        private void DrawMap(Rect area, bool isOurTurn)
        {
            if (map.Territories.Count == 0)
                return;

            float minX = map.Territories.Min(t => t.X), maxX = map.Territories.Max(t => t.X);
            float minY = map.Territories.Min(t => t.Y), maxY = map.Territories.Max(t => t.Y);
            float scale = Mathf.Min(area.width / Mathf.Max(1f, maxX - minX), area.height / Mathf.Max(1f, maxY - minY));

            Vector2 Position(CampaignTerritory territory)
            {
                return area.center + new Vector2(
                    territory.X - (minX + maxX) / 2f,
                    // The screen's Y axis points down.
                    (minY + maxY) / 2f - territory.Y) * scale;
            }

            foreach (var territory in map.Territories)
            {
                foreach (int link in territory.Links)
                {
                    if (link > territory.Index && map.Get(link) != null)
                        MenuGui.Line(Position(territory), Position(map.Get(link)), 4f, LINK);
                }
            }

            foreach (int index in selected.Distinct())
            {
                if (target != 0)
                    MenuGui.Line(Position(map.Get(index)), Position(map.Get(target)), 5f, REACHABLE_COLOR);
            }

            foreach (var territory in map.Territories)
            {
                var center = Position(territory);
                var node = new Rect(center.x - NODE_SIZE / 2f, center.y - NODE_SIZE / 2f, NODE_SIZE, NODE_SIZE);
                int selectedHere = selected.Count(x => x == territory.Index);
                bool canReach = isOurTurn && selectedHere == 0 && map.CanMove(selected, territory.Index);

                if (target == territory.Index || selectedHere > 0)
                    MenuGui.Fill(Expand(node, 4f), Color.white);
                else if (canReach)
                    MenuGui.Fill(Expand(node, 3f), REACHABLE_COLOR);
                MenuGui.Fill(node, TeamColor(territory.Owner));

                MenuGui.Label(node, selectedHere > 0 ? $"{selectedHere}/{territory.Units}" : territory.Units.ToString(), 28, MenuGui.TEXT, TextAnchor.MiddleCenter);
                MenuGui.Label(new Rect(center.x - 130f, node.yMax + 6f, 260f, 48f), territory.Name + Marks(territory), 18, MenuGui.TEXT, TextAnchor.UpperCenter);

                if (MenuGui.Clickable(node))
                    OnClick(territory, isOurTurn, canReach);
            }
        }

        private void OnClick(CampaignTerritory territory, bool isOurTurn, bool canReach)
        {
            // Our own territories can be a destination or give more troops, so those take a second click.
            if (canReach && target != territory.Index)
            {
                target = territory.Index;
                return;
            }

            int selectedHere = selected.Count(x => x == territory.Index);
            // Each click adds one unit, and one more click puts them all back.
            if (isOurTurn && territory.Owner == CampaignBoardMap.ENEMY_TEAM && selectedHere < territory.Movable && selected.Count < CampaignBoardMap.MAX_UNITS)
                selected.Add(territory.Index);
            else if (selectedHere > 0)
                selected.RemoveAll(x => x == territory.Index);
            else
                selected.Clear();

            target = selected.Contains(territory.Index) ? 0 : territory.Index;
        }

        private void DrawSidebar(Rect area, bool isOurTurn)
        {
            MenuGui.Fill(area, MenuGui.PANEL);
            float x = area.x + 30f;
            float width = area.width - 60f;
            float y = 30f;

            Text(x, ref y, width, Status(), 28);
            Text(x, ref y, width, $"Victory points: host {CountVictoryPoints(0)}, enemy {CountVictoryPoints(1)}", 22);
            y += 10f;

            if (CampaignBoardSync.Received.Commander == SteamUser.GetSteamID().m_SteamID)
                DrawMoves(x, ref y, width, isOurTurn);

            const string legend = "Blue: host, red: enemy\nThe number is the number of troops.\n[VP] victory point\n[AIR] troops can fly from here\n[CARDS], [SHOP] rewards for the host";
            float height = MenuGui.TextHeight(legend, 18, width);
            MenuGui.Label(new Rect(x, area.yMax - 110f - height, width, height + 4f), legend, 18, MenuGui.DIM, TextAnchor.UpperLeft, wrap: true);
            if (MenuGui.Button(new Rect(x, area.yMax - 84f, width, 60f), "BACK TO THE LOBBY", 24))
                isVisible = false;
        }

        private static void Text(float x, ref float y, float width, string text, int size)
        {
            float height = MenuGui.TextHeight(text, size, width) + 4f;
            MenuGui.Label(new Rect(x, y, width, height), text, size, MenuGui.TEXT, TextAnchor.UpperLeft, wrap: true);
            y += height + 10f;
        }

        private static bool Button(float x, ref float y, float width, string text)
        {
            y += 66f;
            return MenuGui.Button(new Rect(x, y - 66f, width, 56f), text, 24);
        }

        private void DrawMoves(float x, ref float y, float width, bool isOurTurn)
        {
            var territory = map.Get(target != 0 ? target : selected.LastOrDefault());

            if (!isOurTurn)
            {
                if (CampaignBoardSync.IsWaitingForMove)
                    Text(x, ref y, width, "Waiting for the host...", 22);
                return;
            }

            Text(x, ref y, width, "Click your territory to pick up troops, once for each, then click where they should go. To add troops from a territory that is already marked as the destination, click it again.", 20);
            Text(x, ref y, width, $"Recruits left: {map.Recruits}", 22);
            y += 10f;

            if (territory != null)
            {
                Text(x, ref y, width, territory.Name, 26);

                if (target != 0 && map.CanMove(selected, target)
                    && Button(x, ref y, width, $"{(map.IsAttack(target) ? "ATTACK WITH" : "MOVE")} {selected.Count}"))
                {
                    Send(CampaignBoardMap.MoveUnits(selected, target));
                }

                if (territory.CanRecruit && map.Recruits > 0 && Button(x, ref y, width, "RECRUIT"))
                    Send(CampaignBoardMap.Recruit(territory.Index));
            }

            if (CampaignBoardSync.MoveError != string.Empty)
                Text(x, ref y, width, CampaignBoardSync.MoveError, 20);

            y += 20f;
            if (Button(x, ref y, width, "END TURN"))
                Send(CampaignBoardMap.EndTurn());
        }

        private void Send(SimpleJSON.JSONNode move)
        {
            CampaignBoardSync.SendMove(move);
            ClearSelection();
        }

        private static string Status()
        {
            var snapshot = CampaignBoardSync.Received;
            if (snapshot.TurnTeam == 0)
                return "The host is playing.";
            if (CampaignBoardSync.IsOurTurn)
                return "It is your turn.";
            if (snapshot.TurnTeam == CampaignBoardMap.ENEMY_TEAM)
                return SteamFriends.GetFriendPersonaName(new CSteamID(snapshot.Commander)) + " is playing the enemy.";
            return "Please wait...";
        }

        private int CountVictoryPoints(int team)
        {
            return map.Territories.Count(x => x.IsVictoryPoint && x.Owner == team);
        }

        private static string Marks(CampaignTerritory territory)
        {
            string marks = string.Empty;
            if (territory.IsVictoryPoint) marks += " [VP]";
            if (territory.IsAirport) marks += " [AIR]";
            if (territory.HasBonus) marks += " [CARDS]";
            if (territory.HasShop) marks += " [SHOP]";
            return marks == string.Empty ? marks : "\n" + marks.Substring(1);
        }

        private static Color TeamColor(int team)
        {
            return team == 0 ? HOST_COLOR : team == CampaignBoardMap.ENEMY_TEAM ? ENEMY_COLOR : NEUTRAL_COLOR;
        }

        private static Rect Expand(Rect rect, float amount)
        {
            return new Rect(rect.x - amount, rect.y - amount, rect.width + amount * 2f, rect.height + amount * 2f);
        }
    }
}
