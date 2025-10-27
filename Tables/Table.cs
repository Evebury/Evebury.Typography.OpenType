namespace Evebury.Typography.OpenType.Tables
{
    /// <summary>
    /// Font table
    /// </summary>
    public sealed class Table
    {
        /// <summary>
        /// Tag
        /// </summary>
        public Tag Tag { get; private set; }

        internal byte[] Bytes { get; private set; }


        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="tag"></param>
        public Table(Tag tag) 
        {
            Tag = tag;
        }

        internal Table(Tag tag, byte[] bytes)
        {
            Tag = tag;
            Bytes = bytes;
        }

        internal void ClearBytes() 
        {
            Bytes = null;
        }

        internal void SetData(byte[] bytes) 
        {
            Bytes = bytes;
        }
    }
}
