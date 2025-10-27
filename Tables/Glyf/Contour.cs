namespace Evebury.Typography.OpenType.Tables.Glyf
{
    /// <summary>
    /// Glyph contour
    /// </summary>
    public class Contour
    {
        /// <summary>
        /// Contour points
        /// </summary>
        public ContourPoint[] Points { get; private set; }

        internal Contour(ContourPoint[] points ) 
        {
            Points = points;
        }
    }
}
