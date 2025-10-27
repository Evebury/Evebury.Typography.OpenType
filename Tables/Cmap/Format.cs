using Evebury.Typography.OpenType.Binary;
using System.Collections.Generic;

namespace Evebury.Typography.OpenType.Tables.Cmap
{
    /// <summary>
    /// Base format class
    /// </summary>
    public abstract class Format
    {
        internal abstract void Read(BigEndianByteReader reader);

        internal abstract Dictionary<int, int> GetCmap();
    }
}
