using Evebury.Typography.OpenType.Binary;
using System.IO;

namespace Evebury.Typography.OpenType.Tables
{
    //https://learn.microsoft.com/en-us/typography/opentype/spec/maxp

    /// <summary>
    /// maxp — Maximum Profile
    /// </summary>
    /// <param name="table"></param>
    public sealed class MaxpTable(Table table) : FontTable(table)
    {
        /// <summary>
        /// 0x00010000 for version 1.0
        /// 0x00005000 for version 0.5
        /// </summary>
        public Maxp.Version Version { get; private set; }
        /// <summary>
        /// The number of glyphs in the font.
        /// </summary>
        public ushort NumberOfGlyphs { get; private set; }
        /// <summary>
        /// Maximum points in a non-composite glyph.
        /// </summary>
        public ushort MaxPoints { get; private set; }
        /// <summary>
        /// Maximum contours in a non-composite glyph.
        /// </summary>
        public ushort MaxContours { get; private set; }
        /// <summary>
        /// Maximum points in a composite glyph.
        /// </summary>
        public ushort MaxCompositePoints { get; private set; }
        /// <summary>
        /// Maximum contours in a composite glyph.
        /// </summary>
        public ushort MaxCompositeContours { get; private set; }
        /// <summary>
        /// 1 if instructions do not use the twilight zone (Z0), or 2 if instructions do use Z0; should be set to 2 in most cases.
        /// </summary>
        public ushort MaxZones { get; private set; }
        /// <summary>
        /// Maximum points used in Z0.
        /// </summary>
        public ushort MaxTwilightPoints { get; private set; }
        /// <summary>
        /// Number of Storage Area locations.
        /// </summary>
        public ushort MaxStorage { get; private set; }
        /// <summary>
        /// Number of FDEFs, equal to the highest function number + 1.
        /// </summary>
        public ushort NumberOfFunctionDefs { get; private set; }
        /// <summary>
        /// Number of IDEFs.
        /// </summary>
        public ushort NumberOfInstructionDefs { get; private set; }
        /// <summary>
        /// Maximum stack depth across Font Program ('fpgm' table), CVT Program ('prep' table) and all glyph instructions (in the 'glyf' table).
        /// </summary>
        public ushort MaxStackElements { get; private set; }
        /// <summary>
        /// Maximum byte count for glyph instructions.
        /// </summary>
        public ushort MaxSizeOfInstructions { get; private set; }
        /// <summary>
        /// Maximum number of components referenced at “top level” for any composite glyph.
        /// </summary>
        public ushort MaxComponentElements { get; private set; }
        /// <summary>
        /// Maximum levels of recursion; 1 for simple components.
        /// </summary>
        public ushort MaxComponentDepth { get; private set; }

        /// <inheritdoc/>
        protected override void ReadData(BigEndianByteReader reader)
        {
            Version = (Maxp.Version) reader.ReadUInt32();
            NumberOfGlyphs = reader.ReadUInt16();
            
            if (Version == Maxp.Version.TrueType)
            {
                MaxPoints = reader.ReadUInt16();
                MaxContours = reader.ReadUInt16();
                MaxCompositePoints = reader.ReadUInt16();
                MaxCompositeContours = reader.ReadUInt16();
                MaxZones = reader.ReadUInt16();
                MaxTwilightPoints = reader.ReadUInt16();
                MaxStorage = reader.ReadUInt16();
                NumberOfFunctionDefs = reader.ReadUInt16();
                NumberOfInstructionDefs = reader.ReadUInt16();
                MaxStackElements = reader.ReadUInt16();
                MaxSizeOfInstructions = reader.ReadUInt16();
                MaxComponentElements = reader.ReadUInt16();
                MaxComponentDepth = reader.ReadUInt16();
            }
        }

        /// <inheritdoc/>
        public override Table GetTable()
        {
            using (MemoryStream stream = new())
            {
                BigEndianStreamWriter writer = new(stream);
                writer.WriteUInt32((uint)Version);
                writer.WriteUInt16(NumberOfGlyphs);
                if (Version == Maxp.Version.TrueType)
                {
                    writer.WriteUInt16(MaxPoints);
                    writer.WriteUInt16(MaxContours);
                    writer.WriteUInt16(MaxCompositePoints);
                    writer.WriteUInt16(MaxCompositeContours);
                    writer.WriteUInt16(MaxZones);
                    writer.WriteUInt16(MaxTwilightPoints);
                    writer.WriteUInt16(MaxStorage);
                    writer.WriteUInt16(NumberOfFunctionDefs);
                    writer.WriteUInt16(NumberOfInstructionDefs);
                    writer.WriteUInt16(MaxStackElements);
                    writer.WriteUInt16(MaxSizeOfInstructions);
                    writer.WriteUInt16(MaxComponentElements);
                    writer.WriteUInt16(MaxComponentDepth);
                }
                SetData(stream.ToArray());
            }
            return base.GetTable();
        }
    }
}
