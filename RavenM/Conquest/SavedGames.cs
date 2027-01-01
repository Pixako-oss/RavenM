using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using SimpleJSON;

namespace RavenM.Conquest
{
    public class SavedGame
    {
        /// <summary>
        /// The name of the file, without its ending.
        /// </summary>
        public string Id = string.Empty;
        public string Name = string.Empty;

        /// <summary>
        /// How far the game is.
        /// </summary>
        public string Info = string.Empty;

        /// <summary>
        /// Written by the game itself while it is running.
        /// </summary>
        public bool IsAutomatic;
        public bool IsBroken;
        public DateTime Time;
    }

    /// <summary>
    /// The saves of one of our board games. Each one is a file. Every game that is played has one automatic save of its own.
    /// </summary>
    public class SavedGames
    {
        public const int MAX_NAME = 40;
        private const int MAX_AUTOMATIC = 10;
        private const string AUTOMATIC = "auto_";
        private const string ENDING = ".json";

        private readonly string folder;
        private readonly string oldFile;
        private readonly Func<JSONNode, string> describe;

        /// <param name="oldFile">The only save that there was before, which becomes one of these</param>
        /// <param name="describe">What to show for a board</param>
        public SavedGames(string name, string oldFile, Func<JSONNode, string> describe)
        {
            folder = Path.Combine(Path.Combine(Plugin.storageDirectoryPath, "Saves"), name);
            this.oldFile = Path.Combine(Plugin.storageDirectoryPath, oldFile);
            this.describe = describe;
        }

        private string PathOf(string id) => Path.Combine(folder, id + ENDING);

        /// <summary>
        /// The newest ones come first.
        /// </summary>
        public List<SavedGame> List()
        {
            try
            {
                Import();
                if (!Directory.Exists(folder))
                    return new List<SavedGame>();
                return Directory.GetFiles(folder).Where(x => x.EndsWith(ENDING, StringComparison.OrdinalIgnoreCase)).Select(Read).OrderByDescending(x => x.Time).ToList();
            }
            catch (Exception e)
            {
                Plugin.logger.LogError($"Cannot look for saved games: {e}");
                return new List<SavedGame>();
            }
        }

        private static SavedGame Read(string path)
        {
            var save = new SavedGame { Id = Path.GetFileNameWithoutExtension(path) };
            save.IsAutomatic = save.Id.StartsWith(AUTOMATIC, StringComparison.Ordinal);
            try
            {
                save.Time = File.GetLastWriteTime(path);
                var json = JSON.Parse(File.ReadAllText(path));
                if (json == null || !json.HasKey("board"))
                    throw new FormatException("There is no board in it.");
                save.Name = json["name"].Value;
                save.Info = json["info"].Value;
                if (DateTime.TryParse(json["saved"].Value, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var time))
                    save.Time = time.ToLocalTime();
            }
            catch (Exception e)
            {
                Plugin.logger.LogError($"Cannot read the saved game {path}: {e}");
                save.Name = save.Id;
                save.Info = "This file is damaged";
                save.IsBroken = true;
            }
            return save;
        }

        /// <summary>
        /// Throws an exception if it can't be read.
        /// </summary>
        public JSONNode Load(SavedGame save) => JSON.Parse(File.ReadAllText(PathOf(save.Id)))["board"];

        /// <param name="replaced">The one to write over, or null for a new one</param>
        /// <returns>why it can't be saved, or null if it was</returns>
        public string Save(string name, JSONNode board, SavedGame replaced)
        {
            name = name.Trim();
            if (name == string.Empty)
                return "The save needs a name.";
            if (name.Length > MAX_NAME)
                name = name.Substring(0, MAX_NAME);
            if (replaced == null && List().Any(x => !x.IsAutomatic && string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase)))
                return "You already have a save with this name. Take another one, or press OVERWRITE.";
            try
            {
                Write(replaced?.Id ?? Guid.NewGuid().ToString("N"), name, board, DateTime.Now);
                return null;
            }
            catch (Exception e)
            {
                Plugin.logger.LogError($"Cannot save the game: {e}");
                return "The game can't be saved. Look at the log for the reason.";
            }
        }

        /// <param name="game">Tells the games apart</param>
        public void SaveAutomatic(string game, JSONNode board)
        {
            try
            {
                bool isNew = !File.Exists(PathOf(AUTOMATIC + game));
                Write(AUTOMATIC + game, "Automatic save", board, DateTime.Now);
                if (!isNew)
                    return;
                foreach (var old in List().Where(x => x.IsAutomatic && !x.IsBroken).Skip(MAX_AUTOMATIC))
                    File.Delete(PathOf(old.Id));
            }
            catch (Exception e)
            {
                Plugin.logger.LogError($"Cannot save the game: {e}");
            }
        }

        /// <summary>
        /// The game is over, so there is nothing to continue.
        /// </summary>
        public void DeleteAutomatic(string game) => Delete(AUTOMATIC + game);

        public static bool IsOf(SavedGame save, string game) => save.Id == AUTOMATIC + game;

        /// <summary>
        /// The game that goes on with this save. One that the player has made has to stay as it is, so that is a new game.
        /// </summary>
        public static string GetGame(SavedGame save) => save.IsAutomatic ? save.Id.Substring(AUTOMATIC.Length) : CreateGame();

        public static string CreateGame() => Guid.NewGuid().ToString("N");

        /// <returns>why it can't be deleted, or null if it was</returns>
        public string Delete(SavedGame save) => Delete(save.Id);

        private string Delete(string id)
        {
            try
            {
                if (File.Exists(PathOf(id)))
                    File.Delete(PathOf(id));
                return null;
            }
            catch (Exception e)
            {
                Plugin.logger.LogError($"Cannot delete a saved game: {e}");
                return "The save can't be deleted. Look at the log for the reason.";
            }
        }

        private void Write(string id, string name, JSONNode board, DateTime time)
        {
            var json = new JSONObject();
            json["name"] = new JSONString(name);
            json["info"] = new JSONString(describe(board));
            json["saved"] = new JSONString(time.ToUniversalTime().ToString("o", CultureInfo.InvariantCulture));
            json["board"] = board;

            Directory.CreateDirectory(folder);
            // Never leave half a file behind.
            string temporary = PathOf(id) + ".new";
            File.WriteAllText(temporary, json.ToString());
            File.Copy(temporary, PathOf(id), true);
            File.Delete(temporary);
        }

        private void Import()
        {
            if (!File.Exists(oldFile))
                return;
            try
            {
                Write(AUTOMATIC + CreateGame(), "From an older version", JSON.Parse(File.ReadAllText(oldFile)), File.GetLastWriteTime(oldFile));
                File.Delete(oldFile);
            }
            catch (Exception e)
            {
                Plugin.logger.LogError($"Cannot take over the old save {oldFile}: {e}");
                // Keep it, but don't try again every time.
                string broken = oldFile + ".broken";
                File.Copy(oldFile, broken, true);
                File.Delete(oldFile);
            }
        }
    }
}
