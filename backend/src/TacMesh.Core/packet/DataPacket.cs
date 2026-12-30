using System.Collections;
using System.Text;
using TacMesh.Core.utils.design;

namespace TacMesh.Core.packet
{
    public class DataPacket
    {
        /// <summary>
        /// Maximum Packet size in bytes
        /// </summary>
        public const int MaxPacketSize = 1500;

        /// <summary>
        /// Packet Signature size in bytes
        /// </summary>
        public const int SignatureSize = 64;

        // packet fields
        public PacketHeader PacketHeader { get; private set; }
        public byte[] Payload { get; private set; }
        public byte[] Signature { get; private set; }

        // constructor
        public DataPacket(PacketHeader packetHeader, byte[] payload, byte[] signature)
        {
            PacketHeader = packetHeader;
            Payload = payload;
            Signature = signature;
        }

        // format the packet
        public override string ToString()
        {
            StringBuilder str = new StringBuilder();

            // title area
            str.AppendLine("╔════════════════════════════════════════════════════════════════════════╗");

            string title = $" DATA PACKET";
            str.AppendLine($"║{title.PadRight(ConsoleDesign._72_padRight)}║");

            str.AppendLine("╚════════════════════════════════════════════════════════════════════════╝");

            if (PacketHeader != null)
            {
                str.Append(PacketHeader.ToString());
            }

            // payload area
            int payloadBytes = Payload.Length;

            str.AppendLine("┌────────────────────────────────────────────────────────────────────────┐");
            string payloadTitle = $" PAYLOAD (Size: {payloadBytes} Bytes)";
            str.AppendLine($"│{payloadTitle.PadRight(ConsoleDesign._72_padRight)}│");
            str.AppendLine("├────────────────────────────────────────────────────────────────────────┤");

            if (payloadBytes == 0)
            {
                str.AppendLine($"│ {"[EMPTY]".PadRight(ConsoleDesign._70_padRight)} │");
            }
            else
            {
                // split payload string into lines of max 70 characters 
                int maxLineLen = 70;
                IEnumerable payloadChunks = Payload.Chunk(maxLineLen);

                foreach (var chunk in payloadChunks)
                {
                    str.AppendLine($"│ {Encoding.UTF8.GetString((byte[])chunk).PadRight(maxLineLen)} │");
                }

                str.AppendLine("├────────────────────────────────────────────────────────────────────────┤");
                str.AppendLine($"│ {Encoding.UTF8.GetString(Signature ?? Encoding.UTF8.GetBytes("None")).PadRight(maxLineLen)} │");
            }

            str.AppendLine("└────────────────────────────────────────────────────────────────────────┘");

            return str.ToString();
        }

        /// <summary>
        /// Overriden Equals() to treat different packet references with the same 
        /// MsgID Guid as the same exact packets
        /// </summary>
        /// <param name="obj"></param>
        /// <returns>If this packet is equal to the obj packet</returns>
        public override bool Equals(object? obj)
        {
            if (obj is DataPacket other)
            {
                return PacketHeader.MsgID == other.PacketHeader.MsgID;
            }
            return false;
        }

        /// <summary>
        /// Overriden GetHashCode() for comparing
        /// </summary>
        /// <returns>The hashcode of the packet message id</returns>
        public override int GetHashCode() => PacketHeader.MsgID.GetHashCode();
    }
}
