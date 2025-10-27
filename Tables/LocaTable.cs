using Evebury.Typography.OpenType.Binary;
using Evebury.Typography.OpenType.Tables.Head;
using System.IO;

namespace Evebury.Typography.OpenType.Tables
{
    //https://learn.microsoft.com/en-us/typography/opentype/spec/loca

    /// <summary>
    /// loca — Index to Location
    /// </summary>
    /// <param name="head"></param>
    /// <param name="table"></param>
    public sealed class LocaTable(HeadTable head, Table table) : FontTable(table)
    {
        private readonly IndexToLocFormat _format = head.IndexToLocFormat;

        /// <summary>
        /// Glyph offsets
        /// </summary>
        public int[] Offsets { get; set; }

        /// <inheritdoc/>
        protected override void ReadData(BigEndianByteReader reader)
        {
            switch (_format) 
            {
                case IndexToLocFormat.Offset16: 
                    {
                        int length = reader.Length / 2;
                        Offsets = new int[length];
                        for (int i = 0; i < length; i++) 
                        {
                            Offsets[i] = reader.ReadUInt16() * 2;
                        }
                        break;
                    }
                    case IndexToLocFormat.Offset32: 
                    {
                        int length = reader.Length / 4;
                        Offsets = new int[length];
                        for (int i = 0; i < length; i++)
                        {
                            Offsets[i] = (int) reader.ReadUInt32();
                        }
                        break;
                    }
            }
        }


        /// <inheritdoc/>
        public override Table GetTable()
        {
            using (MemoryStream stream = new()) 
            {
                BigEndianStreamWriter writer = new(stream);
                switch (_format) 
                {
                    case IndexToLocFormat.Offset16: 
                        {
                            for (int i = 0; i < Offsets.Length; i++) 
                            { 
                                writer.WriteInt16(Offsets[i] >> 1);
                            }
                            break;
                        }
                        case IndexToLocFormat.Offset32: 
                        {
                            for (int i = 0; i < Offsets.Length; i++)
                            {
                                writer.WriteUInt32((uint)Offsets[i]);
                            }
                            break;
                        }
                }
                SetData(stream.ToArray());

            }
            return base.GetTable();
        }
    }
}
