using System.Collections.Generic;

namespace RavenM
{
    /// <summary>
    /// A `LobbyBlob` as lobby messages, for players who don't get all of it from the lobby data.
    /// </summary>
    public class LobbyBlobMessages
    {
        private readonly string prefix;
        private readonly Dictionary<int, string> chunks = new Dictionary<int, string>();

        /// <summary>
        /// Of the newest blob, which may not be complete yet.
        /// </summary>
        public string Header { get; private set; }

        public LobbyBlobMessages(string prefix)
        {
            this.prefix = prefix;
        }

        /// <summary>
        /// A chunk and its header fit into one message, which Steam limits to 4 KB.
        /// </summary>
        public static List<string> Create(string prefix, string header, List<string> chunks)
        {
            var messages = new List<string>();
            for (int i = 0; i < chunks.Count; i++)
                messages.Add($"{prefix}{i}|{header}|{chunks[i]}");
            return messages;
        }

        public void Add(string message)
        {
            string[] parts = message.Substring(prefix.Length).Split('|');
            if (parts.Length != 3 || !int.TryParse(parts[0], out int index))
                return;

            if (parts[1] != Header)
            {
                chunks.Clear();
                Header = parts[1];
            }
            chunks[index] = parts[2];
        }

        /// <returns>null if it is still missing</returns>
        public string GetChunk(int index) => chunks.TryGetValue(index, out string chunk) ? chunk : null;
    }
}
