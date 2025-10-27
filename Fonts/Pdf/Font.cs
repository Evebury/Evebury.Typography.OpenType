using Evebury.Typography.OpenType.Binary;
using Evebury.Typography.OpenType.Fonts.Pdf.Data;
using Evebury.Typography.OpenType.Tables;
using Evebury.Typography.OpenType.Tables.Glyf;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Evebury.Typography.OpenType.Fonts.Pdf
{
    /// <summary>
    /// Pdf font
    /// </summary>
    public class Font : OpenType.Font
    {
        private GlyfTable _glyf;
        private HeadTable _head;
        private LocaTable _loca;
        private HheaTable _hhea;
        private HmtxTable _hmtx;
        private MaxpTable _maxp;

        private readonly Dictionary<int, Glyph> _usedGlyphs = [];

        private string _postScriptName;

        /// <summary>
        /// If the glyph is not found for a char replace with default char
        /// </summary>
        protected override bool UseDefaultChar => false;

        /// <summary>
        /// Load the needed tables for pdf
        /// </summary>
        /// <param name="defaultTables"></param>
        /// <param name="tables"></param>
        protected override void Load(Dictionary<Tag, FontTable> defaultTables, List<Table> tables)
        {
            _head = defaultTables[Tag.Head] as HeadTable;
            _glyf = defaultTables[Tag.Glyf] as GlyfTable;
            _loca = defaultTables[Tag.Loca] as LocaTable;
            _hhea = defaultTables[Tag.Hhea] as HheaTable;
            _hmtx = defaultTables[Tag.Hmtx] as HmtxTable;
            _maxp = defaultTables[Tag.Maxp] as MaxpTable;

            Table table;

            table = tables.Find(e => e.Tag == Tag.Name);
            NameTable nameTable = new(table);
            nameTable.ReadData();
            _postScriptName = nameTable.PostScriptName;

        }

        /// <summary>
        /// gets the glyph for a char and tracks it for writing only chars actually used in the pdf.
        /// </summary>
        /// <param name="char"></param>
        /// <returns></returns>
        public override Glyph GetGlyphForChar(int @char)
        {
            if (_usedGlyphs.TryGetValue(@char, out Glyph value)) return value;
            Glyph glyph = base.GetGlyphForChar(@char);
            _usedGlyphs.Add(@char, glyph);
            return glyph;
        }


        /// <summary>
        /// writes the text as unicode
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public string ToUniCodeText(string text)
        {
            char[] chars = text.ToCharArray();
            StringBuilder sb = new();
            sb.Append('<');
            for (int i = 0; i < chars.Length; i++)
            {
                Glyph glyph = GetGlyphForChar(chars[i]);
                sb.Append($"{glyph.Index:X4}");
            }
            sb.Append('>');
            return sb.ToString();
        }


        /// <summary>
        /// Gets all data for writing the font to pdf
        /// </summary>
        /// <returns></returns>
        public PdfData GetPdfData()
        {
            PdfData pdf = new(_postScriptName);
            pdf.Write(Metrics, _usedGlyphs, FontFamily);

            Dictionary<int, byte[]> glyphs = [];
            List<int> glyphIndex = [];
            foreach (int @char in _usedGlyphs.Keys)
            {
                Glyph glyph = _usedGlyphs[@char];
                int index = glyph.Index;
                if (!glyphs.ContainsKey(index))
                {
                    byte[] data = glyph.GetData();
                    glyphs.Add(index, data);
                    glyphIndex.Add(index);

                    if (glyph.Type == GlyphType.COMPOSITE)
                    {
                        foreach (CompositeGlyph composite in glyph.Composites)
                        {
                            if (!glyphs.ContainsKey(composite.Index))
                            {
                                Glyph cglyph = _glyf.Glyphs[composite.Index];
                                byte[] cdata = cglyph.GetData();
                                glyphs.Add(composite.Index, cdata);
                                glyphIndex.Add(composite.Index);
                            }

                        }
                    }
                }
            }
            glyphIndex.Sort();

            int glypCount = _glyf.Glyphs.Count;

            //set loca table to index used glyphs only
            _loca.Offsets = new int[glypCount + 1]; //include last length
            int offset = 0;
            for (int index = 0; index <= glypCount; index++)
            {
                _loca.Offsets[index] = offset;
                if (glyphs.TryGetValue(index, out byte[] data)) 
                {
                    offset += data.Length;
                }
            }

            using (MemoryStream stream = new())
            {
                BigEndianStreamWriter writer = new(stream);
                for (int index = 0; index < glypCount; index++)
                {
                    if (glyphs.TryGetValue(index, out byte[] data))
                    {
                        writer.WriteBytes(data);
                    }
                }
                _glyf.SetData(stream.ToArray());
            }



            //add tables always in this order
            List<Table> tables =
            [
                _glyf.GetTable(),
                _head.GetTable(),
                _hhea.GetTable(),
                _hmtx.GetTable(),
                _loca.GetTable(),
                _maxp.GetTable(),
            ];


            pdf.File = Write(tables);

            return pdf;
        }


        /// <summary>
        /// Optional reset of all used chars 
        /// </summary>
        public void Reset() 
        {
            _usedGlyphs.Clear(); // reset used glyphs for optional reuse of this font
        }


        /// <summary>
        /// Load the font from a stream
        /// </summary>
        /// <param name="stream"></param>
        /// <returns></returns>
        public static Font FromStream(Stream stream) 
        {
            Font font = new();
            font.Load(stream);
            return font;
        }
    }
}
