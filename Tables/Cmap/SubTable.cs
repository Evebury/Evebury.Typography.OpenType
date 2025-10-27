using Evebury.Typography.OpenType.Binary;

namespace Evebury.Typography.OpenType.Tables.Cmap
{
    /// <summary>
    /// Sub table
    /// </summary>
    public sealed class SubTable
    {
        /// <summary>
        /// Format identifier
        /// </summary>
        public FormatID FormatID { get; private set; }

        /// <summary>
        /// Base class holding the actual format
        /// </summary>
        public Format Format { get; private set; }

        private SubTable() { }

        internal static SubTable Initialize(BigEndianByteReader reader)
        {
            SubTable table = new()
            {
                FormatID = (FormatID)reader.ReadUInt16(),
            };

            switch (table.FormatID) 
            {
                case FormatID.Format0: 
                    {
                        table.Format = new Format0();
                        table.Format.Read(reader);
                        break;
                    }
                case FormatID.Format4: 
                    {
                        table.Format = new Format4();
                        table.Format.Read(reader);
                        break;
                    }
            }
            return table;
        }
    }
}
