using Evebury.Typography.OpenType.Render;
using Evebury.Typography.OpenType.Render.Contour;

namespace Evebury.Typography.OpenType.Fonts.Raster
{
    /// <summary>
    /// Font for rastering glyps to rgba32 bytes
    /// </summary>
    public class Font : Render.Font
    {
        /// <inheritdoc/>
        public override bool UseHinting => true;

        /// <summary>
        /// Dots per Inch default = 72
        /// </summary>
        public short Dpi { get; set; } = 72;

        /// <summary>
        /// Resolution default = screen 96
        /// </summary>
        public short Resolution { get; set; } = 96;


        /// <summary>
        /// Gets a Glyph for a character can be null if glyph is empty
        /// </summary>
        /// <param name="char"></param>
        /// <param name="style"></param>
        /// <returns></returns>
        public Glyph GetGlyph(char @char, GlyphStyle style) 
        {
            float em = Metrics.UnitsPerEm;
            float scale = style.PointSize / em;
            scale *= Resolution/(float)Dpi;//points to pixels

            //todo scale to optional script

            Tables.Glyf.Glyph glyph = GetGlyphForChar(@char);
            if (glyph.IsEmpty) return null;

            GlyphContour contour = GetGlyphContour(glyph, scale);
            ApplyHinting(contour);


            //


            return new Glyph();
        }
    }
}
