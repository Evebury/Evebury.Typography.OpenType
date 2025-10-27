using Evebury.Typography.OpenType.Tables;
using Evebury.Typography.OpenType.Tables.Glyf;
using Evebury.Typography.OpenType.Tables.Head;
using Evebury.Typography.OpenType.Tables.OS2;

namespace Evebury.Typography.OpenType.Metrics
{
    /// <summary>
    /// Metrics
    /// </summary>
    public class FontMetrics
    {
        /// <summary>
        /// Set to a value from 16 to 16384. Any value in this range is valid. In fonts that have TrueType outlines, a power of 2 is recommended as this allows performance optimization in some rasterizers.
        /// </summary>
        public short UnitsPerEm { get; private set; }

        /// <summary>
        /// Subscript
        /// </summary>
        public FontScript SubScript { get; private set; }

        /// <summary>
        /// Superscript
        /// </summary>
        public FontScript SuperScript { get; private set; }

        /// <summary>
        /// Strikeout
        /// </summary>
        public FontLine StrikeOut { get; private set; }

        /// <summary>
        /// This metric specifies the distance between the baseline and the approximate height of non-ascending lowercase letters measured in font design units. This value would normally be specified by a type designer but in situations where that is not possible, for example when a legacy font is being converted, the value may be set equal to the top of the unscaled and unhinted glyph bounding box of the glyph encoded at U+0078 (LATIN SMALL LETTER X). If no glyph is encoded in this position the field should be set to 0.
        /// </summary>
        public short XHeight { get; private set; }

        /// <summary>
        /// This metric specifies the distance between the baseline and the approximate height of uppercase letters measured in font design units. This value would normally be specified by a type designer but in situations where that is not possible, for example when a legacy font is being converted, the value may be set equal to the top of the unscaled and unhinted glyph bounding box of the glyph encoded at U+0048 (LATIN CAPITAL LETTER H). If no glyph is encoded in this position the field should be set to 0.
        /// </summary>
        public short CapHeight { get; private set; }

        /// <summary>
        /// ascender to baseline
        /// </summary>
        public short Ascender { get; private set; }

        /// <summary>
        /// descender below baseline (negative value)
        /// </summary>
        public short Descender { get; private set; }

        /// <summary>
        /// optional line gap
        /// </summary>
        public short LineGap { get; private set; }

        /// <summary>
        /// LineHeight  = Ascender - Descender + LineGap
        /// </summary>
        public short LineHeight => (short)(Ascender - Descender + LineGap);

        /// <summary>
        /// Indicates the visual weight (degree of blackness or thickness of strokes) of the characters in the font. Values from 1 to 1000 are valid.
        /// </summary>
        public short WeightClass { get; private set; }

        /// <summary>
        /// Indicates a relative change from the normal aspect ratio (width to height ratio) as specified by a font designer for the glyphs in a font.
        /// </summary>
        public WidthClass WidthClass { get; private set; }

        /// <summary>
        /// Bounds across all glyph bounding boxes;
        /// </summary>
        public GlyphBox GlyphBoundingBox { get; private set; }

        /// <summary>
        /// Italic angle in counter-clockwise degrees from the vertical. Zero for upright text, negative for text that leans to the right (forward).
        /// </summary>
        public float ItalicAngle { get; private set; }

        /// <summary>
        /// Head Flags
        /// </summary>
        public HeadFlags Flags { get; private set; }

        /// <summary>
        /// Optional suggested underline
        /// </summary>
        public FontLine UnderLine { get; private set; }


        internal FontMetrics() { }

        internal void Set(HeadTable table)
        {
            UnitsPerEm = (short)table.UnitsPerEm;
            GlyphBoundingBox = table.GlyphBoundingBox;
            Flags = table.Flags;
        }

        internal void Set(HheaTable table)
        {
            Ascender = table.Ascender;
            Descender = table.Descender;
            LineGap = table.LineGap;
        }

        internal void Set(PostTable table) 
        {
            ItalicAngle = table.ItalicAngle;
            UnderLine = new(table.UnderLinePosition, table.UnderLineThickness);
        }

        internal void Set(OS2Table table)
        {
            if (table.UseTypoMetrics)
            {
                Ascender = table.TypoAscender;
                Descender = table.TypoDescender;
                LineGap = table.TypoLineGap;
            }

            SubScript = new()
            {
                XOffset = table.SubScriptXOffset,
                YOffset = table.SubScriptYOffset,
                XSize = table.SubScriptXSize,
                YSize = table.SubScriptYSize,
            };

            SuperScript = new()
            {
                YSize = table.SuperScriptYSize,
                XOffset = table.SuperScriptXOffset,
                XSize = table.SuperScriptXSize,
                YOffset = table.SuperScriptYSize,
            };

            StrikeOut = new(table.StrikeOutPosition, table.StrikeOutSize);

            CapHeight = table.CapHeight;
            XHeight = table.CapHeight;
            WeightClass = table.WeightClass;
            WidthClass = table.WidthClass;
        }
    }
}
