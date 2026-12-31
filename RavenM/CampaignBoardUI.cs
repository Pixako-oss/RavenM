using System;
using System.Collections.Generic;
using System.Linq;
using Steamworks;
using UnityEngine;
using UnityEngine.UI;

namespace RavenM
{
    /// <summary>
    /// Shows the host's campaign board in the main menu, and lets the enemy player move on it.
    /// </summary>
    public class CampaignBoardUI : MonoBehaviour
    {
        private const float NODE_SIZE = 40f;
        private const float SIDEBAR_WIDTH = 230f;

        private static readonly Color BACKGROUND = new Color(0.07f, 0.09f, 0.11f, 0.97f);
        private static readonly Color LINK = new Color(1f, 1f, 1f, 0.25f);
        private static readonly Color HOST_COLOR = new Color(0.25f, 0.5f, 0.95f);
        private static readonly Color ENEMY_COLOR = new Color(0.85f, 0.25f, 0.2f);
        private static readonly Color NEUTRAL_COLOR = new Color(0.45f, 0.45f, 0.45f);
        private static readonly Color REACHABLE_COLOR = new Color(1f, 0.85f, 0.3f);

        /// <summary>
        /// Can be toggled in the lobby panel.
        /// </summary>
        public static bool isVisible = true;

        private CampaignBoardSnapshot shownSnapshot;
        private CampaignBoardMap map;
        private bool wasOurTurn;

        // One entry for each selected unit.
        private readonly List<int> selected = new List<int>();
        private int target;

        private GameObject clickBlocker;
        private RectTransform clickBlockerRect;
        private GUIStyle nodeStyle;
        private GUIStyle nameStyle;
        private GUIStyle textStyle;

        public static bool IsAvailable
        {
            get
            {
                var lobby = LobbySystem.instance;
                return lobby != null && lobby.InLobby && lobby.LobbyDataReady && !lobby.IsLobbyOwner
                    && CampaignBoardSync.Received != null
                    && GameManager.instance != null && GameManager.IsInMainMenu()
                    && lobby.GetLobbyData(CampaignBattle.LOBBYDATA_STATE) == CampaignBattle.LOBBYDATA_STATE_BOARD;
            }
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

            BlockClicks(available && isVisible && map != null);
        }

        private void OnDestroy()
        {
            Destroy(clickBlocker);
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

        private static Rect WindowRect()
        {
            // Leave the lobby panel on the left free.
            const float left = 170f;
            const float margin = 10f;
            return new Rect(left, margin, Mathf.Max(400f, Screen.width - left - margin), Mathf.Max(300f, Screen.height - 45f));
        }

        /// <summary>
        /// The menu behind the board would receive our clicks too.
        /// </summary>
        private void BlockClicks(bool block)
        {
            if (block && clickBlocker == null)
            {
                clickBlocker = new GameObject("RavenM campaign board", typeof(Canvas), typeof(GraphicRaycaster));
                DontDestroyOnLoad(clickBlocker);
                var canvas = clickBlocker.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvas.sortingOrder = short.MaxValue;

                var image = new GameObject("Blocker", typeof(Image));
                image.transform.SetParent(clickBlocker.transform, false);
                image.GetComponent<Image>().color = Color.clear;
                clickBlockerRect = image.GetComponent<RectTransform>();
                clickBlockerRect.anchorMin = clickBlockerRect.anchorMax = clickBlockerRect.pivot = new Vector2(0f, 1f);
            }

            if (clickBlocker == null)
                return;

            clickBlocker.SetActive(block);
            if (block)
            {
                var rect = WindowRect();
                clickBlockerRect.anchoredPosition = new Vector2(rect.x, -rect.y);
                clickBlockerRect.sizeDelta = rect.size;
            }
        }

        private void OnGUI()
        {
            if (!isVisible || map == null || !IsAvailable)
                return;

            nodeStyle ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 18, fontStyle = FontStyle.Bold };
            nameStyle ??= new GUIStyle(GUI.skin.label) { alignment = TextAnchor.UpperCenter, fontSize = 11, wordWrap = false };
            textStyle ??= new GUIStyle(GUI.skin.label) { wordWrap = true, richText = false };

            // Behind the chat and the lobby messages.
            GUI.depth = 10;

            var window = WindowRect();
            Fill(window, BACKGROUND);

            bool isOurTurn = CampaignBoardSync.IsOurTurn && !CampaignBoardSync.IsWaitingForMove;
            DrawMap(new Rect(window.x + 50f, window.y + 30f, window.width - SIDEBAR_WIDTH - 100f, window.height - 90f), isOurTurn);
            DrawSidebar(new Rect(window.xMax - SIDEBAR_WIDTH, window.y + 10f, SIDEBAR_WIDTH - 10f, window.height - 20f), isOurTurn);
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
                        DrawLine(Position(territory), Position(map.Get(link)), LINK);
                }
            }

