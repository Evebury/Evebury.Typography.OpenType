using Evebury.Typography.OpenType.Binary;
using Evebury.Typography.OpenType.Tables.Hmtx;
using System.Collections.Generic;
using System.IO;

namespace Evebury.Typography.OpenType.Tables
{
    //https://learn.microsoft.com/en-us/typography/opentype/spec/hmtx

    /// <summary>
    /// hmtx — Horizontal Metrics Table
    /// </summary>
    /// <param name="hhea"></param>
    /// <param name="maxp"></param>
    /// <param name="table"></param>
    public sealed class HmtxTable(HheaTable hhea, MaxpTable maxp, Table table) : FontTable(table)
    {
        private readonly short _numberOfHMetrics = hhea.NumberOfHMetrics;
        private readonly ushort _numberOfGlyphs = maxp.NumberOfGlyphs;

        /// <summary>
        /// Hmetrics organized by glyphID
        /// </summary>
        public List<HMetric> HMetrics { get; private set; } = [];

        /// <inheritdoc/>
        protected override void ReadData(BigEndianByteReader reader)
        {

            for (int i = 0; i < _numberOfHMetrics; i++)
            {
                ushort advanceWidth = reader.ReadUInt16();
                short leftSideBearing = reader.ReadInt16();
                HMetrics.Add(new HMetric(i, advanceWidth, leftSideBearing));
            }

            for (int i = _numberOfHMetrics; i < _numberOfGlyphs; i++)
            {
                short leftSideBearing = reader.ReadInt16();
                HMetrics.Add(new HMetric(i, leftSideBearing));
            }
        }

        /// <inheritdoc/>
        public override Table GetTable()
        {
            using (MemoryStream stream = new())
            {
                BigEndianStreamWriter writer = new(stream);
                foreach (HMetric metric in HMetrics) 
                {
                    if (metric.IsPaired)
                    {
                        writer.WriteUInt16(metric.AdvanceWidth);
                        writer.WriteInt16(metric.LeftSideBearing);
                    }
                    else writer.WriteInt16(metric.LeftSideBearing);
                }
                SetData(stream.ToArray());
            }
            return base.GetTable();
        }
    }
}
