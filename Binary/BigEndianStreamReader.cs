using System.IO;

namespace Evebury.Typography.OpenType.Binary
{
    internal class BigEndianStreamReader(Stream stream)
    {
        private readonly Stream _stream = stream;

        public long Position
        {
            get { return _stream.Position; }
            set { _stream.Position = value; }
        }

        public uint ReadUInt32()
        {
            return (uint)ReadByte() << 24 | (uint)ReadByte() << 16 | (uint)ReadByte() << 8 | ReadByte();
        }

        public byte ReadByte()
        {
            return (byte)_stream.ReadByte();
        }

        public ushort ReadUInt16()
        {
            return (ushort)((uint)ReadByte() << 8 | ReadByte());
        }

        public byte[] ReadBytes(int length)
        {
            byte[] bytes = new byte[length];
            for (int i = 0; i < length; i++)
            {
                bytes[i] = ReadByte();
            }
            return bytes;
        }
    }
}
