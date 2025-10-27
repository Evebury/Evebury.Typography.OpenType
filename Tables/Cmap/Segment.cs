namespace Evebury.Typography.OpenType.Tables.Cmap
{
    /// <summary>
    /// Cmap Segment
    /// </summary>
    public class Segment
    {
        /// <summary>
        /// Start character code
        /// </summary>
        public ushort StartCode { get; internal set; }

        /// <summary>
        /// End characterCode, last=0xFFFF.
        /// </summary>
        public ushort EndCode { get; internal set; }

        /// <summary>
        /// Delta
        /// </summary>
        public short IdDelta { get; internal set; }

        /// <summary>
        /// Offset
        /// </summary>
        public ushort IdRangeOffset { get; internal set; }

        internal Segment() { }

    }
}
