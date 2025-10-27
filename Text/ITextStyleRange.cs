using Evebury.Typography.OpenType.Graphics;

namespace Evebury.Typography.OpenType.Text
{
    /// <summary>
    /// Interface for TextStyleRange and Text elements
    /// </summary>
    internal interface ITextStyleRange
    {
        /// <summary>
        /// PointSize in points
        /// </summary>
        float PointSize { get; }

        /// <summary>
        /// Font
        /// </summary>
        Font Font { get; }

        /// <summary>
        /// Fill
        /// </summary>
        Fill Fill { get; }

        /// <summary>
        /// Text
        /// </summary>
        string Text { get; }
    }
}
