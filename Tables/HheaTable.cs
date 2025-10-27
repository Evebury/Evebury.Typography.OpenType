using Evebury.Typography.OpenType.Binary;
using System.IO;

namespace Evebury.Typography.OpenType.Tables
{
    //https://learn.microsoft.com/en-us/typography/opentype/spec/hhea

    /// <summary>
    /// hhea — Horizontal Header Table
    /// </summary>
    /// <param name="table"></param>
    public sealed class HheaTable(Table table) : FontTable(table)
    {
        /// <summary>
        /// 0x00010000 for version 1.0
        /// </summary>
        public uint Version { get; private set; }
        /// <summary>
        /// Typographic ascent. (Distance from baseline of highest ascender)
        /// </summary>
        public short Ascender { get; private set; }
        /// <summary>
        /// Typographic descent. (Distance from baseline of lowest descender)
        /// </summary>
        public short Descender { get; private set; }
        /// <summary>
        /// Typographic line gap. Negative lineGap values are treated as zero in some legacy platform implementations.
        /// </summary>
        public short LineGap { get; private set; }
        /// <summary>
        /// Maximum advance width value in 'hmtx' table
        /// </summary>
        public short AdvanceWidthMax { get; private set; }
        /// <summary>
        /// Minimum left sidebearing value in 'hmtx' table for glyphs with contours (empty glyphs should be ignored).
        /// </summary>
        public short MinLeftSideBearing { get; private set; }
        /// <summary>
        /// Minimum right sidebearing value; calculated as min(aw - (lsb + xMax - xMin)) for glyphs with contours (empty glyphs should be ignored).
        /// </summary>
        public short MinRightSideBearing { get; private set; }
        /// <summary>
        /// Max(lsb + (xMax - xMin)).
        /// </summary>
        public short XMaxExtent { get; private set; }
        /// <summary>
        /// Used to calculate the slope of the cursor (rise/run); 1 for vertical.
        /// </summary>
        public short CaretSlopeRise { get; private set; }
        /// <summary>
        /// 0 for vertical.
        /// </summary>
        public short CaretSlopeRun { get; private set; }
        /// <summary>
        /// The amount by which a slanted highlight on a glyph needs to be shifted to produce the best appearance. Set to 0 for non-slanted fonts
        /// </summary>
        public short CaretOffset { get; private set; }
        /// <summary>
        /// 0 for current format
        /// </summary>
        public short MetricDataFormat { get; private set; }
        /// <summary>
        /// Number of hMetric entries in 'hmtx' table
        /// </summary>
        public short NumberOfHMetrics { get; private set; }


        /// <inheritdoc/>
        protected override void ReadData(BigEndianByteReader reader)
        {
            Version = reader.ReadUInt32();
            Ascender = reader.ReadInt16();
            Descender = reader.ReadInt16();
            LineGap = reader.ReadInt16();
            AdvanceWidthMax = (short)reader.ReadUInt16();
            MinLeftSideBearing = reader.ReadInt16();
            MinRightSideBearing = reader.ReadInt16();
            XMaxExtent = reader.ReadInt16();
            CaretSlopeRise = reader.ReadInt16();
            CaretSlopeRun = reader.ReadInt16();
            CaretOffset = reader.ReadInt16();
            reader.Position += 8; //skip 4 reserved int16 = 8 bytes
            MetricDataFormat = reader.ReadInt16();
            NumberOfHMetrics = (short)reader.ReadUInt16();
        }

        /// <inheritdoc/>
        public override Table GetTable()
        {
            using (MemoryStream stream = new())
            {
                BigEndianStreamWriter writer = new(stream);
                writer.WriteUInt32(Version);
                writer.WriteInt16(Ascender);
                writer.WriteInt16(Descender);
                writer.WriteInt16(LineGap);
                writer.WriteUInt16((ushort)AdvanceWidthMax);
                writer.WriteInt16(MinLeftSideBearing);
                writer.WriteInt16(MinRightSideBearing);
                writer.WriteInt16(XMaxExtent);
                writer.WriteInt16(CaretSlopeRise);
                writer.WriteInt16(CaretSlopeRun);
                writer.WriteInt16(CaretOffset);
                writer.WriteInt16(0);//Reserved1
                writer.WriteInt16(0);//Reserved2
                writer.WriteInt16(0);//Reserved3
                writer.WriteInt16(0);//Reserved4
                writer.WriteInt16(MetricDataFormat);
                writer.WriteUInt16((ushort)NumberOfHMetrics);
                SetData(stream.ToArray());

            }
            return base.GetTable();
        }
    }
}
