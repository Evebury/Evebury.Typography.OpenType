namespace Evebury.Typography.OpenType.Metrics
{
    /// <summary>
    /// Text Metrics
    /// </summary>
    public class TextMetrics
    {
        /// <summary>
        /// Recommended pointsize in points
        /// </summary>
        public float PointSize { get; internal set; }

        /// <summary>
        /// The recommended horizontal offset in points
        /// </summary>
        public float XOffset { get; internal set; }

        /// <summary>
        /// The recommended vertical offset in points from the baseline
        /// </summary>
        public float YOffset { get; internal set; }

        /// <summary>
        /// Total advance width in points
        /// </summary>
        public float Width { get; internal set; }

        /// <summary>
        /// Text height in points (Ascender - Descender)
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


        /// <summary>
        /// Optional strikeout default null only set if requested by TextStyle.StrikeOut = true
        /// </summary>
        public TextLine StrikeOut { get; internal set; }


        /// <summary>
        /// Optional underline default null only set if requested by TextStyle.UnderLine = true
        /// </summary>
        public TextLine UnderLine { get; internal set; }

        internal TextMetrics() {}
    }
}
