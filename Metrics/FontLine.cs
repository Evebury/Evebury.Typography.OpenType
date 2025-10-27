namespace Evebury.Typography.OpenType.Metrics
{
    /// <summary>
    /// Line (StrikeOut or UnderLine)
    /// </summary>
    public struct FontLine
    {
        /// <summary>
        /// Thickness of the line stroke in design units. Should be > 0.
        /// </summary>
        public short Thickness { get; private set; }

        /// <summary>
        /// The position of the top of the line stroke relative to the baseline in design units.
        /// </summary>
        public short YOffset { get; private set; }

        internal FontLine(short yOffset, short thickness)
        {
            YOffset = yOffset;
            Thickness = thickness;
        }
    }
}
