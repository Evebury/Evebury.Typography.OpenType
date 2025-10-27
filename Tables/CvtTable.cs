using Evebury.Typography.OpenType.Binary;

namespace Evebury.Typography.OpenType.Tables
{
    //https://learn.microsoft.com/en-us/typography/opentype/spec/cvt

    /// <summary>
    /// cvt — Control Value Table
    /// </summary>
    /// <param name="table"></param>
    public sealed class CvtTable(Table table) : FontTable(table)
    {
        /// <summary>
        /// Control Values
        /// </summary>
        public short[] ControlValues { get; private set; } = [];

        /// <inheritdoc/>
        protected override void ReadData(BigEndianByteReader reader)
        {
            int length = reader.Length / 2;
            ControlValues = new short[length];
            for (int i = 0; i < length; i++) 
            {
                ControlValues[i] = reader.ReadInt16();
            }
        }
    }
}
