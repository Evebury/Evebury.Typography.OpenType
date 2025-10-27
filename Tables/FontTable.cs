using Evebury.Typography.OpenType.Binary;

namespace Evebury.Typography.OpenType.Tables
{
    /// <summary>
    /// Base font table class
    /// </summary>
    /// <remarks>
    /// ctor
    /// </remarks>
    /// <param name="table"></param>
    public abstract class FontTable(Table table)
    {
        private readonly Table _table = table;
        
        ///// <summary>
        ///// Tag of the table instance
        ///// </summary>
        //public Tag Tag { get { return _table.Tag; } }

        /// <summary>
        /// If is raw bytes are stored and table is not exploded to code
        /// </summary>
        protected bool IsRaw { get; set; }

        /// <summary>
        /// Reads the table data
        /// </summary>
        public void ReadData()
        {
            if (IsRaw) return;

            BigEndianByteReader reader = GetBigEndianByteReader();
            ReadData(reader);
            _table.ClearBytes();
        }

        /// <summary>
        /// Gets the reader
        /// </summary>
        /// <returns></returns>
        protected BigEndianByteReader GetBigEndianByteReader() 
        {
            return new BigEndianByteReader(_table.Bytes);
        }

        /// <summary>
        /// Reads the table data
        /// </summary>
        /// <param name="reader"></param>
        protected abstract void ReadData(BigEndianByteReader reader);

        /// <summary>
        /// Gets the table for writing
        /// </summary>
        /// <returns cref="Table"></returns>
        public virtual Table GetTable() 
        {
            return _table;
        }

        /// <summary>
        /// Sets the table actual data in bytes
        /// </summary>
        /// <param name="data"></param>
        public void SetData(byte[] data) 
        {
            _table.SetData(data);
        }
    }
}
