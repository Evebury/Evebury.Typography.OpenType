using Evebury.Typography.OpenType.Binary;
using System.Collections.Generic;
using System.IO;

namespace Evebury.Typography.OpenType.Tables.Glyf
{
    /// <summary>
    /// Glyph
    /// </summary>
    public class Glyph
    {
        /// <summary>
        /// Index or Id
        /// </summary>
        public int Index { get; private set; }


        /// <summary>
        /// Type DEFAULT or COMPOSITE
        /// </summary>
        public GlyphType Type { get; private set; } = GlyphType.DEFAULT;


        /// <summary>
        /// Optional contours set if DEFAULT
        /// </summary>
        public Contour[] Contours { get; private set; }


        /// <summary>
        /// Advance width
        /// </summary>
        public short AdvanceWidth { get; private set; }

        /// <summary>
        /// Left side bearing
        /// </summary>
        public short LeftSideBearing { get; private set; }


        /// <summary>
        /// Right side bearing
        /// </summary>
        public short RightSideBearing => (short)(AdvanceWidth - (LeftSideBearing + BoundingBox.Xmax - BoundingBox.Xmin));

        /// <summary>
        /// Bounding box
        /// </summary>
        public GlyphBox BoundingBox { get; private set; }

        /// <summary>
        /// Optional composites set if COMPOSITE
        /// </summary>
        public CompositeGlyph[] Composites { get; private set; }

        /// <summary>
        /// Instructions can be null
        /// </summary>
        public byte[] Instructions { get; private set; }

        /// <summary>
        /// Glyph contains no data e.g. space. Only AdvanceWidth and LeftSideBearing are set
        /// </summary>
        public bool IsEmpty => _byteLength == 0;

        private short _byteLength;

        internal Glyph(int index, short advanceWidth, short leftSideBearing)
        {
            Index = index;
            AdvanceWidth = advanceWidth;
            LeftSideBearing = leftSideBearing;
            BoundingBox = new GlyphBox(0, 0, advanceWidth, 0);
        }


        internal void Read(byte[] data, int length)
        {
            _byteLength = (short)length;

            BigEndianByteReader reader = new(data);

            short contourLength = reader.ReadInt16();
            if (contourLength < 0) Type = GlyphType.COMPOSITE;

            short xMin = reader.ReadInt16();
            short yMin = reader.ReadInt16();
            short xMax = reader.ReadInt16();
            short yMax = reader.ReadInt16();
            BoundingBox = new GlyphBox(xMin, yMin, xMax, yMax);


            if (Type == GlyphType.COMPOSITE)
            {
                List<CompositeGlyph> glyphs = [];
                CompositeGlyphFlags flags;
                do
                {
                    flags = (CompositeGlyphFlags)reader.ReadUInt16();
                    int index = reader.ReadUInt16();
                    CompositeGlyph glyph = new(index, flags);
                    glyph.Read(reader);
                    glyphs.Add(glyph);
                }
                while (flags.HasFlag(CompositeGlyphFlags.MORE_COMPONENTS));

                if (flags.HasFlag(CompositeGlyphFlags.INSTRUCTIONS))
                {
                    ushort instructionLength = reader.ReadUInt16();
                    Instructions = reader.ReadBytes(instructionLength);
                }

                Composites = [.. glyphs];
            }
            else
            {
                Read(reader, contourLength);

            }
        }

        private void Read(BigEndianByteReader reader, int contourLength)
        {

            ushort[] endPtsOfContours = new ushort[contourLength];
            for (int i = 0; i < contourLength; i++)
            {
                endPtsOfContours[i] = reader.ReadUInt16();
            }

            ushort instructionLength = reader.ReadUInt16();
            Instructions = reader.ReadBytes(instructionLength);

            int length = endPtsOfContours[contourLength - 1] + 1; // add 1 for < length


            ContourPointFlags[] flags = new ContourPointFlags[length];
            for (int i = 0; i < length; i++)
            {
                ContourPointFlags flag = (ContourPointFlags)reader.ReadByte();
                flags[i] = flag;

                if (flag.HasFlag(ContourPointFlags.REPEAT_FLAG))
                {
                    int flagLength = reader.ReadByte();
                    for (int f = 0; f < flagLength; f++)
                    {
                        i++;
                        flags[i] = flag;
                    }
                }
            }

            short[] x = GetCoordinates(reader, length, flags, ContourPointFlags.X_SHORT_VECTOR, ContourPointFlags.X_IS_SAME_OR_POSITIVE_X_SHORT_VECTOR);
            short[] y = GetCoordinates(reader, length, flags, ContourPointFlags.Y_SHORT_VECTOR, ContourPointFlags.Y_IS_SAME_OR_POSITIVE_Y_SHORT_VECTOR);

            Contours = new Contour[contourLength];

            int startPoint = 0;
            for (int c = 0; c < contourLength; c++)
            {
                int endPoint = endPtsOfContours[c] + 1;
                ContourPoint[] points = new ContourPoint[endPoint - startPoint];
                int index = 0;
                for (int i = startPoint; i < endPoint; i++)
                {
                    ContourPoint point = new(x[i], y[i], flags[i]);
                    points[index++] = point;
                }
                Contours[c] = new Contour(points);
                startPoint = endPoint;
            }
        }

