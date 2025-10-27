using System;

//imported and only added methods needed for platform independency
namespace Evebury.Typography.OpenType.Numerics
{
    /// <summary>
    /// A structure encapsulating two single precision floating point values
    /// </summary>
    public struct Vector(float x, float y) : IEquatable<Vector>
    {
        /// <summary>
        /// Returns the vector (0,0).
        /// </summary>
        public static Vector Zero => new(0f, 0f);

        /// <summary>
        /// The X component of the vector.
        /// </summary>
        public float X { get; set; } = x;

        /// <summary>
        /// The Y component of the vector.
        /// </summary>
        public float Y { get; set; } = y;

        /// <summary>
        /// Transforms a vector by the given matrix.
        /// </summary>
        /// <param name="position">The source vector.</param>
        /// <param name="matrix">The transformation matrix.</param>
        /// <returns>The transformed vector.</returns>
        public static Vector Transform(Vector position, Matrix matrix)
        {
            return new Vector(
                position.X * matrix.M11 + position.Y * matrix.M21 + matrix.M31,
                position.X * matrix.M12 + position.Y * matrix.M22 + matrix.M32);
        }


        #region operators

        /// <summary>
        /// Returns a boolean indicating whether the given Object is equal to this Vector2 instance.
        /// </summary>
        /// <param name="obj">The Object to compare against.</param>
        /// <returns>True if the Object is equal to this Vector2; False otherwise.</returns>
        public override bool Equals(object obj)
        {
            return obj is Vector vector && Equals(vector);
        }

        /// <summary>
        /// Returns the hash code for this instance.
        /// </summary>
        /// <returns>The hash code.</returns>
        public override readonly int GetHashCode()
        {
            return HashCode.Combine(X, Y);
        }

        /// <summary>
        /// Returns a boolean indicating whether the given Vector2 is equal to this Vector2 instance.
        /// </summary>
        /// <param name="vector">The Vector2 to compare against.</param>
        /// <returns>True if the Vector2 is equal to this Vector2; False otherwise.</returns>
        public readonly bool Equals(Vector vector)
        {
            return X == vector.X &&
                   Y == vector.Y;
        }

        /// <summary>
        /// Returns a boolean indicating whether the two given vectors are equal.
        /// </summary>
        /// <param name="left">The first vector to compare.</param>
        /// <param name="right">The second vector to compare.</param>
        /// <returns>True if the vectors are equal; False otherwise.</returns>
        public static bool operator ==(Vector left, Vector right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Returns a boolean indicating whether the two given vectors are not equal.
        /// </summary>
        /// <param name="left">The first vector to compare.</param>
        /// <param name="right">The second vector to compare.</param>
        /// <returns>True if the vectors are not equal; False if they are equal.</returns>
        public static bool operator !=(Vector left, Vector right)
        {
            return !(left == right);
        }

        #endregion
    }
}
