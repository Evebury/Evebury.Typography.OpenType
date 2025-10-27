namespace Evebury.Typography.OpenType.Metrics
{
    /// <summary>
    /// Line (StrikeOut or UnderLine)
    /// </summary>
    public sealed class TextLine
    {
        /// <summary>
        /// Suggested line width in points
        /// </summary>
        public float Width { get; internal set; }

        /// <summary>
        /// Thickness of the line stroke in points. Should be > 0.
        /// </summary>
        public float Thickness { get; internal set; }

        /// <summary>
        /// The position of the top of the line stroke relative to the baseline in points.
        /// </summary>
        public float YOffset { get; internal set; }
    }
}
