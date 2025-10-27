namespace Evebury.Typography.OpenType.Tables
{
    /// <summary>
    /// Font format
    /// </summary>
    public enum FontFormat : uint
    {
        /// <summary>
        /// OpenType fonts that contain TrueType outlines should use the value of 0x00010000 for sfntVersion.
        /// </summary>
        TrueType = 0x00010000,
        /// <summary>
        /// fonts containing CFF data (version 1 or 2) should use 0x4F54544F ('OTTO', when re-interpreted as a Tag) for sfntVersion.
        /// </summary>
        Compact = 0x4F54544F
    }
}
