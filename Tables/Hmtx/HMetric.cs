namespace Evebury.Typography.OpenType.Tables.Hmtx
{
    /// <summary>
    /// Horizontal metric
    /// </summary>
    public struct HMetric
    {
        /// <summary>
        /// Glyph id
        /// </summary>
        public int GlyphID { get; private set; }


        /// <summary>
        /// Paired
        /// </summary>
        public bool IsPaired { get; private set; }

 
        /// <summary>
        /// Advance width
        /// </summary>
        public ushort AdvanceWidth { get; private set; }

        /// <summary>
        /// Left side bearing
        /// </summary>
        public short LeftSideBearing { get; private set; }

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="glyphID"></param>
        /// <param name="advanceWidth"></param>
        /// <param name="leftSideBearing"></param>
        public HMetric(int glyphID, ushort advanceWidth, short leftSideBearing) 
        {
            GlyphID = glyphID;
            AdvanceWidth = advanceWidth;
            LeftSideBearing = leftSideBearing;
            IsPaired = true;
        }

        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="glyphID"></param>
        /// <param name="leftSideBearing"></param>
        public HMetric(int glyphID, short leftSideBearing)
        {
            GlyphID = glyphID;
            AdvanceWidth = 0;
            LeftSideBearing = leftSideBearing;
            IsPaired = false;
        }
    }
}
