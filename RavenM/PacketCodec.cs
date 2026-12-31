using System;
using System.IO;
using System.IO.Compression;

namespace RavenM
{
    /// <summary>
    /// Turns serialized data into the bytes that we send, and back.
    /// </summary>
    public static class PacketCodec
    {
        /// <summary>
        /// Most packets are tiny, and compressing those makes them larger more often than not.
        /// </summary>
        public const int CompressionThreshold = 256;

        private static int nextSequence = 0;

        public static byte[] Encode(PacketType type, Guid sender, byte[] data)
        {
            var packet = new Packet
            {
                Id = type,
                sender = sender,
                Sequence = nextSequence++,
                Compressed = false,
                data = data,
            };

            if (data.Length >= CompressionThreshold)
            {
                var compressed = Compress(data);

                // Voice for example is compressed already.
                if (compressed.Length < data.Length)
                {
                    packet.Compressed = true;
                    packet.data = compressed;
                }
            }

            using var stream = new MemoryStream(packet.data.Length + 32);
            using (var writer = new ProtocolWriter(stream))
            {
                writer.Write(packet);
            }
            return stream.ToArray();
        }

        /// <summary>
        /// The data of a packet, ready to be read.
        /// </summary>
        public static Stream OpenData(Packet packet)
        {
            var input = new MemoryStream(packet.data);

            if (!packet.Compressed)
                return input;

            // Unpack everything at once. The reader asks for single bytes most of the time,
            // and each of those would be a call into zlib otherwise.
            var output = new MemoryStream(packet.data.Length * 4);
            using (var inflate = new DeflateStream(input, CompressionMode.Decompress))
            {
                inflate.CopyTo(output);
            }
            output.Position = 0;
            return output;
        }

        private static byte[] Compress(byte[] data)
        {
            using var output = new MemoryStream(data.Length);
            using (var deflate = new DeflateStream(output, CompressionLevel.Optimal, leaveOpen: true))
            {
                deflate.Write(data, 0, data.Length);
            }
            return output.ToArray();
        }
    }
}