            foreach (int index in selected.Distinct())
            {
                if (target != 0)
                    DrawLine(Position(map.Get(index)), Position(map.Get(target)), REACHABLE_COLOR);
            }

            foreach (var territory in map.Territories)
            {
                var center = Position(territory);
                var node = new Rect(center.x - NODE_SIZE / 2f, center.y - NODE_SIZE / 2f, NODE_SIZE, NODE_SIZE);
                int selectedHere = selected.Count(x => x == territory.Index);
                bool canReach = isOurTurn && selectedHere == 0 && map.CanMove(selected, territory.Index);

                if (target == territory.Index || selectedHere > 0)
                    Fill(Expand(node, 4f), Color.white);
                else if (canReach)
                    Fill(Expand(node, 3f), REACHABLE_COLOR);
                Fill(node, TeamColor(territory.Owner));

                GUI.Label(node, selectedHere > 0 ? $"{selectedHere}/{territory.Units}" : territory.Units.ToString(), nodeStyle);
                GUI.Label(new Rect(center.x - 80f, node.yMax + 2f, 160f, 32f), territory.Name + Marks(territory), nameStyle);

                if (GUI.Button(node, GUIContent.none, GUIStyle.none))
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
            GUILayout.BeginArea(area);

            GUILayout.BeginHorizontal();
            GUILayout.Label($"CONQUEST - ROUND {map.Round}");
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("HIDE"))
                isVisible = false;
            GUILayout.EndHorizontal();

            GUILayout.Label(Status(), textStyle);
            GUILayout.Label($"Victory points: host {CountVictoryPoints(0)}, enemy {CountVictoryPoints(1)}");
            GUILayout.Space(10f);

            if (CampaignBoardSync.Received.Commander == SteamUser.GetSteamID().m_SteamID)
                DrawMoves(isOurTurn);

            GUILayout.FlexibleSpace();
            GUILayout.Label("Blue: host, red: enemy\nThe number is the number of troops.\n[VP] victory point\n[AIR] troops can fly from here\n[CARDS], [SHOP] rewards for the host", textStyle);
            GUILayout.EndArea();
        }

        private void DrawMoves(bool isOurTurn)
        {
            var territory = map.Get(target != 0 ? target : selected.LastOrDefault());

            if (!isOurTurn)
            {
                if (CampaignBoardSync.IsWaitingForMove)
                    GUILayout.Label("Waiting for the host...");
                return;
            }

            GUILayout.Label("Click your territory to pick up troops, once for each, then click where they should go. To add troops from a territory that is already marked as the destination, click it again.", textStyle);
            GUILayout.Label($"Recruits left: {map.Recruits}");
            GUILayout.Space(10f);

            if (territory != null)
            {
                GUILayout.Label(territory.Name, textStyle);

                if (target != 0 && map.CanMove(selected, target)
                    && GUILayout.Button($"{(map.IsAttack(target) ? "ATTACK WITH" : "MOVE")} {selected.Count}", GUILayout.Height(30f)))
                {
                    Send(CampaignBoardMap.MoveUnits(selected, target));
                }

                if (territory.CanRecruit && map.Recruits > 0 && GUILayout.Button("RECRUIT", GUILayout.Height(30f)))
                    Send(CampaignBoardMap.Recruit(territory.Index));
            }

            if (CampaignBoardSync.MoveError != string.Empty)
                GUILayout.Label(CampaignBoardSync.MoveError, textStyle);

            GUILayout.Space(20f);
            if (GUILayout.Button("END TURN", GUILayout.Height(30f)))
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

        private static void Fill(Rect rect, Color color)
        {
            var previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, Texture2D.whiteTexture);
            GUI.color = previous;
        }

        private static void DrawLine(Vector2 from, Vector2 to, Color color)
        {
            var direction = to - from;
            var previous = GUI.matrix;
            GUIUtility.RotateAroundPivot(Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg, from);
            Fill(new Rect(from.x, from.y - 1.5f, direction.magnitude, 3f), color);
            GUI.matrix = previous;
        }
    }
}
