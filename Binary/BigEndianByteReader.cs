using System;
using System.Text;

namespace Evebury.Typography.OpenType.Binary
{
    //https://learn.microsoft.com/en-us/typography/opentype/spec/otff


    /// <summary>
    /// Big endian byte table reader
    /// </summary>
    /// <param name="bytes"></param>
    public class BigEndianByteReader(byte[] bytes)
    {
        /// <summary>
        /// Byte content in big endian format 
        /// </summary>
        private readonly byte[] _bytes = bytes;


        /// <summary>
        /// Returns the byte lenghth
        /// </summary>
        public int Length => _bytes.Length;

        /// <summary>
        /// Pointer for reading bytes
        /// </summary>
        public int Position { get; set; } = 0;


        #region int
        /// <summary>
        /// Reads a 8-bit signed integer.
        /// </summary>
        /// <returns>8-bit signed integer.</returns>
        public short ReadInt8()
        {
            return ReadByte();
        }

        /// <summary>
        /// Reads a 16-bit signed integer.
        /// </summary>
        /// <returns>16-bit signed integer.</returns>
        public short ReadInt16()
        {
            return (short)(ReadByte() << 8 | ReadByte());
        }

        /// <summary>
        /// Reads a 32-bit signed integer.
        /// </summary>
        /// <returns>32-bit signed integer.</returns>
        public int ReadInt32()
        {
            return ReadByte() << 24 | ReadByte() << 16 | ReadByte() << 8 | ReadByte();
        }

        /// <summary>
        /// Reads a long
        /// </summary>
        /// <returns></returns>
        public long ReadInt64()
        {
            return (uint)ReadByte() << 56 | (uint)ReadByte() << 48 | (uint)ReadByte() << 40 | (uint)ReadByte() << 32 |
                (uint)ReadByte() << 24 | (uint)ReadByte() << 16 | (uint)ReadByte() << 8 | ReadByte();
        }
        #endregion

        #region uint
        /// <summary>
        /// Reads a 8-bit unsigned integer.
        /// </summary>
        /// <returns>8-bit unsigned integer.</returns>
        public ushort ReadUInt8()
        {
            return ReadByte();
        }

        /// <summary>
        /// Reads a 16-bit unsigned integer.
        /// </summary>
        /// <returns>16-bit unsigned integer.</returns>
        public ushort ReadUInt16()
        {
            return (ushort)((uint)ReadByte() << 8 | ReadByte());
        }

        /// <summary>
        /// Reads a 24-bit unsigned integer.
        /// </summary>
        /// <returns>24-bit unsigned integer.</returns>
        public uint ReadUInt24()
        {
            return (uint)ReadByte() << 16 | (uint)ReadByte() << 8 | ReadByte();
        }

        /// <summary>
        /// Reads a 32-bit unsigned integer.
        /// </summary>
        /// <returns>32-bit unsigned integer.</returns>
        public uint ReadUInt32()
        {
            return (uint)ReadByte() << 24 | (uint)ReadByte() << 16 | (uint)ReadByte() << 8 | ReadByte();
        }
        #endregion


        /// <summary>
        /// Reads 32-bit signed fixed-point number (16.16)
        /// </summary>
        /// <returns>float</returns>
        public float ReadFixed()
        {
            return (float)Math.Round(ReadInt32() / 65536d, 3);
        }

        /// <summary>
        /// Reads an int16 that describes a quantity in font design units.
        /// </summary>
        /// <returns>16-bit signed integer</returns>
        public short ReadFWORD()
        {
            return ReadInt16();
        }


        /// <summary>
        /// 16-bit signed fixed number with the low 14 bits of fraction (2.14).
        /// </summary>
        /// <returns>float</returns>
        public float ReadF2DOT14()
        {
            return ReadInt16() / 16384.0f;
        }

        /// <summary>
        /// Date and time represented in number of seconds since 12:00 midnight, January 1, 1904, UTC. The value is represented as a signed 64-bit integer.
        /// </summary>
        /// <returns>DateTime</returns>
        public DateTime ReadLONGDATETIME()
        {
            long value = ReadInt64();
            DateTime dateTime = new(1904, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            return  dateTime.AddSeconds(value);
        }

        /// <summary>
        /// Array of four uint8s (length = 32 bits) used to identify a table, design-variation axis, script, language system, feature, or baseline.
        /// </summary>
        /// <returns>string</returns>
        public string ReadTag()
        {
            byte[] bytes = ReadBytes(4);
            return Encoding.ASCII.GetString(bytes);
        }


        /// <summary>
        /// 8-bit offset to a table, same as uint8, NULL offset = 0x00
        /// </summary>
        /// <returns></returns>
        public ushort ReadOffset8()
        {
            return ReadUInt8();
        }


        /// <summary>
        /// Short offset to a table, same as uint16, NULL offset = 0x0000
        /// </summary>
        /// <returns></returns>
        public ushort ReadOffset16()
        {
            return ReadUInt16();
        }

        /// <summary>
        /// 24-bit offset to a table, same as uint24, NULL offset = 0x000000
        /// </summary>
        /// <returns></returns>
        public uint ReadOffset24()
        {
            return ReadUInt24();
        }


        /// <summary>
        /// Long offset to a table, same as uint32, NULL offset = 0x00000000
        /// </summary>
        /// <returns></returns>
        public uint ReadOffset32()
        {
            return ReadUInt32();
        }

        /// <summary>
        /// Reads a byte array for given length
        /// </summary>
        /// <param name="length"></param>
        /// <returns>byte[length]</returns>
        public byte[] ReadBytes(int length)
        {
            byte[] bytes = new byte[length];
            for (int i = 0; i < length; i++)
            {
                bytes[i] = ReadByte();
            }
            return bytes;
        }


        /// <summary>
        /// Reads a byte at current position and increases the position for next byte
        /// </summary>
        /// <returns>byte</returns>
        public byte ReadByte()
        {
            return _bytes[Position++];
        }












    }
}
