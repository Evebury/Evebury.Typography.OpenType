namespace Evebury.Typography.OpenType.Text
{
    /// <summary>
    /// Options
    /// </summary>
    public struct TextFrameOptions
    {
        /// <summary>
        /// OverFlow
        /// </summary>
        public OverFlowMode OverFlowMode { get; set; } = OverFlowMode.Auto;

        /// <summary>
        /// Align
        /// </summary>
        public Align Align { get; set; } = Align.Left;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="overFlowMode"></param>
        /// <param name="align"></param>
        public TextFrameOptions(OverFlowMode overFlowMode, Align align) 
        {
            OverFlowMode = overFlowMode;
            Align = align;
        }
    }
}
