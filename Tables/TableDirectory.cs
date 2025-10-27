using Evebury.Typography.OpenType.Binary;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Evebury.Typography.OpenType.Tables
{
    internal sealed class TableDirectory
    {
        /// <summary>
        /// SfntVersion: 0x00010000 (TrueType) or 0x4F54544F ('OTTO')
        /// </summary>
        public FontFormat SfntVersion { get; private set; }

        /// <summary>
        /// Number of tables.
        /// </summary>
        public ushort NumTables { get; private set; }

        /// <summary>
        /// Maximum power of 2 less than or equal to numTables, times 16 ((2**floor(log2(numTables))) * 16, where “**” is an exponentiation operator).
        /// </summary>
        public ushort SearchRange
        {
            get
            {
                int index;
                for (index = 1; index <= NumTables; index <<= 1);
                return (ushort)(index << 3);
            }
        }

        /// <summary>
        /// Log2 of the maximum power of 2 less than or equal to numTables (log2(searchRange/16), which is equal to floor(log2(numTables))).
        /// </summary>
        public ushort EntrySelector
        {
            get
            {
                int index;
                for (index = 1; 1 << index <= NumTables; index++);
                return (ushort)(index - 1);
            }
        }

        /// <summary>
        /// numTables times 16, minus searchRange ((numTables * 16) - searchRange).
        /// </summary>
        public ushort RangeShift
        {
            get
            {
                return (ushort)(NumTables * 16 - SearchRange);
            }
        }

        public List<Table> Tables { get; private set; }


        public static TableDirectory Read(Stream stream)
        {
            BigEndianStreamReader reader = new(stream);

            TableDirectory directory = new()
            {
                SfntVersion = (FontFormat) reader.ReadUInt32(),
                NumTables = reader.ReadUInt16()
            };
            directory.Tables = new List<Table>(directory.NumTables);
            
            //set to a 4 byte offset boundary for start table records
            reader.Position = 12;

            List<TableRecord> records = new(directory.NumTables);
            for (int i = 0; i < directory.NumTables; i++)
            {
                TableRecord record = new()
                {
                    TableTag = reader.ReadUInt32(),
                    Checksum = reader.ReadUInt32(),
                    Offset = (int)reader.ReadUInt32(),
                    Length = (int)reader.ReadUInt32(),
                };
                records.Add(record);
            }

            //sort by offset to improve stream reading speed
            records = [.. records.OrderBy(e => e.Offset)];

            for (int i = 0; i < directory.NumTables; i++)
            {
                TableRecord record = records[i];

                if (Enum.IsDefined(typeof(Tag), record.TableTag))
                {
                    reader.Position = record.Offset;

                    Tag tag = (Tag)record.TableTag;
                    byte[] bytes = reader.ReadBytes(record.Length);

                    Table table = new(tag, bytes);
                    directory.Tables.Add(table);
                }
                
            }
            return directory;
        }

        public static void Write(BigEndianStreamWriter writer, FontFormat sfntVersion, List<Table> tables)
        {
            int numTables = tables.Count;
            TableDirectory directory = new()
            {
                SfntVersion = sfntVersion,
                NumTables = (ushort)numTables,
            };

            writer.WriteUInt32((uint)directory.SfntVersion);
            writer.WriteUInt16(directory.NumTables);
            writer.WriteUInt16(directory.SearchRange);
            writer.WriteUInt16(directory.EntrySelector);
            writer.WriteUInt16(directory.RangeShift);

            // table start offset
            int offset = 12 + 16 * numTables;
            // header checksum
            uint checksum = 0;

            List<TableRecord> records = new(numTables);
            for (int i = 0; i < numTables; i++)
            {
                TableRecord record = TableRecord.Write(writer, tables[i], offset);
                records.Add(record);

                // make sure offset is on 4 bytes boundary
                offset += record.Length + 3 & ~3;
                checksum += record.Checksum;
            }

            byte[] fontHeader = writer.GetBytes();
            // calculate checksum of the directory plus table records
            checksum = 0xb1b0afba - (checksum + TableRecord.CalculateChecksum(fontHeader));
            //set offset to start actual tables
            offset = fontHeader.Length;

            for (int i = 0; i < numTables; i++)
            {
                TableRecord record = records[i];

                if (record.Table.Tag == Tag.Head) 
                {
                    //insert the calculated total font checksum in the header
                    record.Table.Bytes[8] = (byte)(checksum >> 24);
                    record.Table.Bytes[9] = (byte)(checksum >> 16);
                    record.Table.Bytes[10] = (byte)(checksum >> 8);
                    record.Table.Bytes[11] = (byte)checksum;
                }

                writer.WriteBytes(record.Table.Bytes);
                offset += record.Length;

                //pad to 4 byte boundary
                while ((offset & 3) != 0)
                {
                    writer.WriteByte(0);
                    offset++;
                }

            }
        }

    }
}
