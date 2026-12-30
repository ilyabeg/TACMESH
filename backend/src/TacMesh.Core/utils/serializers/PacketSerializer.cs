using TacMesh.Core.interfaces;
using TacMesh.Core.packet;

namespace TacMesh.Core.utils.serializers
{
    public class PacketSerializer : IByteSerializer<DataPacket>
    {
        // header serializer
        private static readonly PacketHeaderSerializer _headerSerializer = new();

        /// <summary>
        /// Serializes the provided data packet into a byte array
        /// </summary>
        /// <param name="dataPacket">The provided DataPacket for serialization</param>
        /// <returns>The serialized bytes of the DataPacket</returns>
        public byte[] Serialize(DataPacket dataPacket)
        {
            // serialize the header first
            //
            byte[] headerBytes = _headerSerializer.Serialize(dataPacket.PacketHeader);

            // serialize the payload
            //
            byte[] payloadBytes = dataPacket.Payload;

            // serialize the signature
            //
            byte[] signature = dataPacket.Signature;

            // concatenate the byte arrays into 1 continuous byte array
            // by using the spread operator
            //
            return [.. headerBytes, .. payloadBytes, .. signature];
        }

        /// <summary>
        /// Deserializes the provided byte array into a data packet
        /// </summary>
        /// <param name="packetBytes">The provided DataPacket for deserialization</param>
        /// <returns>The deserialized DataPacket</returns>
        public DataPacket Deserialize(byte[] packetBytes)
        {
            // deserialize the first 76 header bytes first
            //
            byte[] headerBytes = packetBytes.AsSpan().Slice(start: 0, PacketHeader.HEADER_SIZE).ToArray();
            PacketHeader header = _headerSerializer.Deserialize(headerBytes);

            // deserialize the payload
            //
            int payloadLength = packetBytes.Length - PacketHeader.HEADER_SIZE - DataPacket.SignatureSize;
            byte[] payloadBytes = packetBytes.AsSpan().Slice(start: PacketHeader.HEADER_SIZE, payloadLength).ToArray();

            // deserialize the signature
            //
            int signatureStart = PacketHeader.HEADER_SIZE + payloadLength;
            byte[] signature = packetBytes.AsSpan().Slice(start: signatureStart, length: DataPacket.SignatureSize).ToArray();

            // return the full data packet
            //
            return new DataPacket(header, payloadBytes, signature);
        }
    }
}
