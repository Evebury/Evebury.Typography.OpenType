namespace Evebury.Typography.OpenType.Metrics
{
    /// <summary>
    /// Glyph Metrics
    /// </summary>
    public class GlyphMetrics
    {
        /// <summary>
        /// Left side bearing in points
        /// </summary>
        public float LeftSideBearing { get; internal set; }
        
        /// <summary>
        /// Width in points (= AdvanceWidth - LeftSideBearing - RightSideBearing)
        /// </summary>
        public float Width => AdvanceWidth - LeftSideBearing - RightSideBearing;

        /// <summary>
        /// Advance Width
        /// </summary>
        public float AdvanceWidth { get; internal set; }

        /// <summary>
        /// Right side bearing in points
        /// </summary>
        public float RightSideBearing { get; internal set; }

        /// <summary>
        /// Height in points (Ascender - Descender)
        /// </summary>
        public float Height => Ascender - Descender;

        /// <summary>
        /// Ascender in points
        /// </summary>
        public float Ascender { get; internal set; }

        /// <summary>
        /// Descender in points
        /// </summary>
        public float Descender { get; internal set; }

        /// <summary>
        /// BaseLine in points (== Ascender)
        /// </summary>
        public float BaseLine => Ascender;

        internal GlyphMetrics() { }
    }
}
