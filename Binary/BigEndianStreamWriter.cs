using System;
using System.IO;

namespace Evebury.Typography.OpenType.Binary
{
    internal class BigEndianStreamWriter(Stream stream)
    {
        private readonly Stream _stream = stream;

        public long Position
        {
            get { return _stream.Position; }
            set { _stream.Position = value; }
        }

        public void WriteInt16(int value)
        {
            WriteByte((byte)(value >> 8));
            WriteByte((byte)value);
        }

        public void WriteInt32(int value)
        {
            WriteByte((byte)(value >> 24));
            WriteByte((byte)(value >> 16));
            WriteByte((byte)(value >> 8));
            WriteByte((byte)value);
        }

        public void WriteUInt16(uint value)
        {
            WriteByte((byte)(value >> 8));
            WriteByte((byte)value);
        }

        public void WriteUInt32(uint value)
        {
            WriteByte((byte)(value >> 24));
            WriteByte((byte)(value >> 16));
            WriteByte((byte)(value >> 8));
            WriteByte((byte)value);
        }

        public void WriteLONGDATETIME(DateTime dateTime) 
        {
            DateTime start = new(1904, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            long value = (long)(dateTime - start).TotalSeconds;

            WriteByte((byte)(value >> 56));
            WriteByte((byte)(value >> 48));
            WriteByte((byte)(value >> 40));
            WriteByte((byte)(value >> 32));
            WriteByte((byte)(value >> 24));
            WriteByte((byte)(value >> 16));
            WriteByte((byte)(value >> 8));
            WriteByte((byte)value);

        }

        public void WriteInt64(long value)
        {
            WriteByte((byte)(value >> 56));
            WriteByte((byte)(value >> 48));
            WriteByte((byte)(value >> 40));
            WriteByte((byte)(value >> 32));
            WriteByte((byte)(value >> 24));
            WriteByte((byte)(value >> 16));
            WriteByte((byte)(value >> 8));
            WriteByte((byte)value);
        }

        public void WriteFixed(float value) 
        {
            WriteInt32((int)(value * 65536));
        }


        public void WriteF2DOT14(float value) 
        {
            WriteInt16((short)(value * 16384.0f));
        }



        public void WriteByte(byte value)
        {
            _stream.WriteByte(value);
        }


        public void WriteBytes(byte[] value)
        {
            for (int i = 0; i < value.Length; i++)
            {
                WriteByte(value[i]);
            }
        }

        public byte[] GetBytes()
        {
            using (MemoryStream stream = new())
            {
                _stream.Position = 0;
                _stream.CopyTo(stream);
                return stream.ToArray();
            }
        }
    }
}
