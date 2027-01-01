using System;
using RavenM.Conquest;
using RavenM.Strategy;
using UnityEngine;

namespace RavenM.UI
{
    /// <summary>
    /// The picture of the Earth with the land that each team controls, and the front line between them.
    /// </summary>
    public class ControlMap
    {
        private const float INTERVAL = 1f;
        // The lines between the regions of Conquest, which are part of the picture.
        private const int BORDER_WIDTH = 2;

        private static readonly Color32 FRONT = new Color32(255, 236, 190, 255);

        private readonly Texture2D texture;
        private readonly Color32[] original;
        private readonly Color32[] pixels;
        private readonly bool[] isLand;

        private readonly int columns = EarthGrid.Instance.Columns;
        private readonly int rows = EarthGrid.Instance.Rows;
        private readonly int size = EarthBoard.COLUMNS / EarthGrid.Instance.Columns;

        // What is painted.
        private readonly sbyte[] shown;
        private readonly bool[] isOld;
        private bool isEmpty = true;
        private float nextUpdate;
        private int shownTeam = -1;

        public ControlMap()
        {
            texture = new Texture2D(2, 2, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave,
                wrapMode = TextureWrapMode.Clamp,
            };
            texture.LoadImage(EarthMap.ReadResource("earth.jpg"));
            original = texture.GetPixels32();
            texture.Resize(EarthBoard.COLUMNS, EarthBoard.ROWS, TextureFormat.RGBA32, false);

            var regions = new byte[original.Length];
            for (int i = 0; i < regions.Length; i++)
                regions[i] = ConquestLandscape.SEA;
            EarthMap.ReadRegions(EarthMap.ReadResource("earth.regions"), (city, start, length) =>
            {
                for (int i = start; i < start + length; i++)
                    regions[i] = (byte)city;
            });
            isLand = new bool[regions.Length];
            for (int i = 0; i < regions.Length; i++)
                isLand[i] = regions[i] != ConquestLandscape.SEA;
            RemoveBorders(regions);

            pixels = (Color32[])original.Clone();
            shown = new sbyte[columns * rows];
            isOld = new bool[shown.Length];
            for (int i = 0; i < shown.Length; i++)
                shown[i] = -1;
            Upload();
        }

        /// <summary>
        /// Fill the lines with the colors next to them.
        /// </summary>
        private void RemoveBorders(byte[] regions)
        {
            const int WIDTH = EarthBoard.COLUMNS, HEIGHT = EarthBoard.ROWS;
            var isBorder = new bool[regions.Length];
            for (int y = 0; y < HEIGHT; y++)
            {
                for (int x = 0; x < WIDTH; x++)
                {
                    int i = y * WIDTH + x;
                    bool isRight = x + 1 < WIDTH && isLand[i] && isLand[i + 1] && regions[i] != regions[i + 1];
                    bool isAbove = y + 1 < HEIGHT && isLand[i] && isLand[i + WIDTH] && regions[i] != regions[i + WIDTH];
                    if (!isRight && !isAbove)
                        continue;
                    for (int v = Math.Max(0, y - BORDER_WIDTH); v <= Math.Min(HEIGHT - 1, y + BORDER_WIDTH); v++)
                    {
                        for (int u = Math.Max(0, x - BORDER_WIDTH); u <= Math.Min(WIDTH - 1, x + BORDER_WIDTH); u++)
                            isBorder[v * WIDTH + u] |= isLand[v * WIDTH + u];
                    }
                }
            }

            // From the edges of each line to its middle.
            for (int round = 0; round <= BORDER_WIDTH * 2; round++)
            {
                var wasBorder = (bool[])isBorder.Clone();
                for (int i = 0; i < isBorder.Length; i++)
                {
                    if (!wasBorder[i])
                        continue;
                    int r = 0, g = 0, b = 0, count = 0;
                    int x = i % WIDTH, y = i / WIDTH;
                    for (int v = Math.Max(0, y - 1); v <= Math.Min(HEIGHT - 1, y + 1); v++)
                    {
                        for (int u = Math.Max(0, x - 1); u <= Math.Min(WIDTH - 1, x + 1); u++)
                        {
                            int next = v * WIDTH + u;
                            if (wasBorder[next] || !isLand[next])
                                continue;
                            r += original[next].r;
                            g += original[next].g;
                            b += original[next].b;
                            count++;
                        }
                    }
                    if (count == 0)
                        continue;
                    original[i] = new Color32((byte)(r / count), (byte)(g / count), (byte)(b / count), 255);
                    isBorder[i] = false;
                }
            }
        }

