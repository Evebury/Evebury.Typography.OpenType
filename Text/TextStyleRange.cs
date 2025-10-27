using Evebury.Typography.OpenType.Graphics;
using System;

namespace Evebury.Typography.OpenType.Text
{
    /// <summary>
    /// TextStyleRange
    /// </summary>
    public class TextStyleRange : TextStyle, ITextStyleRange
    {
        /// <summary>
        /// The font to use
        /// </summary>
        public Font Font { get; private set; }

        /// <summary>
        /// The fill to use
        /// </summary>
        public Fill Fill { get; private set; }

        /// <summary>
        /// Default set to 1.2 (LineHeight will be set to Pointsize * Leading)
        /// </summary>
        public float Leading { get; set; } = 1.2f;

        /// <summary>
        /// Text of the range
        /// </summary>
        public string Text { get; internal set; }


        /// <summary>
        /// TextStyleRange
        /// </summary>
        /// <param name="font">the font</param>
        /// <param name="fill">fill color</param>
        /// <param name="pointSize">pointsize in points</param>
        /// <param name="text">the text</param>
        /// <exception cref="ArgumentNullException">if font is null</exception>
        /// <exception cref="ArgumentOutOfRangeException">if text is null or empty or pointsize smaller or equal 0 or larger than 100</exception>
        public TextStyleRange(Font font, Fill fill, float pointSize, string text) : base(pointSize)
        {
            ArgumentNullException.ThrowIfNull(font);
            if (pointSize <= 0 || pointSize > 100) throw new ArgumentOutOfRangeException(nameof(pointSize));
            if (string.IsNullOrEmpty(text)) throw new ArgumentOutOfRangeException(nameof(text));
            Font = font;
            Fill = fill;
            PointSize = pointSize;
            Text = text;
        }

        internal TextStyleRange Clone()
        {
            return new TextStyleRange(Font, Fill, PointSize, Text)
            {
                Leading = Leading,
                ScriptType = ScriptType,
                UnderLine = UnderLine,
                StrikeOut = StrikeOut
            };
        }

    }
}
