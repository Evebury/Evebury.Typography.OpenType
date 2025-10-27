using Evebury.Typography.OpenType.Binary;
using System;

namespace Evebury.Typography.OpenType.Tables
{
    //https://learn.microsoft.com/en-us/typography/opentype/spec/prep

    /// <summary>
    /// prep — Control Value Program
    /// </summary>
    public sealed class PrepTable : FontTable
    {
        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="table"></param>
        public PrepTable(Table table) : base(table)
        {
            IsRaw = true;
        }

        /// <summary>
        /// Read table data
        /// </summary>
        /// <param name="reader"></param>
        /// <exception cref="NotImplementedException"></exception>
        protected override void ReadData(BigEndianByteReader reader)
        {
            throw new NotImplementedException();
        }
    }
}
