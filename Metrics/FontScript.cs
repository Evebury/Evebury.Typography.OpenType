namespace Evebury.Typography.OpenType.Metrics
{
    /// <summary>
    /// Script (SuperScript or SubScript)
    /// </summary>
    public struct FontScript
    {
        /// <summary>
        /// The recommended horizontal size in font design units for sub-/superscripts for this font. Should be > 0.
        /// </summary>
        public short XSize { get; internal set; }

        /// <summary>
        /// The recommended vertical size in font design units for sub-/superscripts for this font. Should be > 0.
        /// </summary>
        public short YSize { get; internal set; }

        /// <summary>
        /// The recommended horizontal offset in font design units for sub-/superscripts for this font.
        /// </summary>
        public short XOffset { get; internal set; }

        /// <summary>
        /// The recommended vertical offset in font design units from the baseline for sub-/superscripts for this font.
        /// </summary>
        public short YOffset { get; internal set; }
    }
}
