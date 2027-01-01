using System;
using RavenM.Conquest;
using RavenM.Strategy;
using UnityEngine;

namespace RavenM.UI
{
    /// <summary>
    /// Lies over the picture of the Earth, and makes it darker where it is night and where this side can't see anything.
    /// </summary>
    public class BoardShade
    {
        private const int COLUMNS = EarthBoard.COLUMNS / 4;
        private const int ROWS = EarthBoard.ROWS / 4;
        private const float INTERVAL = 0.5f; // seconds on the board
        private const float EDGE = 0.008f;
        private const float FOG = 0.42f;
        private const float NIGHT = 0.45f;
        // Hours that it takes to get dark
        private const float TWILIGHT = 1.5f;
        private static readonly Color NIGHT_COLOR = new Color(0.01f, 0.02f, 0.11f);

        private readonly Texture2D texture;
        private readonly Color32[] pixels = new Color32[COLUMNS * ROWS];
        private readonly float[] sight = new float[COLUMNS * ROWS];
        private readonly float[] night = new float[COLUMNS];

        private StrategyState shownState;
        private float shownTime;
        private int shownRevision;
        private int shownTeam;

        public BoardShade()
        {
            texture = new Texture2D(COLUMNS, ROWS, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave,
            };
            ControlMap.Loop(texture);
        }

        /// <param name="team">The team whose sight is shown, or -1 for everything</param>
        public Texture2D GetTexture(StrategyState state, int team)
        {
            if (state == shownState && team == shownTeam && state.Revision == shownRevision && Mathf.Abs(state.Time - shownTime) < INTERVAL)
                return texture;
            shownState = state;
            shownTeam = team;
            shownRevision = state.Revision;
            shownTime = state.Time;

            for (int x = 0; x < COLUMNS; x++)
            {
                float hour = state.GetHour((x + 0.5f) / COLUMNS * EarthBoard.WIDTH);
                // 0 in the middle of the night, and 12 at noon
                float middle = Mathf.Abs((hour - StrategyState.MIDNIGHT + 36f) % 24f - 12f);
                night[x] = NIGHT * Mathf.Clamp01((StrategyState.NIGHT_LENGTH / 2f - middle) / TWILIGHT + 0.5f);
            }

            if (team != -1)
            {
                Array.Clear(sight, 0, sight.Length);
                foreach (var city in state.Cities)
                {
                    if (city.Owner == team)
                        Reveal(city.Position, StrategyState.GetSight(city));
                }
                foreach (var unit in state.Units)
                {
                    if (unit.Team == team)
                        Reveal(unit.Position, state.GetSight(unit));
                }
                RevealLand(state, team);
            }

            for (int y = 0, i = 0; y < ROWS; y++)
            {
                for (int x = 0; x < COLUMNS; x++, i++)
                {
                    float fog = team == -1 ? 0f : FOG * (1f - sight[i]);
                    float dark = night[x] * (1f - fog);
                    float alpha = fog + dark;
                    float part = alpha > 0f ? dark / alpha * 255f : 0f;
                    pixels[i] = new Color32((byte)(NIGHT_COLOR.r * part), (byte)(NIGHT_COLOR.g * part), (byte)(NIGHT_COLOR.b * part), (byte)(alpha * 255f));
                }
            }
            texture.SetPixels32(pixels);
            texture.Apply(false);
            return texture;
        }

        /// <summary>
        /// Did the team see this cell of the grid when the shade was made?
        /// </summary>
        public bool IsSeen(int cell)
        {
            var grid = EarthGrid.Instance;
            int x = cell % grid.Columns * COLUMNS / grid.Columns, y = (grid.Rows - 1 - cell / grid.Columns) * ROWS / grid.Rows;
            return sight[y * COLUMNS + x] > 0.5f;
        }

        private void RevealLand(StrategyState state, int team)
        {
            var grid = EarthGrid.Instance;
            int width = grid.Columns / COLUMNS, height = grid.Rows / ROWS;
            for (int y = 0; y < ROWS; y++)
            {
                for (int x = 0; x < COLUMNS; x++)
                {
                    int i = y * COLUMNS + x;
                    if (sight[i] >= 1f)
                        continue;
                    int seen = 0;
                    for (int v = 0; v < height; v++)
                    {
                        for (int u = 0; u < width; u++)
                        {
                            if (state.SeesFromLand(team, ((ROWS - 1 - y) * height + v) * grid.Columns + x * width + u))
                                seen++;
                        }
                    }
                    sight[i] = Mathf.Max(sight[i], seen / (float)(width * height));
                }
            }
        }

        private void Reveal(BoardPoint point, float radius)
        {
            float reach = radius + EDGE;
            int middle = (int)(point.X / EarthBoard.WIDTH * COLUMNS);
            int width = Mathf.CeilToInt(reach / EarthBoard.WIDTH * COLUMNS) + 1;
            // Unity starts at the bottom.
            int first = Mathf.Max(0, (int)((1f - point.Y - reach) * ROWS)), last = Mathf.Min(ROWS - 1, Mathf.CeilToInt((1f - point.Y + reach) * ROWS));
            for (int y = first; y <= last; y++)
            {
                for (int i = middle - width; i <= middle + width; i++)
                {
                    int x = (i + COLUMNS) % COLUMNS;
                    var place = new BoardPoint((x + 0.5f) / COLUMNS * EarthBoard.WIDTH, 1f - (y + 0.5f) / ROWS);
                    float seen = Mathf.Clamp01((radius - place.DistanceTo(point)) / EDGE + 0.5f);
                    if (seen > sight[y * COLUMNS + x])
                        sight[y * COLUMNS + x] = seen;
                }
            }
        }
    }
}
