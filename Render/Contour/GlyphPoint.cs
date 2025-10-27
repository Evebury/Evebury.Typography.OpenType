using Evebury.Typography.OpenType.Numerics;
using Evebury.Typography.OpenType.Tables.Glyf;


namespace Evebury.Typography.OpenType.Render.Contour
{
    /// <summary>
    /// A glyph contour point for rendering
    /// </summary>
    /// <param name="contourPoint"></param>
    public struct GlyphPoint(ContourPoint contourPoint)
    {
        /// <summary>
        /// If true this point is on a curve
        /// </summary>
        public bool IsOnCurve { get; set; } = contourPoint.Flags.HasFlag(ContourPointFlags.ON_CURVE_POINT);

        /// <summary>
        /// The actual point
        /// </summary>
        public Vector Point { get; set; } = new Vector(contourPoint.X, contourPoint.Y);
    }
}
