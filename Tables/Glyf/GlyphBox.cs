namespace Evebury.Typography.OpenType.Tables.Glyf
{
    /// <summary>
    /// Glyph bounds
    /// </summary>
    public struct GlyphBox
    {
        /// <summary>
        /// X min
        /// </summary>
        public short Xmin { get; private set; }

        /// <summary>
        /// Y min
        /// </summary>
        public short Ymin { get; private set; }

        /// <summary>
        /// X max
        /// </summary>
        public short Xmax { get; private set; }

        /// <summary>
        /// Y max
        /// </summary>
        public short Ymax { get; private set; }


        internal GlyphBox(short xMin, short yMin, short xMax, short yMax)
        {
            Xmin = xMin;
            Ymin = yMin;
            Xmax = xMax;
            Ymax = yMax;
        }
    }
}
