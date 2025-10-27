using Evebury.Typography.OpenType.Numerics;

namespace Evebury.Typography.OpenType.Render.Contour
{
    /// <summary>
    /// A closed glyph contour path
    /// </summary>
    public class GlyphPath
    {
        /// <summary>
        /// BoundingBox of this path (inclusive width and height)
        /// </summary>
        public Rectangle BoundingBox { get; set; }

        /// <summary>
        /// Number of points in this path
        /// </summary>
        public int Length { get; private set; }

        /// <summary>
        /// Glyph contour points
        /// </summary>
        public GlyphPoint[] Points { get; private set; }

        internal GlyphPath(Tables.Glyf.Contour contour)
        {
            float minX = float.MaxValue;
            float minY = float.MaxValue;
            float maxX = 0;
            float maxY = 0;

            Length = contour.Points.Length;
            Points = new GlyphPoint[Length];
            for (int i = 0; i < Length; i++)
            {
                GlyphPoint point = new(contour.Points[i]);
                Points[i] = point;

                float px = point.Point.X;
                float py = point.Point.Y;

                if (px < minX) minX = px;
                if (px > maxX) maxX = px;
                if (py < minY) minY = py;
                if (py > maxY) maxY = py;
            }
            BoundingBox = new(minX, minY, maxX - minX, maxY - minY);
        }
    }
}
