using Evebury.Typography.OpenType.Numerics;
using Evebury.Typography.OpenType.Tables.Glyf;
using System.Collections.Generic;

namespace Evebury.Typography.OpenType.Render.Contour
{
    /// <summary>
    /// Glyph Contour
    /// </summary>
    public class GlyphContour
    {
        /// <summary>
        /// BoundingBox of this glyph (inclusive width and height)
        /// </summary>
        public Rectangle BoundingBox { get; set; }

        /// <summary>
        /// Glyph Type DEFAULT or COMPOSITE
        /// </summary>
        public GlyphType Type { get; private set; }

        /// <summary>
        /// Index or code point of this glyph
        /// </summary>
        public int Index { get; set; }

        /// <summary>
        /// Optional glyph instructions
        /// </summary>
        public byte[] Instructions { get; private set; }

        /// <summary>
        /// All glyph contour paths
        /// </summary>
        public GlyphPath[] Paths { get; private set; }

        private GlyphContour() { }

        internal static GlyphContour Create(Glyph glyph, Dictionary<int, Glyph> glyphs)
        {

            if (glyph.Contours == null) return null;

            GlyphContour contour = new()
            {
                Type = glyph.Type,
                Index = glyph.Index,
                Instructions = glyph.Instructions,
            };

            List<GlyphPath> paths = GetGlyphPaths(glyph);
            if (glyph.Type == GlyphType.COMPOSITE)
            {
                foreach (CompositeGlyph compositeGlyph in glyph.Composites)
                {
                    Glyph composite = glyphs[compositeGlyph.Index];
                    GlyphContour compositeOutLine = GetComposite(composite);
                    compositeOutLine.Transform(compositeGlyph.Matrix);
                    paths.AddRange(compositeOutLine.Paths);
                }
            }
            contour.Paths = [.. paths];
            float minX = float.MaxValue;
            float minY = float.MaxValue;
            float maxX = 0;
            float maxY = 0;
            foreach (GlyphPath path in paths)
            {
                Rectangle rectangle = path.BoundingBox;
                if (rectangle.X < minX) minX = rectangle.X;
                if (rectangle.Y < minY) minY = rectangle.Y;
                if (rectangle.X > maxX) maxX = rectangle.X;
                if (rectangle.Y > maxY) maxY = rectangle.Y;

            }
            contour.BoundingBox = new(minX, minY, maxX - minX, maxY - minY);
            return contour;
        }

        internal void Transform(Matrix matrix)
        {
            BoundingBox = Rectangle.Transform(BoundingBox, matrix);
            foreach (GlyphPath path in Paths)
            {
                path.BoundingBox = Rectangle.Transform(path.BoundingBox, matrix);
                for (int i = 0; i < path.Length; i++)
                {
                    GlyphPoint point = path.Points[i];
                    point.Point = Vector.Transform(point.Point, matrix);
                    path.Points[i] = point;
                }
            }
        }

        private static GlyphContour GetComposite(Glyph glyph)
        {
            GlyphContour contour = new()
            {
                Type = glyph.Type,
                Index = glyph.Index,
            };
            List<GlyphPath> paths = GetGlyphPaths(glyph);
            contour.Paths = [.. paths];
            return contour;
        }

        private static List<GlyphPath> GetGlyphPaths(Glyph glyph)
        {
            List<GlyphPath> paths = [];
            if (glyph.Contours == null) return paths;
            foreach (Tables.Glyf.Contour contour in glyph.Contours)
            {
                paths.Add(new GlyphPath(contour));
            }
            return paths;
        }

    }
}
