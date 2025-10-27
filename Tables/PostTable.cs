using Evebury.Typography.OpenType.Binary;

namespace Evebury.Typography.OpenType.Tables
{
    //https://learn.microsoft.com/en-us/typography/opentype/spec/post

    /// <summary>
    /// post — PostScript Table
    /// </summary>
    /// <param name="table"></param>
    public sealed class PostTable(Table table) : FontTable(table)
    {
        /// <summary>
        /// 0x00010000 for version 1.0
        /// 0x00020000 for version 2.0
        /// 0x00025000 for version 2.5 (deprecated)
        /// 0x00030000 for version 3.0
        /// </summary>
        public Post.Version Version { get; private set; }

        /// <summary>
        /// Italic angle in counter-clockwise degrees from the vertical. Zero for upright text, negative for text that leans to the right (forward).
        /// </summary>
        public float ItalicAngle { get; private set; }

        /// <summary>
        /// Suggested y-coordinate of the top of the underline.
        /// </summary>
        public short UnderLinePosition { get; private set; }

        /// <summary>
        /// Suggested values for the underline thickness. In general, the underline thickness should match the thickness of the underscore character (U+005F LOW LINE), and should also match the strikeout thickness, which is specified in the OS/2 table.
        /// </summary>
        public short UnderLineThickness { get; private set; }

        /// <inheritdoc/>
        protected override void ReadData(BigEndianByteReader reader)
        {
            Version = (Post.Version)reader.ReadUInt32();
            ItalicAngle = reader.ReadFixed();
            UnderLinePosition = reader.ReadFWORD();
            UnderLineThickness = reader.ReadFWORD();

            //Todo other data : nice to have

        }
    }
}
