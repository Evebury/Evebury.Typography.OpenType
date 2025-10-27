using Evebury.Typography.OpenType.Metrics;
using Evebury.Typography.OpenType.Numerics;

namespace Evebury.Typography.OpenType.Text.Calculation
{
    internal class TextPart(Vector anchor, TextStyleRange textStyleRange, TextMetrics metrics)
    {
        public TextMetrics Metrics { get; set; } = metrics;

        public TextAnchor Text { get; set; } = new(anchor, textStyleRange, metrics);

        public void SetOffset(Vector offset) 
        {
            Text.Anchor = new(Text.Anchor.X + offset.X, Text.Anchor.Y + offset.Y);
        }
    }
}
