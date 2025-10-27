using Evebury.Typography.OpenType.Binary;
using Evebury.Typography.OpenType.Tables.Cmap;
using System.Collections.Generic;
using System.Linq;

namespace Evebury.Typography.OpenType.Tables
{
    //https://learn.microsoft.com/en-us/typography/opentype/spec/cmap

    /// <summary>
    /// cmap — Character to Glyph Index Mapping Table
    /// </summary>
    /// <param name="table"></param>
    public sealed class CmapTable(Table table) : FontTable(table)
    {
        /// <summary>
        /// Table version number (0).
        /// </summary>
        public ushort Version { get; private set; }

        /// <summary>
        /// Number of encoding tables that follow.
        /// </summary>
        public ushort NumTables { get; private set; }

        /// <summary>
        /// Encoding records
        /// </summary>
        public List<EncodingRecord> EncodingRecords { get; private set; }


        /// <inheritdoc/>
        protected override void ReadData(BigEndianByteReader reader)
        {
            Version = reader.ReadUInt16();
            NumTables = reader.ReadUInt16();
            EncodingRecords = new List<EncodingRecord>(NumTables);
            for (int i = 0; i < NumTables; i++)
            {
                EncodingRecord record = EncodingRecord.Initialize(reader);
                EncodingRecords.Add(record);
            }

            EncodingRecords = [.. EncodingRecords.OrderBy(e => e.Offset)];

            for (int i = 0; i < NumTables; i++)
            {
                EncodingRecord record = EncodingRecords[i];
                reader.Position = record.Offset;
                record.SubTable =  SubTable.Initialize(reader);
            }

        }

        /// <summary>
        /// Gets the actual cmap. Char to Glyph index
        /// </summary>
        /// <returns></returns>
        public Dictionary<int, int> GetCmap() 
        {
            EncodingRecord record = EncodingRecords.Find(e => e.SubTable.FormatID == FormatID.Format4);
            if (record != null) return record.SubTable.Format.GetCmap();
            record = EncodingRecords.Find(e => e.SubTable.FormatID == FormatID.Format0);
            return record.SubTable.Format.GetCmap();
        }

    }
}
