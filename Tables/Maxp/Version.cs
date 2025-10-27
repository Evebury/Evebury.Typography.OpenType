namespace Evebury.Typography.OpenType.Tables.Maxp
{
    /// <summary>
    /// Version
    /// </summary>
    public enum Version : uint
    {
        /// <summary>
        /// Fonts with TrueType outlines must use Version 1.0 of this table, where all data is required.
        /// </summary>
        TrueType = 0x00010000,
        /// <summary>
        /// Fonts with CFF or CFF2 outlines must use Version 0.5 of this table, specifying only the numGlyphs field.
        /// </summary>
        Compact = 0x00005000,
    }
}
