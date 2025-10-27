using Evebury.Typography.OpenType.Metrics;
using Evebury.Typography.OpenType.Tables;
using System.Text;

namespace Evebury.Typography.OpenType.Fonts.Pdf.Data
{
    internal class Descriptor
    {
        /// <summary>
        /// (Required, except for Type 3 fonts) The maximum height above the baseline reached 
        /// by glyphs in this font, excluding the height of glyphs for accented characters.
        /// </summary>
        public short Ascent { get; set; }

        /// <summary>
        /// (Required, except for Type 3 fonts) The maximum depth below the baseline reached 
        /// by glyphs in this  The value is a negative number.
        /// </summary>
        public short Descent { get; set; }

        /// <summary>
        /// (Required for fonts that have Latin characters, except for Type 3 fonts) The vertical
        /// coordinate of the top of flat capital letters, measured from the baseline.
        /// </summary>
        public short CapHeight { get; set; }

        /// <summary>
        /// (Required) A collection of flags defining various characteristics of the 
        /// </summary>
        public ushort Flags { get; set; }

        /// <summary>
        /// (Required, except for Type 3 fonts) A rectangle (see Section 3.8.4, “Rectangles”),
        /// expressed in the glyph coordinate system, specifying the font bounding box. This 
        /// is the smallest rectangle enclosing the shape that would result if all of the 
        /// glyphs of the font were placed with their origins coincident and then filled.
        /// </summary>
        public string FontBBox { get; set; }

        /// <summary>
        /// (Required) The angle, expressed in degrees counterclockwise from the vertical, of
        /// the dominant vertical strokes of the  (For example, the 9-o’clock position is 90 
        /// degrees, and the 3-o’clock position is –90 degrees.) The value is negative for fonts 
        /// that slope to the right, as almost all italic fonts do.
        /// </summary>
        public float ItalicAngle { get; set; }

        /// <summary>
        /// (Optional) The font’s x height: the vertical coordinate of the top of flat nonascending
        /// lowercase letters (like the letter x), measured from the baseline, in fonts that have 
        /// Latin characters. Default value: 0.
        /// </summary>
        public short XHeight { get; set; }

        /// <summary>
        /// (Required, except for Type 3 fonts) The thickness, measured horizontally, of the dominant 
        /// vertical stems of glyphs in the 
        /// </summary>
        public short StemV { get; set; }

        /// <summary>
        /// (Optional) The thickness, measured vertically, of the dominant horizontal stems 
        /// of glyphs in the  Default value: 0.
        /// </summary>
        public short StemH { get; set; }

        /// <summary>
        /// (Optional; PDF 1.5; strongly recommended for Type 3 fonts in Tagged PDF documents)
        /// A string specifying the preferred font family name. For example, for the font 
        /// Times Bold Italic, the FontFamily is Times.
        /// </summary>
        public string FontFamily { get; set; }

        /// <summary>
        /// (Optional; PDF 1.5; strongly recommended for Type 3 fonts in Tagged PDF documents)
        /// The font stretch value. It must be one of the following names (ordered from 
        /// narrowest to widest): UltraCondensed, ExtraCondensed, Condensed, SemiCondensed, 
        /// Normal, SemiExpanded, Expanded, ExtraExpanded or UltraExpanded.
        /// Note: The specific interpretation of these values varies from font to  
        /// For example, Condensed in one font may appear most similar to Normal in another.
        /// </summary>
        public string FontStretch { get; set; }

        /// <summary>
        /// (Optional; PDF 1.5; strongly recommended for Type 3 fonts in Tagged PDF documents)
        /// The weight (thickness) component of the fully-qualified font name or font specifier.
        /// The possible values are 100, 200, 300, 400, 500, 600, 700, 800, or 900, where each
        /// number indicates a weight that is at least as dark as its predecessor. A value of 
        /// 400 indicates a normal weight; 700 indicates bold.
        /// Note: The specific interpretation of these values varies from font to  
        /// For example, 300 in one font may appear most similar to 500 in another.
        /// </summary>
        public short FontWeight { get; set; }

        /// <summary>
        /// (Optional) The spacing between baselines of consecutive lines of text.
        /// Default value: 0.
        /// </summary>
        public float Leading { get; set; }

        /// <summary>
        /// (Optional) The average width of glyphs in the  Default value: 0.
        /// </summary>
        public float AvgWidth { get; set; }

        /// <summary>
        /// (Optional) The maximum width of glyphs in the  Default value: 0.
        /// </summary>
        public float MaxWidth { get; set; }

        /// <summary>
        /// (Optional) The width to use for character codes whose widths are not specified in a 
        /// font dictionary’s Widths array. This has a predictable effect only if all such codes 
        /// map to glyphs whose actual widths are the same as the value of the MissingWidth entry.
        /// Default value: 0.
        /// </summary>
        public float MissingWidth { get; set; }


        public Descriptor()
        {
        }

        internal void Set(string fontFamily, FontMetrics metrics) 
        {
            FontFamily = fontFamily;
            Ascent = metrics.Ascender;
            Descent = (short)(-1 * metrics.Descender);
            CapHeight = metrics.CapHeight;
            XHeight = metrics.XHeight;
            FontBBox = $"[{metrics.GlyphBoundingBox.Xmin} {metrics.GlyphBoundingBox.Ymin} {metrics.GlyphBoundingBox.Xmax} {metrics.GlyphBoundingBox.Ymax}]";
            Flags = (ushort)metrics.Flags;
            FontWeight = metrics.WeightClass;
            float w = metrics.WeightClass / 65.0f;
            StemV = (short)(w * w + 65.5f);
            if (metrics.WidthClass != Tables.OS2.WidthClass.Normal) FontStretch = metrics.WidthClass.ToString();
            ItalicAngle = metrics.ItalicAngle;
        }

        internal string Write(string postScriptCIDName) 
        {
            StringBuilder sb = new();
            sb.Append("/Type/FontDescriptor");
            sb.Append($"/Ascent {Ascent}");
            sb.Append($"/Descent {Descent}");
            sb.Append($"/CapHeight {CapHeight}");
            if (FontStretch != null) sb.Append($"/FontStretch/{FontStretch}");
            sb.Append($"/FontWeight {FontWeight}");
            sb.Append($"/Flags {Flags}");
            if(XHeight > 0)  sb.Append($"/XHeight {XHeight}");
            sb.Append($"/StemV {StemV}");
            sb.Append($"/FontBBox{FontBBox}");
            sb.Append($"/FontName/{postScriptCIDName}");
            if(ItalicAngle > 0) sb.Append($"/ItalicAngle {ItalicAngle}");
            return sb.ToString();
        }
       
    }
}
