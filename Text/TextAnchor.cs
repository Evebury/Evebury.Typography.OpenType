using Evebury.Typography.OpenType.Graphics;
using Evebury.Typography.OpenType.Metrics;
using Evebury.Typography.OpenType.Numerics;

namespace Evebury.Typography.OpenType.Text
{
    /// <summary>
    /// Text anchor
    /// </summary>
    public class TextAnchor : ITextStyleRange
    {
        /// <summary>
        /// Anchor aligned to character top y 
        /// </summary>
        public Vector Anchor { get; set; }

        /// <summary>
        /// Optional underline metrics
        /// </summary>
        public TextLine UnderLine { get; private set; }

        /// <summary>
        /// Optional strikeout metrics
        /// </summary>
        public TextLine StrikeOut { get; private set; }

        /// <inheritdoc/>
        public float PointSize { get; private set; }

        /// <inheritdoc/>
        public Font Font { get; private set; }

        /// <inheritdoc/>
        public Fill Fill { get; private set; }

        /// <inheritdoc/>
        public string Text { get; private set; }

        internal TextAnchor(Vector anchor, TextStyleRange textStyleRange, TextMetrics metrics)
        {
            Anchor = anchor;
            PointSize = textStyleRange.PointSize;
            Fill = textStyleRange.Fill;
            Font = textStyleRange.Font;
            Text = textStyleRange.Text;
            UnderLine = metrics.UnderLine;
            StrikeOut = metrics.StrikeOut;
        }
    }
}
