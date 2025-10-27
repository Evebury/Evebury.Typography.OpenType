using Evebury.Typography.OpenType.Text;

namespace Evebury.Typography.OpenType.Numerics
{
    /// <summary>
    /// Rectangle
    /// </summary>
    /// <param name="x"></param>
    /// <param name="y"></param>
    /// <param name="width"></param>
    /// <param name="height"></param>
    public struct Rectangle(float x, float y, float width, float height)
    {
        /// <summary>
        /// X
        /// </summary>
        public float X { get; set; } = x;

        /// <summary>
        /// Y
        /// </summary>
        public float Y { get; set; } = y;

        /// <summary>
        /// Width
        /// </summary>
        public float Width { get; set; } = width;

        /// <summary>
        /// Height
        /// </summary>
        public float Height { get; set; } = height;


        /// <summary>
        /// Transforms a rectangle by the given matrix.
        /// </summary>
        /// <param name="rectangle">The source rectangle.</param>
        /// <param name="matrix">The transformation matrix.</param>
        /// <returns>The transformed rectangle.</returns>
        public static Rectangle Transform(Rectangle rectangle, Matrix matrix) 
        {
            return new Rectangle(
              rectangle.X * matrix.M11 + rectangle.Y * matrix.M21 + matrix.M31,
              rectangle.X * matrix.M12 + rectangle.Y * matrix.M22 + matrix.M32,
              rectangle.Width * matrix.M11 + rectangle.Height * matrix.M21,
              rectangle.Width * matrix.M12 + rectangle.Height * matrix.M22
              );
        }

        /// <summary>
        /// Get offsets
        /// </summary>
        /// <param name="align"></param>
        /// <param name="width"></param>
        /// <param name="height"></param>
        /// <returns></returns>
        public readonly Vector GetOffsets(Align align, float width, float height)
        {
            float offsetY = 0;
            float offsetX = 0;

            switch (align)
            {
                case Align.Left: break;
                case Align.Center:
                    {
                        offsetX = (Width - width) / 2f;
                        break;
                    }
                case Align.Right:
                    {
                        offsetX = Width - width;
                        break;
                    }
                case Align.MidLeft:
                    {
                        offsetY = (Height - height) / 2f;
                        break;
                    }
                case Align.MidCenter:
                    {
                        offsetX = (Width - width) / 2f;
                        offsetY = (Height - height) / 2f;
                        break;
                    }
                case Align.MidRight:
                    {
                        offsetX = Width - width;
                        offsetY = (Height - height) / 2f;
                        break;
                    }
                case Align.BottomLeft:
                    {
                        offsetY = Height - height;
                        break;
                    }
                case Align.BottomCenter:
                    {
                        offsetX = (Width - width) / 2f;
                        offsetY = Height - height;
                        break;
                    }
                case Align.BottomRight:
                    {
                        offsetX = Width - width;
                        offsetY = Height - height;
                        break;
                    }
            }

            return new Vector(offsetX, offsetY);
        }

    }
}
