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
        /// Name Table
        /// </summary>
        public NameTable NameTable { get; private set; }

        /// <summary>
        /// Head Table
        /// </summary>
        public HeadTable HeadTable { get; private set; }

        /// <summary>
        /// Maximum Profile Table
        /// </summary>
        public MaxpTable MaxpTable { get; private set; }

        /// <summary>
        /// Horizontal Header Table
        /// </summary>
        public HheaTable HheaTable { get; private set; }


        /// <summary>
        /// OS/2 and Windows Metrics Table
        /// </summary>
        public OS2Table OS2Table { get; private set; }

        /// <summary>
        /// PostScript Table
        /// </summary>
        public PostTable PostTable { get; private set; }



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
            MaxpTable = defaultTables[Tag.Maxp] as MaxpTable;
            HheaTable = defaultTables[Tag.Hhea] as HheaTable;
            OS2Table = defaultTables[Tag.OS2] as OS2Table;
            PostTable = defaultTables[Tag.Post] as PostTable;
        }
    }
}
