namespace Evebury.Typography.OpenType.Tables.Glyf
{
    /// <summary>
    /// Contour Point
    /// </summary>
    public struct ContourPoint 
    {
        /// <summary>
        /// X
        /// </summary>
        public short X { get; private set; }

        /// <summary>
        /// Y
        /// </summary>
        public short Y { get; private set; }

        /// <summary>
        /// Flag
        /// </summary>
        public ContourPointFlags Flags { get; private set; }

        internal ContourPoint(short x, short y, ContourPointFlags flags) 
        {
            X = x;
            Y = y;
            Flags = flags;
        }
    }
}
