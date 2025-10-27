using Evebury.Typography.OpenType.Binary;
using System.Collections.Generic;

namespace Evebury.Typography.OpenType.Tables.Cmap
{
    /// <summary>
    /// Format 0: Byte encoding table
    /// Format 0 was the standard mapping subtable used on older Macintosh platforms but is not required on newer Apple platforms.
    /// </summary>
    public sealed class Format0 : Format
    {
        /// <summary>
        /// This is the length in bytes of the subtable.
        /// </summary>
        public ushort Length { get; private set; }

        /// <summary>
        /// For requirements on use of the language field, see “Use of the language field in 'cmap' subtables” in this document.
        /// </summary>
        public ushort Language { get; private set; }


        /// <summary>
        /// An array that maps character codes to glyph index values.
        /// </summary>
        public ushort[] GlyphArray { get; private set; } = new ushort[256];

        internal Format0() { }

        internal override void Read(BigEndianByteReader reader)
        {
            Length = reader.ReadUInt16();
            Language = reader.ReadUInt16();
            for (int i = 0; i < 256; i++)
            {
                GlyphArray[i] = reader.ReadByte();
            }
        }

        internal override Dictionary<int, int> GetCmap()
        {
            Dictionary<int, int> cmap = new Dictionary<int, int>(256);
            for (int i = 0; i < 256; i++) 
            {
                cmap.Add(i, GlyphArray[i]);
            }
            return cmap;
        }
    }
}
