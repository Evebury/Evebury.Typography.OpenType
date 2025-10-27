namespace Evebury.Typography.OpenType.Text
{
    /// <summary>
    /// Overflow mode
    /// </summary>
    public enum OverFlowMode
    {
        /// <summary>
        /// Auto grows pageitem height to fit all content
        /// </summary>
        Auto = 0,
        /// <summary>
        /// Reduce font point size to a minimum of 2pt to fit text
        /// </summary>
        PointSize = 1,
        /// <summary>
        /// Auto grows pageitem height to fit all content and sizes width down to actual content
        /// </summary>
        Size = 2,
        /// <summary>
        /// Disables all overflow
        /// </summary>
        None = 9,
    }
}
