using Evebury.Typography.OpenType.Binary;
using Evebury.Typography.OpenType.Numerics;

namespace Evebury.Typography.OpenType.Tables.Glyf
{
    /// <summary>
    /// Composite Glyph
    /// </summary>
    public class CompositeGlyph
    {
        /// <summary>
        /// Index or Id
        /// </summary>
        public int Index { get; private set; }

        /// <summary>
        /// Flags
        /// </summary>
        public CompositeGlyphFlags Flags { get; private set; }

        /// <summary>
        /// Transformation matrix
        /// </summary>
        public Matrix Matrix { get; private set; }

        internal CompositeGlyph(int index, CompositeGlyphFlags flags) 
        {
            Index = index;
            Flags = flags;
        }

        internal void Read(BigEndianByteReader reader) 
        {
            int dx;
            int dy;
            if (Flags.HasFlag(CompositeGlyphFlags.ARG_1_AND_2_ARE_WORDS)) 
            {
                //16 bit value
                if (Flags.HasFlag(CompositeGlyphFlags.ARGS_ARE_XY_VALUES))
                {
                    dx = reader.ReadInt16();
                    dy = reader.ReadInt16();
                }
                else 
                {
                    dx = reader.ReadUInt16();
                    dy = reader.ReadUInt16();
                }
            }
            else
            {
                //8 bit value
                dx = reader.ReadByte();
                dy = reader.ReadByte();
            }

            Matrix matrix = Matrix.Identity;
            matrix.Translation = new Vector(dx, dy);

            if (Flags.HasFlag(CompositeGlyphFlags.WE_HAVE_A_SCALE))
            {
                float scale = reader.ReadF2DOT14();
                matrix.M11 = scale;
                matrix.M22 = scale;
            }
            else if (Flags.HasFlag(CompositeGlyphFlags.WE_HAVE_AN_X_AND_Y_SCALE))
            {
                matrix.M11 = reader.ReadF2DOT14();
                matrix.M22 = reader.ReadF2DOT14();
            }
            else if (Flags.HasFlag(CompositeGlyphFlags.WE_HAVE_A_TWO_BY_TWO))
            {
                matrix.M11 = reader.ReadF2DOT14();
                matrix.M12 = reader.ReadF2DOT14();
                matrix.M21 = reader.ReadF2DOT14();
                matrix.M22 = reader.ReadF2DOT14();
            }
            Matrix = matrix;
        }

        internal void Write(BigEndianStreamWriter writer) 
        { 
            writer.WriteUInt16((ushort)Flags);
            writer.WriteUInt16((ushort)Index);
            if (Flags.HasFlag(CompositeGlyphFlags.ARG_1_AND_2_ARE_WORDS))
            {
                //16 bit value
                if (Flags.HasFlag(CompositeGlyphFlags.ARGS_ARE_XY_VALUES))
                {
                    writer.WriteInt16((short)Matrix.M31);
                    writer.WriteInt16((short)Matrix.M32);
                }
                else
                {
                    writer.WriteUInt16((ushort)Matrix.M31);
                    writer.WriteUInt16((ushort)Matrix.M32);
                }
            }
            else
            {
                //8 bit value
                writer.WriteByte((byte)Matrix.M31);
                writer.WriteByte((byte)Matrix.M32);
            }

            if (Flags.HasFlag(CompositeGlyphFlags.WE_HAVE_A_SCALE))
            {
                writer.WriteF2DOT14(Matrix.M11);
            }
            else if (Flags.HasFlag(CompositeGlyphFlags.WE_HAVE_AN_X_AND_Y_SCALE))
            {
                writer.WriteF2DOT14(Matrix.M11);
                writer.WriteF2DOT14(Matrix.M22);
            }
            else if (Flags.HasFlag(CompositeGlyphFlags.WE_HAVE_A_TWO_BY_TWO))
            {
                writer.WriteF2DOT14(Matrix.M11);
                writer.WriteF2DOT14(Matrix.M12);
                writer.WriteF2DOT14(Matrix.M21);
                writer.WriteF2DOT14(Matrix.M22);
            }
        }
    }
}
