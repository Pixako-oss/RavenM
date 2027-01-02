using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace RavenM.UI
{
    /// <summary>
    /// Draws in the style of the game's main menu. All sizes are for a 1080p screen and scale with the real one.
    /// </summary>
    public static class MenuGui
    {
        public static readonly Color BACKGROUND = new Color(0.11f, 0.11f, 0.115f, 0.98f);
        public static readonly Color PANEL = new Color(0f, 0f, 0f, 0.45f);
        public static readonly Color BAR = new Color(0f, 0f, 0f, 0.85f);
        public static readonly Color HOVER = new Color(1f, 1f, 1f, 0.12f);
        public static readonly Color TEXT = Color.white;
        public static readonly Color DIM = new Color(1f, 1f, 1f, 0.55f);
        public static readonly Color BLUE = new Color(0.2f, 0.45f, 1f);
        public static readonly Color RED = new Color(0.9f, 0.22f, 0.2f);
        public static readonly Color GREEN = new Color(0.45f, 0.85f, 0.4f);
        public static readonly Color YELLOW = new Color(1f, 0.8f, 0.3f);

        public const float ROW = 50f;
        private const float SCROLL_STEP = 60f;

        private static readonly Dictionary<int, GUIStyle> styles = new Dictionary<int, GUIStyle>();
        private static GUIStyle fieldStyle;
        private static float styleScale;
        private static Font font;

        public static float Scale => Mathf.Min(Screen.width / 1920f, Screen.height / 1080f);
        public static float Width => Screen.width / Scale;
        public static float Height => Screen.height / Scale;

        /// <summary>
        /// Text stays sharp only if its real size is known, so everything is converted here and not by `GUI.matrix`.
        /// </summary>
        public static Rect ToPixels(Rect rect)
        {
            float scale = Scale;
            float x = Mathf.Round(rect.x * scale);
            float y = Mathf.Round(rect.y * scale);
            return new Rect(x, y, Mathf.Round(rect.xMax * scale) - x, Mathf.Round(rect.yMax * scale) - y);
        }

        private static Font GetFont()
        {
            if (font == null)
            {
                font = Resources.FindObjectsOfTypeAll<Font>().FirstOrDefault(x => x.dynamic && x.name.StartsWith("Roboto"));
                if (font == null)
                {
                    font = Font.CreateDynamicFontFromOSFont(new[] { "Roboto", "Bahnschrift", "Segoe UI", "Arial", "Liberation Sans" }, 24);
                    // It would be unloaded together with the scene otherwise.
                    font.hideFlags = HideFlags.HideAndDontSave;
                }
            }
            return font;
        }

        private static GUIStyle Style(int size, TextAnchor anchor, bool wrap, bool rich)
        {
            // The game's own font may be gone after a scene change.
            if (styleScale != Scale || font == null)
            {
                styles.Clear();
                fieldStyle = null;
                styleScale = Scale;
            }

            int key = size * 64 + (int)anchor * 4 + (wrap ? 2 : 0) + (rich ? 1 : 0);
            if (!styles.TryGetValue(key, out var style))
            {
                style = new GUIStyle
                {
                    font = GetFont(),
                    fontSize = Mathf.Max(8, Mathf.RoundToInt(size * styleScale)),
                    alignment = anchor,
                    wordWrap = wrap,
                    richText = rich,
                    clipping = TextClipping.Clip,
                };
                style.normal.textColor = Color.white;
                styles[key] = style;
            }
            return style;
        }

        public static void Fill(Rect rect, Color color)
        {
            Texture(rect, Texture2D.whiteTexture, color);
        }

        public static void Texture(Rect rect, Texture texture, Color color)
        {
            var previous = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(ToPixels(rect), texture);
            GUI.color = previous;
        }

        public static void Line(Vector2 from, Vector2 to, float width, Color color)
        {
            var direction = to - from;
            var previous = GUI.matrix;
            GUIUtility.RotateAroundPivot(Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg, from * Scale);
            Fill(new Rect(from.x, from.y - width / 2f, direction.magnitude, width), color);
            GUI.matrix = previous;
        }

        /// <param name="rich">Only for text that does not come from other players, as they could break the layout</param>
        public static void Label(Rect rect, string text, int size, Color color, TextAnchor anchor = TextAnchor.MiddleLeft, bool wrap = false, bool rich = false)
        {
            var previous = GUI.color;
            GUI.color = color;
            GUI.Label(ToPixels(rect), text ?? string.Empty, Style(size, anchor, wrap, rich));
            GUI.color = previous;
        }

        public static float TextHeight(string text, int size, float width, bool rich = false)
        {
            return Style(size, TextAnchor.UpperLeft, true, rich).CalcHeight(new GUIContent(text ?? string.Empty), width * Scale) / Scale;
        }

        public static bool IsHovered(Rect rect)
        {
            return GUI.enabled && ToPixels(rect).Contains(Event.current.mousePosition);
        }

        /// <summary>
        /// An area without a look of its own that can be clicked.
        /// </summary>
        public static bool Clickable(Rect rect)
        {
            if (IsHovered(rect))
                Fill(rect, HOVER);
            return GUI.Button(ToPixels(rect), GUIContent.none, GUIStyle.none);
        }

        public static bool Button(Rect rect, string text, int size = 26, bool enabled = true, Color? color = null)
        {
            bool previous = GUI.enabled;
            GUI.enabled = previous && enabled;
            Fill(rect, color ?? BAR);
            bool clicked = Clickable(rect);
            Label(rect, text, size, enabled ? TEXT : new Color(1f, 1f, 1f, 0.3f), TextAnchor.MiddleCenter);
            GUI.enabled = previous;
            return clicked;
        }

        public static bool Tab(ref float x, float y, string text, bool selected)
        {
            float width = Style(34, TextAnchor.MiddleLeft, false, false).CalcSize(new GUIContent(text)).x / Scale;
            var rect = new Rect(x, y, width, 50f);
            Label(new Rect(x, y, width + 10f, 50f), text, 34, selected || IsHovered(rect) ? TEXT : DIM);
            if (selected)
                Fill(new Rect(x - 6f, y + 52f, width + 12f, 3f), TEXT);
            x += width + 60f;
            return GUI.Button(ToPixels(rect), GUIContent.none, GUIStyle.none);
        }

        public static bool Toggle(Rect rect, string text, bool value, bool enabled = true)
        {
            bool previous = GUI.enabled;
            GUI.enabled = previous && enabled;
            var box = new Rect(rect.x, rect.y + (rect.height - 40f) / 2f, 40f, 40f);
            Fill(box, BAR);
            if (value)
                Fill(new Rect(box.x + 10f, box.y + 10f, 20f, 20f), enabled ? TEXT : DIM);
            if (Clickable(rect))
                value = !value;
            Label(new Rect(box.xMax + 18f, rect.y, rect.width - 58f, rect.height), text, 24, enabled ? TEXT : DIM);
            GUI.enabled = previous;
            return value;
        }

        private static readonly int SLIDER_HASH = "RavenM.Slider".GetHashCode();

        /// <param name="step">what the value is rounded to</param>
        public static float Slider(Rect rect, float value, float min, float max, float step)
        {
            const float KNOB = 12f;
            int id = GUIUtility.GetControlID(SLIDER_HASH, FocusType.Passive);
            var current = Event.current;
            bool isHeld = GUIUtility.hotControl == id;

            if (current.type == EventType.MouseDown && current.button == 0 && IsHovered(rect))
            {
                GUIUtility.hotControl = id;
                isHeld = true;
            }
            else if (current.type == EventType.MouseUp && isHeld)
            {
                GUIUtility.hotControl = 0;
                isHeld = false;
                current.Use();
            }
            if (isHeld && (current.type == EventType.MouseDown || current.type == EventType.MouseDrag))
            {
                float position = Mathf.Clamp01((current.mousePosition.x / Scale - rect.x - KNOB / 2f) / (rect.width - KNOB));
                value = Mathf.Clamp(Mathf.Round(Mathf.Lerp(min, max, position) / step) * step, min, max);
                current.Use();
            }

            float x = rect.x + Mathf.InverseLerp(min, max, value) * (rect.width - KNOB);
            float y = rect.y + rect.height / 2f;
            Fill(new Rect(rect.x, y - 3f, rect.width, 6f), new Color(1f, 1f, 1f, 0.2f));
            Fill(new Rect(rect.x, y - 3f, x - rect.x, 6f), DIM);
            Fill(new Rect(x, y - 11f, KNOB, 22f), isHeld || IsHovered(rect) ? TEXT : new Color(0.8f, 0.8f, 0.8f));
            return value;
        }

        public static string TextField(Rect rect, string text, int maxLength, string hint = "", string controlName = null, bool multiline = false)
        {
            // Also resets the style after the screen size has changed.
            var hintStyle = Style(22, multiline ? TextAnchor.UpperLeft : TextAnchor.MiddleLeft, multiline, false);
            if (fieldStyle == null)
            {
                fieldStyle = new GUIStyle(hintStyle) { wordWrap = false };
                fieldStyle.focused.textColor = fieldStyle.hover.textColor = fieldStyle.active.textColor = Color.white;
            }

            Fill(rect, BAR);
            var inner = new Rect(rect.x + 14f, rect.y + (multiline ? 10f : 0f), rect.width - 28f, rect.height - (multiline ? 20f : 0f));
            text ??= string.Empty;
            if (text == string.Empty && hint != string.Empty)
                Label(inner, hint, 22, DIM, hintStyle.alignment);

            if (controlName != null)
                GUI.SetNextControlName(controlName);
            fieldStyle.alignment = hintStyle.alignment;
            fieldStyle.wordWrap = multiline;
            return multiline
                ? GUI.TextArea(ToPixels(inner), text, maxLength, fieldStyle)
                : GUI.TextField(ToPixels(inner), text, maxLength, fieldStyle);
        }

        /// <summary>
        /// Everything until `EndScroll` is relative to the top left corner of the content.
        /// </summary>
        public static Vector2 BeginScroll(Rect rect, Vector2 position, float contentHeight)
        {
            // Unity's own handling of the mouse wheel went the wrong way, so use the value that the game's menus use.
            // There is one repaint in each frame.
            if (Event.current.type == EventType.Repaint && Input.mouseScrollDelta.y != 0f && IsHovered(rect))
            {
                float end = Mathf.Max(0f, (contentHeight - rect.height) * Scale);
                position.y = Mathf.Clamp(Mathf.Clamp(position.y, 0f, end) - Input.mouseScrollDelta.y * SCROLL_STEP * Scale, 0f, end);
            }

            var content = ToPixels(new Rect(0f, 0f, rect.width - 24f, contentHeight));
            return GUI.BeginScrollView(ToPixels(rect), position, content);
        }

        public static void EndScroll()
        {
            GUI.EndScrollView(false);
        }

        /// <summary>
        /// A message in the middle of the screen.
        /// </summary>
        /// <returns>the index of the clicked button, or -1</returns>
        public static int Dialog(string title, string text, params string[] buttons)
        {
            // Wide enough for all of the buttons.
            float width = Mathf.Max(760f, 64f + buttons.Length * 236f);
            float textHeight = TextHeight(text, 24, width - 80f);
            float height = 190f + textHeight;
            var rect = new Rect((Width - width) / 2f, (Height - height) / 2f, width, height);

            Fill(new Rect(rect.x - 2f, rect.y - 2f, rect.width + 4f, rect.height + 4f), new Color(1f, 1f, 1f, 0.25f));
            Fill(rect, new Color(0.08f, 0.08f, 0.085f, 1f));
            Label(new Rect(rect.x + 40f, rect.y + 20f, width - 80f, 50f), title, 32, TEXT);
            Label(new Rect(rect.x + 40f, rect.y + 80f, width - 80f, textHeight + 4f), text, 24, TEXT, TextAnchor.UpperLeft, wrap: true);

            int clicked = -1;
            float x = rect.xMax - 40f;
            for (int i = buttons.Length - 1; i >= 0; i--)
            {
                x -= 220f;
                if (Button(new Rect(x, rect.yMax - 84f, 220f, 56f), buttons[i], 24, color: new Color(1f, 1f, 1f, 0.1f)))
                    clicked = i;
                x -= 16f;
            }

            // Clicks must not reach anything behind it.
            if (Event.current.isMouse && ToPixels(rect).Contains(Event.current.mousePosition))
                Event.current.Use();
            return clicked;
        }
    }
}
