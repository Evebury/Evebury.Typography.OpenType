using Evebury.Typography.OpenType.Binary;
using System;

namespace Evebury.Typography.OpenType.Tables
{
    //https://learn.microsoft.com/en-us/typography/opentype/spec/fpgm

    /// <summary>
    /// fpgm — Font Program
    /// </summary>
    public sealed class FpgmTable : FontTable
    {
        /// <summary>
        /// ctor
        /// </summary>
        /// <param name="table"></param>
        public FpgmTable(Table table) : base(table)
        {
            IsRaw = true;
        }

        /// <summary>
        /// Reads the table data
        /// </summary>
        /// <param name="reader"></param>
        /// <exception cref="NotImplementedException"></exception>
        protected override void ReadData(BigEndianByteReader reader)
        {
            throw new NotImplementedException();
        }
    }
}