        /// <summary>
        /// Coordinates are stored as a relative offset to the 0 origin rectify them in this method
        /// </summary>
        private static short[] GetCoordinates(BigEndianByteReader reader, int length, ContourPointFlags[] flags, ContourPointFlags shortVector, ContourPointFlags sameOrPositiveShortVector)
        {
            short[] coordinates = new short[length];
            short coordinate = 0;
            for (int i = 0; i < length; i++)
            {
                short delta = 0;
                ContourPointFlags flag = flags[i];
                if (flag.HasFlag(shortVector))
                {
                    delta = reader.ReadByte();
                    if (!flag.HasFlag(sameOrPositiveShortVector))
                    {
                        delta *= -1;
                    }
                }
                else if (!flag.HasFlag(sameOrPositiveShortVector))
                {
                    delta = reader.ReadInt16();
                }
                coordinate += delta;
                coordinates[i] = coordinate;
            }

            return coordinates;
        }


        /// <summary>
        /// Gets the glyph byte data.
        /// </summary>
        /// <returns></returns>
        public byte[] GetData()
        {
            if (IsEmpty) return [];

            byte[] data;
            using (MemoryStream stream = new())
            {
                BigEndianStreamWriter writer = new(stream);

                int contourLength;
                if (Type == GlyphType.COMPOSITE) contourLength = -1;
                else contourLength = Contours.Length;

                writer.WriteInt16(contourLength);
                writer.WriteInt16(BoundingBox.Xmin);
                writer.WriteInt16(BoundingBox.Ymin);
                writer.WriteInt16(BoundingBox.Xmax);
                writer.WriteInt16(BoundingBox.Ymax);

                if (Type == GlyphType.COMPOSITE)
                {
                    CompositeGlyphFlags flags = 0;
                    foreach (CompositeGlyph glyph in Composites)
                    {
                        flags = glyph.Flags;
                        glyph.Write(writer);
                    }

                    if (flags.HasFlag(CompositeGlyphFlags.INSTRUCTIONS))
                    {
                        writer.WriteUInt16((ushort)Instructions.Length);
                        writer.WriteBytes(Instructions);
                    }
                }
                else
                {
                    Write(writer, contourLength);
                }

                //finally optional pad the glyf data to the length to align with offset in the loca table
                short position = (short)writer.Position;
                while (position < _byteLength)
                {
                    writer.WriteByte(0);
                    position++;
                }

                data = stream.ToArray();
            }
            return data;
        }

        private void Write(BigEndianStreamWriter writer, int contourLength)
        {
            List<ContourPoint> points = [];
            int length = 0;
            for (int i = 0; i < contourLength; i++)
            {
                Contour contour = Contours[i];
                int endPoint = length + contour.Points.Length - 1;
                writer.WriteUInt16((uint)endPoint);
                points.AddRange(contour.Points);
                length = points.Count;
            }

            writer.WriteUInt16((uint)Instructions.Length);
            writer.WriteBytes(Instructions);

            for (int i = 0; i < length; i++)
            {
                ContourPointFlags flag = points[i].Flags;
                writer.WriteByte((byte)flag);

                if (flag.HasFlag(ContourPointFlags.REPEAT_FLAG))
                {
                    int flagLength = GetRepeatFlagLength(points, flag, i + 1, length);
                    writer.WriteByte((byte)flagLength);
                    i += flagLength;
                }
            }

            WriteCoordinates(writer, points, length, true);
            WriteCoordinates(writer, points, length, false);
        }

        private static void WriteCoordinates(BigEndianStreamWriter writer, List<ContourPoint> points, int length, bool x)
        {
            int pp = 0;
            for (int i = 0; i < length; i++)
            {
                ContourPoint point = points[i];
                if (x)
                {
                    int delta = point.X - pp;
                    if (point.Flags.HasFlag(ContourPointFlags.X_SHORT_VECTOR))
                    {
                        if (delta < 0) delta = -delta;
                        writer.WriteByte((byte)delta);
                    }
                    else if (!point.Flags.HasFlag(ContourPointFlags.X_IS_SAME_OR_POSITIVE_X_SHORT_VECTOR))
                    {
                        writer.WriteInt16(delta);
                    }
                    pp = point.X;
                }
                else
                {
                    int delta = point.Y - pp;
                    if (point.Flags.HasFlag(ContourPointFlags.Y_SHORT_VECTOR))
                    {
                        if (delta < 0) delta = -delta;
                        writer.WriteByte((byte)delta);
                    }
                    else if (!point.Flags.HasFlag(ContourPointFlags.Y_IS_SAME_OR_POSITIVE_Y_SHORT_VECTOR))
                    {
                        writer.WriteInt16(delta);
                    }
                    pp = point.Y;
                }
            }
        }

        private static int GetRepeatFlagLength(List<ContourPoint> points, ContourPointFlags flag, int index, int length)
        {
            int flagLength = 0;
            for (int i = index; i < length; i++)
            {
                ContourPointFlags flags = points[i].Flags;
                if (flags != flag) return flagLength;
                flagLength++;
            }
            return flagLength;
        }
    }
}
