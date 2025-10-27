using System;

//https://github.com/dotnet/maintenance-packages/blob/main/src/System.Numerics.Vectors/src/System/Numerics/Matrix3x2.cs
//imported and only added methods needed for platform independency
namespace Evebury.Typography.OpenType.Numerics
{
    /// <summary>
    /// A structure encapsulating a 3x2 matrix.
    /// </summary>
    public struct Matrix(float m11, float m12,
                     float m21, float m22,
                     float m31, float m32) : IEquatable<Matrix>
    {
        /// <summary>
        /// Returns the multiplicative identity matrix.
        /// </summary>
        public static Matrix Identity => new(1f, 0f, 0f, 1f, 0f, 0f);

        /// <summary>
        /// The first element of the first row
        /// </summary>
        public float M11 { get; set; } = m11;
        /// <summary>
        /// The second element of the first row
        /// </summary>
        public float M12 { get; set; } = m12;
        /// <summary>
        /// The first element of the second row
        /// </summary>
        public float M21 { get; set; } = m21;
        /// <summary>
        /// The second element of the second row
        /// </summary>
        public float M22 { get; set; } = m22;
        /// <summary>
        /// The first element of the third row
        /// </summary>
        public float M31 { get; set; } = m31;
        /// <summary>
        /// The second element of the third row
        /// </summary>
        public float M32 { get; set; } = m32;

        /// <summary>
        /// Gets or sets the translation component of this matrix.
        /// </summary>
        public Vector Translation
        {
            get
            {
                return new Vector(M31, M32);
            }

            set
            {
                M31 = value.X;
                M32 = value.Y;
            }
        }


        /// <summary>
        /// Creates a scale matrix from the given vector scale.
        /// </summary>
        /// <param name="scale">The scale to use.</param>
        /// <returns>A scaling matrix.</returns>
        public static Matrix CreateScale(float scale)
        {
            return new Matrix(scale, 0, 0, scale, 0, 0);
        }


        /// <summary>
        /// Returns a boolean indicating whether the given matrices are equal.
        /// </summary>
        /// <param name="value1">The first source matrix.</param>
        /// <param name="value2">The second source matrix.</param>
        /// <returns>True if the matrices are equal; False otherwise.</returns>
        public static bool operator ==(Matrix value1, Matrix value2)
        {
            return value1.Equals(value2);
        }

        /// <summary>
        /// Returns a boolean indicating whether the given matrices are not equal.
        /// </summary>
        /// <param name="value1">The first source matrix.</param>
        /// <param name="value2">The second source matrix.</param>
        /// <returns>True if the matrices are not equal; False if they are equal.</returns>
        public static bool operator !=(Matrix value1, Matrix value2)
        {
            return !value1.Equals(value2);
        }

        /// <summary>
        /// Returns a boolean indicating whether the matrix is equal to the other given matrix.
        /// </summary>
        /// <param name="matrix">The other matrix to test equality against.</param>
        /// <returns>True if this matrix is equal to other; False otherwise.</returns>
        public readonly bool Equals(Matrix matrix)
        {
            return (M11 == matrix.M11 && M22 == matrix.M22 && // Check diagonal element first for early out.
                                        M12 == matrix.M12 &&
                    M21 == matrix.M21 &&
                    M31 == matrix.M31 && M32 == matrix.M32);
        }

        /// <summary>
        /// Returns a boolean indicating whether the given Object is equal to this matrix instance.
        /// </summary>
        /// <param name="obj">The Object to compare against.</param>
        /// <returns>True if the Object is equal to this matrix; False otherwise.</returns>
        public override readonly bool Equals(object obj)
        {
            return obj is Matrix matrix && Equals(matrix);
        }

        /// <summary>
        /// Returns the hash code for this instance.
        /// </summary>
        /// <returns>The hash code.</returns>
        public override readonly int GetHashCode()
        {
            return HashCode.Combine(M11, M12, M21, M22, M31, M32);
        }
    }
}
