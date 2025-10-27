using Evebury.Typography.OpenType.Binary;
using System.Collections.Generic;

namespace Evebury.Typography.OpenType.Tables.Cmap
{
    /// <summary>
    /// Format 4: Segment mapping to delta values
    /// </summary>
    public sealed class Format4 : Format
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
        /// Segment count
        /// </summary>
        public ushort SegCount { get; private set; }

        /// <summary>
        /// 2 × segCount.
        /// </summary>
        public ushort SegCountX2
        {
            get
            {
                return (ushort)(2 * SegCount);
            }
        }


        /// <summary>
        /// Maximum power of 2 less than or equal to segCount, times 2 
        /// ((2**floor(log2(segCount))) * 2, where “**” is an exponential operator)
        /// </summary>
        public ushort SearchRange
        {
            get
            {
                int index;
                for (index = 1; index <= SegCount; index <<= 1) ;
                return (ushort)index;
            }
        }

        /// <summary>
        /// EntrySelector
        /// </summary>
        public ushort EntrySelector
        {
            get
            {
                int Power;
                for (Power = 1; 1 << Power <= SegCount; Power++) ;
                return (ushort)(Power - 1);
            }
        }

        /// <summary>
        /// segCount times 2, minus searchRange ((segCount* 2) - searchRange)
        /// </summary>
        public ushort RangeShift
        {
            get
            {
                return (ushort)(SegCountX2 - SearchRange);
            }
        }

        /// <summary>
        /// Segments
        /// </summary>
        public Segment[] Segments { get; private set; }

        /// <summary>
        /// An array that maps character codes to glyph index values.
        /// </summary>
        public ushort[] GlyphArray { get; private set; }

        internal Format4() { }


        internal override void Read(BigEndianByteReader reader)
        {
            Length = reader.ReadUInt16();
            Language = reader.ReadUInt16();
            SegCount = (ushort)(reader.ReadUInt16() / 2);

            reader.Position += 6; // skip search range, entry selector and range shift they are calculated

            Segments = new Segment[SegCount];

            for (int i = 0; i < SegCount; i++)
            {
                Segments[i] = new Segment()
                {
                    EndCode = reader.ReadUInt16(),
                };
            }

            reader.ReadUInt16(); //skip reserved padding

            for (int i = 0; i < SegCount; i++)
            {
                Segments[i].StartCode = reader.ReadUInt16();
            }

            for (int i = 0; i < SegCount; i++)
            {
                Segments[i].IdDelta = reader.ReadInt16();
            }

            for (int i = 0; i < SegCount; i++)
            {
                Segments[i].IdRangeOffset = (ushort)(reader.ReadUInt16() / 2);
            }

            int glyphCount = (Length - 16 - 8 * SegCount) / 2;
            GlyphArray = new ushort[glyphCount];
            for (int i = 0; i < glyphCount; i++)
            {
                GlyphArray[i] = reader.ReadUInt16();
            }
        }

        internal override Dictionary<int, int> GetCmap()
        {
            Dictionary<int, int> cmap = new Dictionary<int, int>();
            for (int i = 0; i < SegCount; i++)
            {
                Segment segment = Segments[i];
                for (int c = segment.StartCode; c <= segment.EndCode; c++)
                {
                    if (segment.IdRangeOffset == 0)
                    {
                        int glyphIndex = (c + segment.IdDelta) % 65536;
                        cmap.Add(c, glyphIndex);
                    }
                    else
                    {
                        int offset = segment.IdRangeOffset + (c - segment.StartCode);
                        int glyphArrayIndex = offset - SegCount + i;
                        int glyphIndex = GlyphArray[glyphArrayIndex];
                        cmap.Add(c, glyphIndex);
                    }
                }
            }
            return cmap;
        }
    }
}