        /// <param name="team">Only show the changes that this team can see, or -1 for all</param>
        /// <param name="canSee">Whether the team sees a cell</param>
        public Texture2D GetTexture(StrategyState state, int team, Func<int, bool> canSee)
        {
            if (state == null || !state.IsStarted)
            {
                if (!isEmpty)
                    Show(x => -1);
                isEmpty = true;
                return texture;
            }
            if (!isEmpty && team == shownTeam && Time.unscaledTime < nextUpdate)
                return texture;

            nextUpdate = Time.unscaledTime + INTERVAL;
            // Someone who just got here has to start with something.
            bool isNew = isEmpty || team != shownTeam;
            isEmpty = false;
            shownTeam = team;
            // Everyone knows who holds a city.
            foreach (var city in state.Cities)
            {
                foreach (int cell in state.LandOfCity(city))
                    Set(cell, state.Control[cell]);
            }
            Show(x => isNew || team == -1 || state.Control[x] == team || shown[x] == team || canSee(x) ? state.Control[x] : shown[x]);
            return texture;
        }

        private void Set(int cell, int owner)
        {
            if (shown[cell] == owner)
                return;
            shown[cell] = (sbyte)owner;
            // The colors reach into the cells next to it.
            for (int y = -1; y <= 1; y++)
            {
                for (int x = -1; x <= 1; x++)
                {
                    int next = EarthGrid.Instance.Step(cell, x, y);
                    if (next != -1)
                        isOld[next] = true;
                }
            }
        }

        private void Show(Func<int, int> getOwner)
        {
            for (int i = 0; i < shown.Length; i++)
                Set(i, getOwner(i));
            bool hasChanged = false;
            for (int i = 0; i < isOld.Length; i++)
            {
                if (!isOld[i])
                    continue;
                isOld[i] = false;
                hasChanged = true;
                Paint(i % columns, i / columns);
            }
            if (hasChanged)
                Upload();
        }

        private void Paint(int column, int row)
        {
            for (int v = 0; v < size; v++)
            {
                for (int u = 0; u < size; u++)
                {
                    int x = column * size + u, y = row * size + v;
                    // Unity starts at the bottom.
                    int i = (EarthBoard.ROWS - 1 - y) * EarthBoard.COLUMNS + x;
                    if (isLand[i])
                        pixels[i] = GetColor(original[i], x, y);
                }
            }
        }

        private Color32 GetColor(Color32 color, int x, int y)
        {
            // How much of the land around this pixel belongs to each team, which gives smooth lines.
            float placeX = (x + 0.5f) / size - 0.5f, placeY = (y + 0.5f) / size - 0.5f;
            int left = Mathf.FloorToInt(placeX), top = Mathf.FloorToInt(placeY);
            float blue = 0f, red = 0f, all = 0f;
            for (int v = 0; v < 2; v++)
            {
                for (int u = 0; u < 2; u++)
                {
                    if (top + v < 0 || top + v >= rows)
                        continue;
                    int cell = (top + v) * columns + (left + u + columns) % columns;
                    if (EarthGrid.Instance.LandPartOf(cell) == 0)
                        continue;
                    float weight = (1f - Mathf.Abs(placeX - left - u)) * (1f - Mathf.Abs(placeY - top - v));
                    all += weight;
                    if (shown[cell] == 0)
                        blue += weight;
                    else if (shown[cell] == 1)
                        red += weight;
                }
            }
            if (all <= 0f)
                return color;
            blue /= all;
            red /= all;

            if (blue + red > 0.6f && Mathf.Abs(blue - red) < 0.45f)
                return FRONT;
            float most = Mathf.Max(blue, red);
            if (most < 0.5f)
                return color;
            var team = EarthMap.TEAMS[blue > red ? 0 : 1];
            // A darker edge to the land of nobody
            int strength = blue + red < 0.8f ? 60 : 90 + ((color.r * 2 + color.g * 5 + color.b) >> 3);
            return new Color32(EarthMap.Mix(color.r, team.r * strength >> 8), EarthMap.Mix(color.g, team.g * strength >> 8), EarthMap.Mix(color.b, team.b * strength >> 8), 255);
        }

        private void Upload()
        {
            texture.SetPixels32(pixels);
            texture.Apply(false);
        }
    }
}
