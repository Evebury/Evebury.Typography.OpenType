using Evebury.Typography.OpenType.Numerics;
using Evebury.Typography.OpenType.Render.Contour;
using Evebury.Typography.OpenType.Render.Hint;
using Evebury.Typography.OpenType.Tables;
using Evebury.Typography.OpenType.Tables.Glyf;
using System.Collections.Generic;

namespace Evebury.Typography.OpenType.Render
{
    /// <summary>
    /// Base Render Font
    /// </summary>
    public abstract class Font : OpenType.Font
    {
        private Dictionary<int, Glyph> _glyphs;
        private HintTable _hintTable;


        /// <summary>
        /// Use hinting
        /// </summary>
        public abstract bool UseHinting { get; }



        /// <summary>
        /// Gets a scaled glyph contour (including composite contours) for rendering or hinting
        /// </summary>
        /// <param name="glyph"></param>
        /// <param name="scale">set to 1 for no scaling</param>
        /// <param name="setOffset">if false will not set the offset to the boundingbox x and y values</param>
        /// <returns></returns>
        protected GlyphContour GetGlyphContour(Glyph glyph, float scale, bool setOffset = true)
        {
            GlyphContour contour = GlyphContour.Create(glyph, _glyphs);
            Matrix matrix = Matrix.CreateScale(scale);
            if (setOffset) matrix.Translation = new(-contour.BoundingBox.X * scale, -contour.BoundingBox.Y * scale);
            contour.Transform(matrix);
            return contour;
        }


        /// <summary>
        /// Applies hinting to the contour
        /// </summary>
        /// <param name="contour"></param>
        protected void ApplyHinting(GlyphContour contour) 
        {
            if (!UseHinting) return;
            //TODO hint this contour
        }


        /// <inheritdoc/>
        protected override void Load(Dictionary<Tag, FontTable> defaultTables, List<Table> tables)
        {
            GlyfTable glyfTable = defaultTables[Tag.Glyf] as GlyfTable;
            _glyphs = glyfTable.Glyphs;

            if (!UseHinting) return;

            _hintTable = new();

            MaxpTable maxpTable = defaultTables[Tag.Maxp] as MaxpTable;
            _hintTable.NumberOfInstructionDefs = maxpTable.NumberOfInstructionDefs;
            _hintTable.NumberOfFunctionDefs = maxpTable.NumberOfFunctionDefs;
            _hintTable.MaxTwilightPoints = maxpTable.MaxTwilightPoints;
            _hintTable.MaxStorage = maxpTable.MaxStorage;
            _hintTable.MaxStackElements = maxpTable.MaxStackElements;

            Table table;

            table = tables.Find(e => e.Tag == Tag.Fpgm);
            if (table != null)
            {
                _hintTable.FpgmTable = table.Bytes;
            }

            table = tables.Find(e => e.Tag == Tag.Prep);
            if (table != null)
            {
                _hintTable.PrepTable = table.Bytes;
            }

            table = tables.Find(e => e.Tag == Tag.Cvt);
            if (table != null)
            {
                CvtTable cvtTable = new(table);
                cvtTable.ReadData();
                _hintTable.CvtTable = cvtTable.ControlValues;
            }

        }

    }
}
