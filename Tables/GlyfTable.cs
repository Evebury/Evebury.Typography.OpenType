using Evebury.Typography.OpenType.Binary;
using Evebury.Typography.OpenType.Tables.Glyf;
using Evebury.Typography.OpenType.Tables.Hmtx;
using System.Collections.Generic;

namespace Evebury.Typography.OpenType.Tables
{
    //https://learn.microsoft.com/en-us/typography/opentype/spec/glyf

    /// <summary>
    /// glyf — Glyph Data
    /// </summary>
    /// <param name="loca"></param>
    /// <param name="hmtx"></param>
    /// <param name="table"></param>
    public sealed class GlyfTable(LocaTable loca, HmtxTable hmtx, Table table) : FontTable(table)
    {
        private int[] _glyphOffsets = loca.Offsets;
        private List<HMetric> _metrics = [.. hmtx.HMetrics];

        /// <summary>
        /// Glyphs ordered by index
        /// </summary>
        public Dictionary<int, Glyph> Glyphs { get; private set; }

        /// <inheritdoc/>
        protected override void ReadData(BigEndianByteReader reader)
        {
            int glyphCount = _glyphOffsets.Length;
            Glyphs = new Dictionary<int, Glyph>(glyphCount);
            glyphCount--;
            for (int index = 0; index < glyphCount; index++)
            {
                int offset = _glyphOffsets[index];

                reader.Position = offset;

                int length = _glyphOffsets[index + 1] - offset;

                HMetric metric = _metrics[index];

                Glyph glyph = new(index, (short)metric.AdvanceWidth, metric.LeftSideBearing);

                if (length == 0) //e.g. space glyphs
                {
                    Glyphs.Add(index, glyph);
                    continue;
                }

                byte[] bytes = reader.ReadBytes(length);
                glyph.Read(bytes, length);

                Glyphs.Add(index, glyph);
            }


            _glyphOffsets = null;
            _metrics = null;
        }


    }
}
