namespace Evebury.Typography.OpenType.Tables.Cmap
{
    /// <summary>
    /// Formats
    /// </summary>
    public enum FormatID : ushort 
    {
        /// <summary>
        /// Format 0: Byte encoding table
        /// </summary>
        Format0 = 0,
        /// <summary>
        /// Format 2: High byte mapping through table
        /// </summary>
        Format2 = 2,
        /// <summary>
        /// Format 4: Segment mapping to delta values
        /// </summary>
        Format4 = 4, 
        /// <summary>
        /// Format 6: Trimmed table mapping
        /// </summary>
        Format6 = 6,
        /// <summary>
        /// Format 8: mixed 16-bit and 32-bit coverage
        /// </summary>
        Format8 = 8,      
        /// <summary>
        /// Format 10: Trimmed array
        /// </summary>
        Format10 = 10,
        /// <summary>
        /// Format 12: Segmented coverage
        /// </summary>
        Format12 = 12,
        /// <summary>
        /// Format 13: Many-to-one range mappings
        /// </summary>
        Format13 = 13,
        /// <summary>
        /// Format 14: Unicode variation sequences
        /// </summary>
        Format14 = 14,
    }
}
