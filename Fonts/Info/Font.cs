using Evebury.Typography.OpenType.Tables;
using System.Collections.Generic;

namespace Evebury.Typography.OpenType.Fonts.Info
{
    /// <summary>
    /// Info font
    /// </summary>
    public class Font : OpenType.Font
    {
        /// <summary>
        /// NameTable
        /// </summary>
        public NameTable NameTable { get; private set; }

        /// <summary>
        /// HeadTable
        /// </summary>
        public HeadTable HeadTable { get; private set; }



        /// <summary>
        /// Load the required tables
        /// </summary>
        /// <param name="defaultTables"></param>
        /// <param name="tables"></param>
        protected override void Load(Dictionary<Tag, FontTable> defaultTables, List<Table> tables)
        {
            Table table = tables.Find(e => e.Tag == Tag.Name);
            NameTable = new NameTable(table);
            NameTable.ReadData();

            HeadTable = defaultTables[Tag.Head] as HeadTable;
        }
    }
}
