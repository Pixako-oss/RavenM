using System;

namespace RavenM
{
    /// <summary>
    /// A general packet to be sent over the wire.
    /// </summary>
    public class Packet
    {
        // The host reads the ID and sender to relay a packet, so these always come first.
        public PacketType Id;

        public Guid sender;

        /// <summary>
        /// Counts up with each packet of the same sender.
        /// </summary>
        public int Sequence;

        public bool Compressed;

        public byte[] data;
    }
}
