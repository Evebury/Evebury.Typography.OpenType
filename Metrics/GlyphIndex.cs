namespace Evebury.Typography.OpenType.Metrics
{
    /// <summary>
    /// CMap Index
    /// </summary>
    public struct GlyphIndex
    {
        /// <summary>
        /// Minimal Glyph Index contained in font
        /// </summary>
        public int LowerBound { get; private set; }

        /// <summary>
        /// Maximum Glyph Index contained in font
        /// </summary>
        public int UpperBound { get; private set; }

        internal GlyphIndex(int lowerBound, int upperBound) 
        {
            LowerBound = lowerBound;
            UpperBound = upperBound;
        }
    }
}
