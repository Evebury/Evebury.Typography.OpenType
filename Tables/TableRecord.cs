using Evebury.Typography.OpenType.Binary;

namespace Evebury.Typography.OpenType.Tables
{

    /// <summary>
    /// Table record
    /// </summary>
    internal sealed class TableRecord
    {
        /// <summary>
        /// Table identifier.
        /// </summary>
        public uint TableTag { get; set; }

        /// <summary>
        /// Checksum for this table.
        /// </summary>
        public uint Checksum { get; set; }

        /// <summary>
        /// Offset from beginning of font file.
        /// </summary>
        public int Offset { get; set; }

        /// <summary>
        /// Length of this table.
        /// </summary>
        public int Length { get; set; }


        /// <summary>
        /// Table only set upon write
        /// </summary>
        public Table Table { get; set; }



        public static TableRecord Write(BigEndianStreamWriter writer, Table table, int offset) 
        {
            TableRecord record = new()
            {
                TableTag = (uint) table.Tag,
                Checksum = CalculateChecksum(table.Bytes),
                Offset = offset,
                Length = table.Bytes.Length,
                Table = table,
            };

            writer.WriteUInt32(record.TableTag);
            writer.WriteUInt32(record.Checksum);
            writer.WriteUInt32((uint)record.Offset);
            writer.WriteUInt32((uint)record.Length);
            return record;

        }




        public static uint CalculateChecksum(byte[] bytes)
        {
            uint checksum = 0;
            int length = bytes.Length;
            for (int index = 0; index < length; index++)
            {
                checksum += (uint)bytes[index] << 24 - 8 * (index & 3);
            }
            return checksum;
        }
    }
}
