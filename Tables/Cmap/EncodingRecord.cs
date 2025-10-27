using Evebury.Typography.OpenType.Binary;

namespace Evebury.Typography.OpenType.Tables.Cmap
{
    /// <summary>
    /// Cmap Encoding Record
    /// </summary>
    public sealed class EncodingRecord
    {
        /// <summary>
        /// Platform ID.
        /// </summary>
        public PlatformID PlatformID { get; private set; }

        /// <summary>
        /// Platform-specific encoding ID. see https://learn.microsoft.com/en-us/typography/opentype/spec/cmap
        /// </summary>
        public ushort EncodingID { get; private set; }

        /// <summary>
        /// Byte offset from beginning of table to the subtable for this encoding.
        /// </summary>
        public int Offset { get; private set; }

        /// <summary>
        /// Format sub table
        /// </summary>
        public SubTable SubTable { get; internal set; }

        private EncodingRecord() { }

        internal static EncodingRecord Initialize(BigEndianByteReader reader) 
        {
            EncodingRecord record = new()
            {
                PlatformID = (PlatformID)reader.ReadUInt16(),
                EncodingID = reader.ReadUInt16(),
                Offset = (int)reader.ReadUInt32()
            };
            return record;
        }
    }
}
