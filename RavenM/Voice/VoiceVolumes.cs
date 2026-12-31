using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace RavenM.Voice
{
    /// <summary>
    /// How loud we want to hear each player, by Steam ID. Kept as text in the config file, so that it survives restarts.
    /// </summary>
    public class VoiceVolumes
    {
        public const float MAX = 2f;

        private readonly Dictionary<ulong, float> volumes = new Dictionary<ulong, float>();

        public static VoiceVolumes Parse(string text)
        {
            var result = new VoiceVolumes();
            foreach (string entry in (text ?? string.Empty).Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                var parts = entry.Split(':');
                if (parts.Length == 2 && ulong.TryParse(parts[0].Trim(), out ulong id)
                    && int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int percent))
                    result[id] = percent / 100f;
            }
            return result;
        }

        public float this[ulong id]
        {
            get => volumes.TryGetValue(id, out float volume) ? volume : 1f;
            set
            {
                int percent = (int)Math.Round(Math.Max(0f, Math.Min(MAX, value)) * 100f);
                // Only the ones that were changed are worth remembering.
                if (percent == 100)
                    volumes.Remove(id);
                else
                    volumes[id] = percent / 100f;
            }
        }

        public override string ToString()
        {
            return string.Join(",", volumes.Select(x => $"{x.Key}:{(int)Math.Round(x.Value * 100f)}").ToArray());
        }
    }
}
