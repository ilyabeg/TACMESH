using TacMesh.Core.interfaces;
using TacMesh.Core.packet;

namespace TacMesh.Core.utils.serializers
{
    /// <summary>
    /// PacketHeader Serializer class. Serializes a PacketHeader into a byte stream,
    /// and Deserializers a byte stream back into a PacketHeader.
    /// </summary>
    public class PacketHeaderSerializer : IByteSerializer<PacketHeader>
    {
        /// <summary>
        /// Method that serializes all of the header fields into a byte stream
        /// </summary>
        /// <param name="header">The provided header to serialize</param>
        /// <returns>PacketHeader byte stream if successful</returns>
        public byte[] Serialize(PacketHeader header)
        {
            // byte stream exactly 76 bytes
            byte[] byteStream = new byte[PacketHeader.HEADER_SIZE];

            // byte writer to convert data into bytes and write to the stream 
            ByteWriter byteWriter = new ByteWriter(byteStream);

            byteWriter.WriteBytes(header.ProtocolVersion);
            byteWriter.WriteBytes((byte)header.MsgType);
            byteWriter.WriteBytes(header.MsgID);
            byteWriter.WriteBytes(header.SrcID, PacketHeader.LEGAL_STRING_LENGTH);
            byteWriter.WriteBytes(header.DstID, PacketHeader.LEGAL_STRING_LENGTH);
            byteWriter.WriteBytes(header.HopCount);
            byteWriter.WriteBytes(header.LogicalClock);
            byteWriter.WriteBytes(header.TTL);
            byteWriter.WriteBytes(header.Priority);
            byteWriter.WriteBytes(header.SenderCounter);

            return byteStream;
        }

        /// <summary>
        /// Method that serializes all of the header fields into a byte stream
        /// with an additional indicator to exlclude the HopCount field from the 
        /// serialization (sets HopCount as 1). This method is an overload for Serialize
        /// used primarily to serialize the PacketHeader into bytes for a valid signature
        /// since Packets which hopped, contain different values for the HopCount field,
        /// which will eventually fail a normal signature validation.
        /// </summary>
        /// <param name="header">The provided header to serialize</param>
        /// <param name="excludeHops">An indicator if to exclude the Header HopCount field</param>
        /// <returns>PacketHeader byte stream if successful</returns>
        public byte[] Serialize(PacketHeader header, bool excludeHops)
        {
            if (excludeHops == false) return Serialize(header);

            // byte stream exactly 76 bytes
            byte[] byteStream = new byte[PacketHeader.HEADER_SIZE];

            // byte writer to convert data into bytes and write to the stream 
            ByteWriter byteWriter = new ByteWriter(byteStream);

            byteWriter.WriteBytes(header.ProtocolVersion);
            byteWriter.WriteBytes((byte)header.MsgType);
            byteWriter.WriteBytes(header.MsgID);
            byteWriter.WriteBytes(header.SrcID, PacketHeader.LEGAL_STRING_LENGTH);
            byteWriter.WriteBytes(header.DstID, PacketHeader.LEGAL_STRING_LENGTH);
            byteWriter.WriteBytes(PacketHeader.DEFAULT_HOP); // static default hop count
            byteWriter.WriteBytes(header.LogicalClock);
            byteWriter.WriteBytes(header.TTL);
            byteWriter.WriteBytes(header.Priority);
            byteWriter.WriteBytes(header.SenderCounter);

            return byteStream;
        }

        /// <summary>
        /// Method that deserializes a byte stream into a PacketHeader object
        /// </summary>
        /// <param name="byteStream">The provided header byte stream to deserialize</param>
        /// <returns>A deserialized PacketHeader object if successful</returns>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown if the provided header byte stream doesn't match the header size bytes
        /// </exception>
        public PacketHeader Deserialize(byte[] byteStream)
        {
            // reject byte streams shorter than the header size
            if (byteStream.Length != PacketHeader.HEADER_SIZE)
                throw new ArgumentOutOfRangeException($"Unable to Deserialize due to: Provided byte stream was not {PacketHeader.HEADER_SIZE} bytes");

            ByteReader reader = new ByteReader(byteStream);
            int len = PacketHeader.LEGAL_STRING_LENGTH;

            return new PacketHeader(
                p_version: reader.ReadByte(),
                msgType: (PacketType)reader.ReadByte(),
                msgID: reader.ReadGuid(),
                srcID: reader.ReadString(len),
                dstID: reader.ReadString(len),
                hopCount: reader.ReadByte(),
                logicalClock: reader.ReadLong(),
                ttl: reader.ReadLong(),
                priority: reader.ReadByte(),
                senderCounter: reader.ReadLong()
            );
        }
    }
}
