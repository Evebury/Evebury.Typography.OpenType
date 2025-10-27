using System;

namespace Evebury.Typography.OpenType.Graphics
{
    /// <summary>
    /// Stroke 
    /// </summary>
    public struct Stroke : IEquatable<Stroke>
    {
        /// <summary>
        /// Weight of the stroke in points
        /// </summary>
        public float Weight { get; private set; }

        /// <summary>
        /// Color of the stroke
        /// </summary>
        public Color Color { get; private set; }


        /// <param name="weight">weight in points</param>
        /// <param name="color">color</param>
        /// /// <exception cref="ArgumentOutOfRangeException">if weight smaller or equal 0 or color is transparent</exception>
        public Stroke(float weight, Color color)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(weight);
            ArgumentOutOfRangeException.ThrowIfEqual(color, Color.Transparent);
            Weight = weight;
            Color = color;
        }

        #region operators
        /// <inheritdoc/>
        public readonly bool Equals(Stroke other)
        {
            return Weight == other.Weight && Color == other.Color;
        }

        /// <inheritdoc/>
        public override readonly bool Equals(object obj)
        {
            return obj is Stroke stroke && Equals(stroke);
        }

        /// <inheritdoc/>
        public override readonly int GetHashCode()
        {
            return HashCode.Combine(Weight, Color);
        }

        /// <inheritdoc/>
        public static bool operator ==(Stroke left, Stroke right)
        {
            return left.Equals(right);
        }

        /// <inheritdoc/>
        public static bool operator !=(Stroke left, Stroke right)
        {
            return !(left == right);
        }
        #endregion
    }
}
