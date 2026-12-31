using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text;

namespace RavenM
{
    /// <summary>
    /// Packs a text into several lobby values, as it may be too long for a single one.
    /// </summary>
    public static class LobbyBlob
    {
        /// <summary>
        /// Steam refuses lobby values over 8192 bytes. Stay well below that.
        /// </summary>
        public const int MAX_CHUNK_LENGTH = 4000;

        /// <param name="id">Identifies this version of the text. Must not contain a colon.</param>
        /// <param name="header">Has to be stored next to the chunks</param>
        public static List<string> Encode(string id, string content, out string header)
        {
            using var output = new MemoryStream();
            using (var deflate = new DeflateStream(output, CompressionLevel.Optimal, true))
            {
                byte[] raw = Encoding.UTF8.GetBytes(content);
                deflate.Write(raw, 0, raw.Length);
            }
            string text = Convert.ToBase64String(output.ToArray());

            var chunks = new List<string>();
            for (int i = 0; i < text.Length; i += MAX_CHUNK_LENGTH)
                chunks.Add(text.Substring(i, Math.Min(MAX_CHUNK_LENGTH, text.Length - i)));

            header = $"{id}:{chunks.Count}:{Checksum(text)}";
            return chunks;
        }

        /// <summary>
        /// Returns false while the lobby data is incomplete, or still mixed with the previous version.
        /// </summary>
        public static bool TryDecode(string header, Func<int, string> getChunk, out string id, out string content)
        {
            id = null;
            content = null;

            string[] headerParts = (header ?? string.Empty).Split(':');
            if (headerParts.Length != 3 || !int.TryParse(headerParts[1], out int chunkCount) || chunkCount <= 0)
                return false;

            var builder = new StringBuilder();
            for (int i = 0; i < chunkCount; i++)
            {
                string chunk = getChunk(i);
                if (string.IsNullOrEmpty(chunk))
                    return false;
                builder.Append(chunk);
            }

            string text = builder.ToString();
            if (Checksum(text) != headerParts[2])
                return false;

            using var input = new MemoryStream(Convert.FromBase64String(text));
            using var deflate = new DeflateStream(input, CompressionMode.Decompress);
            using var reader = new StreamReader(deflate, Encoding.UTF8);
            id = headerParts[0];
            content = reader.ReadToEnd();
            return true;
        }

        /// <summary>
        /// FNV-1a. `string.GetHashCode()` is not guaranteed to match between players.
        /// </summary>
        private static string Checksum(string text)
        {
            uint hash = 2166136261;
            unchecked
            {
                foreach (char c in text)
                    hash = (hash ^ c) * 16777619;
            }
            return hash.ToString("x8");
        }
    }
}
