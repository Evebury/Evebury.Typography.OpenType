using Evebury.Typography.OpenType.Binary;
using Evebury.Typography.OpenType.Tables.Glyf;
using Evebury.Typography.OpenType.Tables.Head;
using System;
using System.IO;

namespace Evebury.Typography.OpenType.Tables
{
    //https://learn.microsoft.com/en-us/typography/opentype/spec/head

    /// <summary>
    /// head — Font Header Table
    /// </summary>
    /// <param name="table"></param>
    public sealed class HeadTable(Table table) : FontTable(table)
    {
        /// <summary>
        /// Version of the font header table
        /// </summary>
        public Head.Version Version { get; private set; }

        /// <summary>
        /// Revision Set by font manufacturer
        /// </summary>
        public float Revision { get; private set; }

        /// <summary>
        /// To compute: set it to 0, sum the entire font as uint32, then store 0xB1B0AFBA - sum. If the font is used as a component in a font collection file, the value of this field will be invalidated by changes to the file structure and font table directory, and must be ignored.
        /// </summary>
        internal uint ChecksumAdjustment { get; set; }
        /// <summary>
        /// Set to 0x5F0F3CF5
        /// </summary>
        internal uint MagicNumber { get; set; }
        
        /// <summary>
        /// Head Flags
        /// </summary>
        public HeadFlags Flags { get; private set; }
        
        /// <summary>
        /// Set to a value from 16 to 16384. Any value in this range is valid. In fonts that have TrueType outlines, a power of 2 is recommended as this allows performance optimization in some rasterizers.
        /// </summary>
        public ushort UnitsPerEm { get; private set; }
        
        /// <summary>
        /// Created
        /// </summary>
        public DateTime Created { get; private set; }

        /// <summary>
        ///  Modified
        /// </summary>
        public DateTime Modified { get; private set; }

        /// <summary>
        /// Bounds across all glyph bounding boxes;
        /// </summary>
        public GlyphBox GlyphBoundingBox { get; private set; }

        /// <summary>
        /// Bit 0: Bold (if set to 1)
        /// Bit 1: Italic (if set to 1) 
        /// Bit 2: Underline (if set to 1) 
        /// Bit 3: Outline (if set to 1) 
        /// Bit 4: Shadow (if set to 1) 
        /// Bit 5: Condensed (if set to 1) 
        /// Bit 6: Extended (if set to 1) 
        /// Bits 7-15: Reserved (set to 0)
        /// </summary>
        public ushort MacStyle { get; private set; }
        
        /// <summary>
        /// Smallest readable size in pixels
        /// </summary>
        public ushort LowestRecPPEM { get; private set; }
        
        /// <summary>
        /// Deprecated (Set to 2) 
        /// 0: Fully mixed directional glyphs
        /// 1: Only strongly left to right
        /// 2: Like 1 but also contains neutrals
        /// -1: Only strongly right to left
        /// -2: Like -1 but also contains neutrals
        /// </summary>
        internal short FontDirectionHint { get; set; }
        /// <summary>
        /// 0 for short offsets (Offset16), 1 for long (Offset32).
        /// </summary>
        
        public IndexToLocFormat IndexToLocFormat { get; private set; }
        /// <summary>
        /// 0 for current format
        /// </summary>
        public short GlyphDataFormat { get; private set; }


        /// <inheritdoc/>
        protected override void ReadData(BigEndianByteReader reader)
        {
            
            int major = reader.ReadUInt16();
            int minor = reader.ReadUInt16();
            Version = new Head.Version(major, minor);
            Revision = reader.ReadFixed();

            ChecksumAdjustment = reader.ReadUInt32();
            MagicNumber = reader.ReadUInt32();

            Flags = (HeadFlags) reader.ReadUInt16();
            UnitsPerEm = reader.ReadUInt16();

            Created = reader.ReadLONGDATETIME();
            Modified = reader.ReadLONGDATETIME();

            short xmin = reader.ReadInt16();
            short ymin = reader.ReadInt16();
            short xmax = reader.ReadInt16();
            short ymax = reader.ReadInt16();
            GlyphBoundingBox = new GlyphBox(xmin, ymin, xmax, ymax);
            
            MacStyle = reader.ReadUInt16();
            LowestRecPPEM = reader.ReadUInt16();
            FontDirectionHint = reader.ReadInt16();
            IndexToLocFormat = (IndexToLocFormat)reader.ReadInt16();
            GlyphDataFormat = reader.ReadInt16();
        }

        /// <inheritdoc/>
        public override Table GetTable()
        {
            using (MemoryStream stream = new())
            {
                BigEndianStreamWriter writer = new(stream);
                writer.WriteUInt16((ushort)Version.Major);
                writer.WriteUInt16((ushort)Version.Minor);
                writer.WriteFixed(Revision);
                writer.WriteUInt32(ChecksumAdjustment);// place holder for file checksum
                writer.WriteUInt32(MagicNumber);
                writer.WriteUInt16((ushort)Flags);
                writer.WriteUInt16(UnitsPerEm);
                writer.WriteLONGDATETIME(Created);
                writer.WriteLONGDATETIME(Modified);
                writer.WriteInt16(GlyphBoundingBox.Xmin);
                writer.WriteInt16(GlyphBoundingBox.Ymin);
                writer.WriteInt16(GlyphBoundingBox.Xmax);
                writer.WriteInt16(GlyphBoundingBox.Ymax);
                writer.WriteUInt16(MacStyle);
                writer.WriteUInt16(LowestRecPPEM);
                writer.WriteInt16(FontDirectionHint);
                writer.WriteInt16((short)IndexToLocFormat);
                writer.WriteInt16(GlyphDataFormat);
                SetData(stream.ToArray());
            }
            return base.GetTable();
        }
    }
}
