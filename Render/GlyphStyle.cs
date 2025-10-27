using Evebury.Typography.OpenType.Graphics;
using Evebury.Typography.OpenType.Text;
using System;

namespace Evebury.Typography.OpenType.Render
{
    /// <summary>
    /// GlyphStyle
    /// </summary>
    public class GlyphStyle : IEquatable<GlyphStyle>
    {
        /// <summary>
        /// PointSize in points
        /// </summary>
        public float PointSize { get; private set; }

        /// <summary>
        /// Optional script type
        /// </summary>
        public ScriptType? ScriptType { get; set; }

        /// <summary>
        /// Fill color
        /// </summary>
        public Fill Fill { get; private set; }


        /// <summary>
        /// GlyphStyle
        /// </summary>
        /// <param name="pointSize">pointsize in points</param>
        /// <param name="fill">fill color</param>
        /// <param name="scriptType">optional script type</param>
        /// <exception cref="ArgumentOutOfRangeException">if pointsize smaller or equal 0 or larger than 100</exception>
        public GlyphStyle(float pointSize, Fill fill, ScriptType? scriptType = null)
        {
            if (pointSize <= 0 || pointSize > 100) throw new ArgumentOutOfRangeException(nameof(pointSize));
            PointSize = pointSize;
            ScriptType = scriptType;
            Fill = fill;
        }

        #region operators
        /// <inheritdoc/>
        public bool Equals(GlyphStyle other)
        {
            if (other is null) return false;
            return PointSize == other.PointSize && ScriptType == other.ScriptType && Fill == other.Fill;
        }

        /// <inheritdoc/>
        public override int GetHashCode()
        {
            return HashCode.Combine(PointSize, Fill, ScriptType);
        }

        /// <inheritdoc/>
        public override bool Equals(object obj)
        {
            return obj is GlyphStyle style && Equals(style);
        }

        /// <inheritdoc/>
        public static bool operator ==(GlyphStyle left, GlyphStyle right)
        {
            if (left is null && right is null) return true;
            if (left is null || right is null) return false;
            return left.Equals(right);
        }

        /// <inheritdoc/>
        public static bool operator !=(GlyphStyle left, GlyphStyle right)
        {
            return !(left == right);
        }
        #endregion
    }
}
