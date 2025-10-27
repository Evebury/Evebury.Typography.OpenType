using System;

namespace Evebury.Typography.OpenType.Graphics
{
    /// <summary>
    /// Fill (Currently only solid fill color is supported)
    /// </summary>
    public struct Fill(Color color) : IEquatable<Fill>
    {
        /// <summary>
        /// Solid Fill Color
        /// </summary>
        public Color Color { get; private set; } = color;

        /// <summary>
        /// Optional x-reference
        /// </summary>
        public string XRef { get; private set; }

        /// <summary>
        /// Creates a xref fill method can be used for render in other application
        /// </summary>
        /// <param name="xref"></param>
        /// <returns></returns>
        public static Fill CreateXRef(string xref)
        {
            return new Fill()
            {
                Color = Color.Transparent,
                XRef = xref,
            };
        }


        #region operators
        /// <summary>
        /// Implicit Color to Fill operator
        /// </summary>
        /// <param name="color"></param>
        public static implicit operator Fill(Color color) => new(color);


        /// <inheritdoc/>
        public readonly bool Equals(Fill other)
        {
            return Color.Equals(other.Color);
        }

        /// <inheritdoc/>
        public override readonly bool Equals(object obj)
        {
            return obj is Fill fill && Equals(fill);
        }

        /// <inheritdoc/>
        public static bool operator ==(Fill left, Fill right)
        {
            return left.Equals(right);
        }

        /// <inheritdoc/>
        public static bool operator !=(Fill left, Fill right)
        {
            return !(left == right);
        }

        /// <inheritdoc/>
        public override readonly int GetHashCode()
        {
            return Color.GetHashCode();
        }
        #endregion
    }
}
