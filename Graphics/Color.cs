using System;

namespace Evebury.Typography.OpenType.Graphics
{
    /// <summary>
    /// Rgba Color
    /// </summary>
    public struct Color(byte r, byte g, byte b, byte a = 255) : IEquatable<Color>
    {
        /// <summary>
        /// Transparent
        /// </summary>
        public static Color Transparent => new(0, 0, 0, 0);

        /// <summary>
        /// Red (0-255)
        /// </summary>
        public byte R { get; set; } = r;

        /// <summary>
        /// Green (0-255)
        /// </summary>
        public byte G { get; set; } = g;

        /// <summary>
        /// Blue (0-255)
        /// </summary>
        public byte B { get; set; } = b;

        /// <summary>
        /// Alpha (0-255)  default 255 for no alpha
        /// </summary>
        public byte A { get; set; } = a;


        #region operators
        /// <inheritdoc/>
        public readonly bool Equals(Color other)
        {
            return R == other.R && G == other.G && B == other.B && A == other.A;
        }

        /// <inheritdoc/>
        public override readonly bool Equals(object obj)
        {
            return obj is Color color && Equals(color);
        }

        /// <inheritdoc/>
        public static bool operator ==(Color left, Color right)
        {
            return left.Equals(right);
        }

        /// <inheritdoc/>
        public static bool operator !=(Color left, Color right)
        {
            return !left.Equals(right);
        }

        /// <inheritdoc/>
        public override readonly int GetHashCode()
        {
            return HashCode.Combine(R, G, B, A);
        }
        #endregion
    }
}
