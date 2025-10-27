using System;

namespace Evebury.Typography.OpenType.Tables.OS2
{
    /// <summary>
    /// Selection flags
    /// </summary>
    [Flags]
    public enum SelectionFlags : ushort
    {
        /// <summary>
        /// Font contains italic or oblique glyphs, otherwise they are upright.
        /// </summary>
        ITALIC = 0x0000,
        /// <summary>
        /// Glyphs are underscored
        /// </summary>
        UNDERSCORE = 0x0001,
        /// <summary>
        /// Glyphs have their foreground and background reversed.
        /// </summary>
        NEGATIVE = 0x0002,
        /// <summary>
        /// Outline (hollow) glyphs, otherwise they are solid.
        /// </summary>
        OUTLINED = 0x0004,
        /// <summary>
        /// Glyphs are overstruck.
        /// </summary>
        STRIKEOUT = 0x0008,
        /// <summary>
        /// Glyphs are emboldened.
        /// </summary>
        BOLD = 0x0010,
        /// <summary>
        /// Glyphs are in the standard weight/style for the font.
        /// </summary>
        REGULAR = 0x0020,
        /// <summary>
        /// If set, it is strongly recommended that applications use OS/2.sTypoAscender - OS/2.sTypoDescender + OS/2.sTypoLineGap as the default line spacing for this font.
        /// </summary>
        USE_TYPO_METRICS = 0x0040,
        /// <summary>
        /// The font has 'name' table strings consistent with a weight/width/slope family without requiring use of name IDs 21 and 22.
        /// </summary>
        WWS = 0x080,
        /// <summary>
        /// Font contains oblique glyphs.
        /// </summary>
        OBLIQUE = 0x0100,
        /// <summary>
        /// bits 10- 15 are reserved; set to 0.
        /// </summary>
        RESERVED = 0xFC00,
           
    }
}
