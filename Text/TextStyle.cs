using System;

namespace Evebury.Typography.OpenType.Text
{
    /// <summary>
    /// TextStyle
    /// </summary>
    public class TextStyle : IEquatable<TextStyle>
    {
        /// <summary>
        /// PointSize in points
        /// </summary>
        public float PointSize { get; internal set; }

        /// <summary>
        /// Optional script type
        /// </summary>
        public ScriptType? ScriptType { get; set; }

        /// <summary>
        /// Optional get underline metrics
        /// </summary>
        public bool UnderLine { get; set; }

        /// <summary>
        /// Optional get strikeout metrics
        /// </summary>
        public bool StrikeOut { get; set; }


        /// <summary>
        /// TextStyle
        /// </summary>
        /// <param name="pointSize">pointsize in points</param>
        /// <exception cref="ArgumentOutOfRangeException">if pointsize smaller or equal 0 or larger than 100</exception>
        public TextStyle(float pointSize)
        {
            if (pointSize <= 0 || pointSize > 100) throw new ArgumentOutOfRangeException(nameof(pointSize));
            PointSize = pointSize;
        }


        #region operators
        /// <inheritdoc/>
        public bool Equals(TextStyle other)
        {
            if(other is null) return false;
            return PointSize == other.PointSize  && ScriptType == other.ScriptType
                && UnderLine == other.UnderLine && StrikeOut == other.StrikeOut;
        }

        /// <inheritdoc/>
        public override int GetHashCode()
        {
            return HashCode.Combine(PointSize, UnderLine, StrikeOut, ScriptType);
        }

        /// <inheritdoc/>
        public override bool Equals(object obj)
        {
            return obj is TextStyle range && Equals(range);
        }

        /// <inheritdoc/>
        public static bool operator ==(TextStyle left, TextStyle right)
        {
            if(left is null && right is null) return true;
            if (left is null || right is null) return false;
            return left.Equals(right);
        }

        /// <inheritdoc/>
        public static bool operator !=(TextStyle left, TextStyle right)
        {
            return !(left == right);
        }
        #endregion
    }
}
