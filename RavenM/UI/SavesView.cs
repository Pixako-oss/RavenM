using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using RavenM.Conquest;
using UnityEngine;

namespace RavenM.UI
{
    /// <summary>
    /// What the list of saves can do. Each function returns why it is not possible, or null.
    /// </summary>
    public class SavesModel
    {
        public Func<List<SavedGame>> List;

        /// <summary>
        /// The second one is the save to write over, or null.
        /// </summary>
        public Func<string, SavedGame, string> Save;
        public Func<SavedGame, string> Load;
        public Func<SavedGame, string> Delete;

        /// <summary>
        /// Is a game running that can be saved?
        /// </summary>
        public Func<bool> CanSave;
    }

    /// <summary>
    /// All saves of a board game, to load one or to add another.
    /// </summary>
    public class SavesView
    {
        private const float ROW = 74f;

        private SavesModel model;
        private List<SavedGame> saves = new List<SavedGame>();
        private string name = string.Empty;
        private string message = string.Empty;
        private bool isError;

        // The button that was pressed once, and has to be pressed again.
        private string confirmed = string.Empty;
        private Vector2 scroll;

        public bool IsOpen { get; private set; }

        public void Open(SavesModel newModel)
        {
            model = newModel;
            IsOpen = true;
            message = confirmed = string.Empty;
            scroll = Vector2.zero;
            Refresh();
            SuggestName();
        }

        public void Close() => IsOpen = false;

        private void Refresh() => saves = model.List();

        private void SuggestName()
        {
            int number = 1;
            while (saves.Any(x => x.Name == $"Game {number}"))
                number++;
            name = $"Game {number}";
        }

        private void Show(string error, string success)
        {
            isError = error != null;
            message = error ?? success;
        }

        private bool Confirm(string action)
        {
            bool isSure = confirmed == action;
            confirmed = isSure ? string.Empty : action;
            message = string.Empty;
            return isSure;
        }

        public void Draw()
        {
            bool canSave = model.CanSave();
            float width = Mathf.Min(1300f, MenuGui.Width - 48f);
            float x = (MenuGui.Width - width) / 2f;
            float y = 14f;
            MenuGui.Label(new Rect(x, y, 800f, 56f), "SAVED GAMES", 42, MenuGui.TEXT);
            y += 70f;
            if (canSave)
            {
                name = MenuGui.TextField(new Rect(x, y, width - 270f, 54f), name, SavedGames.MAX_NAME, "Name", "RavenM.SaveName");
                if (MenuGui.Button(new Rect(x + width - 260f, y, 260f, 54f), "SAVE THIS GAME", 22, name.Trim() != string.Empty, new Color(0.12f, 0.35f, 0.14f)))
                {
                    confirmed = string.Empty;
                    string error = model.Save(name, null);
                    Show(error, $"Saved as \"{name.Trim()}\".");
                    Refresh();
                    if (error == null)
                        SuggestName();
                    return;
                }
                y += 64f;
            }
            MenuGui.Label(new Rect(x, y, width, 30f), message != string.Empty ? message : "Games are also saved automatically while you play. The last 10 of those are kept.", 18,
                message == string.Empty ? MenuGui.DIM : isError ? MenuGui.YELLOW : MenuGui.GREEN);
            y += 40f;

            // Leaves some space below for the chat.
            var area = new Rect(x, y, width, MenuGui.Height - 190f - y);
            if (saves.Count == 0)
                MenuGui.Label(new Rect(x, y, width, 50f), "There are no saves yet.", 22, MenuGui.DIM);
            scroll = MenuGui.BeginScroll(area, scroll, saves.Count * ROW);
            bool hasChanged = false;
            for (int i = 0; i < saves.Count && !hasChanged; i++)
                hasChanged = DrawRow(saves[i], new Rect(0f, i * ROW, width - 24f, ROW - 6f), canSave);
            MenuGui.EndScroll();

            if (MenuGui.Button(new Rect(x + width - 260f, MenuGui.Height - 72f, 260f, 54f), "BACK", 22))
                Close();
        }

        /// <returns>is the list another one now?</returns>
        private bool DrawRow(SavedGame save, Rect row, bool isRunning)
        {
            MenuGui.Fill(row, new Color(1f, 1f, 1f, 0.06f));
            MenuGui.Fill(new Rect(row.x, row.y, 6f, row.height), save.IsBroken ? MenuGui.RED : save.IsAutomatic ? MenuGui.DIM : MenuGui.GREEN);
            float right = row.xMax - 10f;
            bool Button(string text, string action, float width, bool enabled)
            {
                right -= width;
                string key = action + save.Id;
                bool isClicked = MenuGui.Button(new Rect(right, row.y + 12f, width, 44f), confirmed == key ? "REALLY?" : text, 18, enabled);
                right -= 6f;
                // Nothing is lost by loading one if no other game is running.
                return isClicked && (action == "load" && !isRunning || Confirm(key));
            }

            if (Button("DELETE", "delete", 120f, true))
            {
                Show(model.Delete(save), "Deleted.");
                Refresh();
                return true;
            }
            if (isRunning && !save.IsAutomatic && Button("OVERWRITE", "save", 140f, !save.IsBroken))
            {
                Show(model.Save(save.Name, save), $"Saved as \"{save.Name}\".");
                Refresh();
                return true;
            }
            if (Button("LOAD", "load", 120f, !save.IsBroken))
            {
                string error = model.Load(save);
                if (error == null)
                    Close();
                else
                    Show(error, string.Empty);
                return true;
            }

            MenuGui.Label(new Rect(right - 200f, row.y, 190f, row.height), save.Time.ToString("d MMM yyyy, HH:mm", CultureInfo.InvariantCulture), 18, MenuGui.DIM, TextAnchor.MiddleRight);
            float space = right - 210f - row.x - 20f;
            MenuGui.Label(new Rect(row.x + 20f, row.y + 6f, space, 32f), save.Name, 22, save.IsAutomatic ? MenuGui.DIM : MenuGui.TEXT);
            MenuGui.Label(new Rect(row.x + 20f, row.y + 38f, space, 24f), save.Info, 16, MenuGui.DIM);
            return false;
        }
    }
}
