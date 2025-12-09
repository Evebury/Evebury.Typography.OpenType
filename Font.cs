using Evebury.Typography.OpenType.Binary;
using Evebury.Typography.OpenType.Exceptions;
using Evebury.Typography.OpenType.Metrics;
using Evebury.Typography.OpenType.Numerics;
using Evebury.Typography.OpenType.Tables;
using Evebury.Typography.OpenType.Tables.Glyf;
using Evebury.Typography.OpenType.Text;
using Evebury.Typography.OpenType.Text.Calculation;
using System;
using System.Collections.Generic;
using System.IO;

namespace Evebury.Typography.OpenType
{
    /// <summary>
    /// OpenType font class holds cmap data and general metrics only. Inherit from this class for use case
    /// </summary>
    public abstract class Font
    {
        /// <summary>
        /// If true replaces missing glyfs with the default char glyph else will throw GlyphNotFound exception
        /// </summary>
        protected virtual bool UseDefaultChar => true;

        /// <summary>
        /// Font format
        /// </summary>
        protected FontFormat Format { get; private set; }

        private readonly Dictionary<int, Glyph> Cmap = [];
        private int _defaultChar;

        /// <summary>
        /// Font Family name.
        /// </summary>
        public string FontFamily { get; private set; }

        /// <summary>
        /// Font style.
        /// </summary>
        public string FontStyle { get; private set; }

        /// <summary>
        /// Full font name.
        /// </summary>
        public string FulllFontName { get; private set; }

        /// <summary>
        /// Metrics
        /// </summary>
        public FontMetrics Metrics { get; private set; } = new FontMetrics();

        /// <summary>
        /// Optional xref for use in other applications
        /// </summary>
        public string XRef { get; set; }

        /// <summary>
        /// Glyph Index Information (lowerbound and upperbound)
        /// </summary>
        public GlyphIndex GlyphIndex { get; private set; }


        /// <summary>
        /// Gets the metrics for a glyph for the given point size
        /// </summary>
        /// <param name="char">the character</param>
        /// <param name="pointSize">pointsize in points</param>
        /// <returns></returns>
        /// <exception cref="ArgumentOutOfRangeException">if pointsize smaller or equal 0 or larger than 100</exception>
        public GlyphMetrics GetGlyphMetrics(char @char, float pointSize) 
        {
            if (pointSize <= 0 || pointSize > 100) throw new ArgumentOutOfRangeException(nameof(pointSize));
           
            float scale = pointSize / Metrics.UnitsPerEm;

            Glyph glyph = GetGlyphForChar(@char);

            GlyphMetrics metrics = new()
            {
                LeftSideBearing = glyph.LeftSideBearing * scale,
                RightSideBearing = glyph.RightSideBearing * scale,
                AdvanceWidth = glyph.AdvanceWidth * scale,
                Ascender = glyph.BoundingBox.Ymax * scale,
                Descender = glyph.BoundingBox.Ymin * scale
            };

            return metrics;
        }


        /// <summary>
        /// Gets the metrics for given textstyle
        /// </summary>
        /// <param name="text"></param>
        /// <param name="textStyle"></param>
        /// <returns cref="TextMetrics"></returns>
        /// <exception cref="ArgumentNullException">if text or textstyle is null</exception>
        public TextMetrics GetTextMetrics(string text, TextStyle textStyle)
        {
            if(string.IsNullOrEmpty(text)) throw new ArgumentNullException(nameof(text));
            ArgumentNullException.ThrowIfNull(textStyle);

            float pointSize = textStyle.PointSize;

            TextMetrics metrics = new()
            {
                PointSize = pointSize,
            };

            float em = Metrics.UnitsPerEm;
            float scale = pointSize / em;

            switch (textStyle.ScriptType)
            {
                case ScriptType.SuperScript:
                    {
                        
                        float ds = Metrics.SuperScript.YSize / em;
                        scale *= ds;
                        pointSize *= ds;

                        metrics.YOffset = Metrics.SuperScript.YOffset / em * pointSize;
                        metrics.XOffset = Metrics.SuperScript.XOffset / em * pointSize;
                        metrics.PointSize = pointSize;
                        break;
                    }
                case ScriptType.SubScript:
                    {
                        float ds = Metrics.SubScript.YSize / em;
                        scale *= ds;
                        pointSize *= ds;

                        //set as a descender
                        metrics.YOffset = -1 * Metrics.SubScript.YOffset / em * pointSize;
                        metrics.XOffset = Metrics.SubScript.XOffset / em * pointSize;
                        metrics.PointSize = pointSize;
                        break;
                    }
            }

            char[] chars = text.ToCharArray();
            int length = chars.Length;
            for (int i = 0; i < length; i++)
            {
                Glyph glyph = GetGlyphForChar(chars[i]);

                metrics.Width += glyph.AdvanceWidth;

                if (glyph.BoundingBox.Ymax > metrics.Ascender) metrics.Ascender = glyph.BoundingBox.Ymax;
                if (glyph.BoundingBox.Ymin < metrics.Descender) metrics.Descender = glyph.BoundingBox.Ymin;

            }

            metrics.Width *= scale;
            metrics.Ascender *= scale;
            metrics.Descender *= scale;

            if (textStyle.UnderLine)
            {
                metrics.UnderLine = new()
                {
                    Width = metrics.Width,
                    Thickness = Metrics.UnderLine.Thickness / em * pointSize,
                    YOffset = Metrics.UnderLine.YOffset / em * pointSize,
                };
            }

            if (textStyle.StrikeOut)
            {
                metrics.StrikeOut = new()
                {
                    Width = metrics.Width,
                    Thickness = Metrics.StrikeOut.Thickness / em * pointSize,
                    YOffset = Metrics.StrikeOut.YOffset / em * pointSize,
                };
            }

            return metrics;
        }

        /// <summary>
        /// Gets a calculated textframe with lines
        /// </summary>
        /// <param name="boundingBox">the boundingbox of the textframe</param>
        /// <param name="textStyleRanges">textstyleranges of this textframe</param>
        /// <param name="options">additional options</param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException">if boundingbox (depending overflow mode) or textstyleranges is null or empty</exception>
        public static TextFrame GetTextFrame(Rectangle boundingBox, List<TextStyleRange> textStyleRanges, TextFrameOptions options = default) 
        {
            switch (options.OverFlowMode) 
            {
                case OverFlowMode.Size: 
                    {
                        if (boundingBox.Width < 0 || boundingBox.Height < 0) throw new ArgumentNullException(nameof(boundingBox));
                        break;
                    }
                case OverFlowMode.Auto: 
                    {
                        if (boundingBox.Width <= 0 || boundingBox.Height < 0) throw new ArgumentNullException(nameof(boundingBox));
                        break;
                    }
                case OverFlowMode.None:
                case OverFlowMode.PointSize: 
                    {
                        if (boundingBox.Width <= 0 || boundingBox.Height <= 0) throw new ArgumentNullException(nameof(boundingBox));
                        break;
                    }
            }
            ArgumentNullException.ThrowIfNull(textStyleRanges);
            if(textStyleRanges.Count == 0) throw new ArgumentNullException(nameof(textStyleRanges));
            LineCalculator calculator = new(boundingBox, options);
            return calculator.Calculate(textStyleRanges);
        }


        /// <summary>
        /// Returns the actual Glyph for given char
        /// </summary>
        /// <param name="char"></param>
        /// <returns></returns>
        /// <exception cref="GlyphNotFoundException"></exception>
        public virtual Glyph GetGlyphForChar(int @char)
        {
            if (Cmap.TryGetValue(@char, out Glyph value)) return value;
            else
            {

                if (Character.IsSpace(@char, out int space)) 
                {
                    return GetGlyphForChar(space);
                }

                if (UseDefaultChar)
                {
                    Glyph glyph = Cmap[_defaultChar];
                    Cmap.Add(@char, glyph);
                    return glyph;
                }
                else throw new GlyphNotFoundException(FulllFontName, @char);
            }
        }

        /// <summary>
        /// Checks if Glyph is defined in font for given character code
        /// </summary>
        /// <param name="char"></param>
        /// <returns>true if defined in font</returns>
        public bool GlyphExists(int @char) 
        {
            return Cmap.ContainsKey(@char);
        }

        #region load
        /// <summary>
        /// Loads a font from bytes
        /// </summary>
        /// <param name="fontData"></param>
        /// <exception cref="ArgumentNullException"></exception>
        public void Load(byte[] fontData)
        {
            if (fontData == null || fontData.Length == 0) throw new ArgumentNullException(nameof(fontData));

            using (MemoryStream stream = new(fontData))
            {
                Load(stream);
            }
        }


        /// <summary>
        /// Loads a font from a stream
        /// </summary>
        /// <param name="stream"></param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException"></exception>
        /// <exception cref="NotSupportedException"></exception>
        public void Load(Stream stream)
        {
            ArgumentNullException.ThrowIfNull(stream);
            if (stream.Length == 0 || !stream.CanRead) throw new ArgumentException("Stream failed to open or can not be read");

            TableDirectory direcory = TableDirectory.Read(stream);
            Format = direcory.SfntVersion;
            if (Format == FontFormat.Compact) throw new NotSupportedException();
            List<Table> tables = direcory.Tables;

            Table table = tables.Find(e => e.Tag == Tag.Name);
            NameTable nameTable = new(table);
            nameTable.ReadInitialData();
            FontFamily = nameTable.FontFamilyName;
            FontStyle = nameTable.FontSubFamilyName;
            FulllFontName = nameTable.FullFontName;
            Dictionary<Tag, FontTable> defaultTables = Load(tables);
            Load(defaultTables, tables);
        }


        /// <summary>
        /// override this method to handle tables for writing or lookup
        /// </summary>
        /// <param name="defaultTables">head, maxp, hhea, hmtx, cmap, OS2, post tables. If format = TrueType : loca, glyf</param>
        /// <param name="tables">all other tables</param>
        protected virtual void Load(Dictionary<Tag, FontTable> defaultTables, List<Table> tables) { }


        /// <summary>
        /// Sets up the default font tables
        /// </summary>
        /// <param name="tables">all available tables in this font</param>
        /// <returns>head, maxp, hhea, hmtx, cmap, OS2 tables. If format = TrueType : loca, glyf</returns>
        private Dictionary<Tag, FontTable> Load(List<Table> tables)
        {
            Dictionary<Tag, FontTable> fontTables = [];

            Table table;

            table = tables.Find(e => e.Tag == Tag.Head);
            HeadTable headTable = new(table);
            headTable.ReadData();
            tables.Remove(table);
            fontTables.Add(Tag.Head, headTable);

            Metrics.Set(headTable);


            table = tables.Find(e => e.Tag == Tag.Maxp);
            MaxpTable maxpTable = new(table);
            maxpTable.ReadData();
            tables.Remove(table);
            fontTables.Add(Tag.Maxp, maxpTable);

            table = tables.Find(e => e.Tag == Tag.Hhea);
            HheaTable hheaTable = new(table);
            hheaTable.ReadData();
            tables.Remove(table);
            fontTables.Add(Tag.Hhea, hheaTable);

            Metrics.Set(hheaTable);

            table = tables.Find(e => e.Tag == Tag.Hmtx);
            HmtxTable hmtxTable = new(hheaTable, maxpTable, table);
            hmtxTable.ReadData();
            tables.Remove(table);
            fontTables.Add(Tag.Hmtx, hmtxTable);

            table = tables.Find(e => e.Tag == Tag.OS2);
            OS2Table oS2Table = new(table);
            oS2Table.ReadData();
            tables.Remove(table);
            fontTables.Add(Tag.OS2, oS2Table);

            Metrics.Set(oS2Table);
            _defaultChar = oS2Table.DefaultChar;

            table = tables.Find(e => e.Tag == Tag.Cmap);
            CmapTable cmapTable = new(table);
            cmapTable.ReadData();
            tables.Remove(table);
            fontTables.Add(Tag.Cmap, cmapTable);

            table = tables.Find(e => e.Tag == Tag.Post);
            PostTable postTable = new(table);
            postTable.ReadData();
            tables.Remove(table);
            fontTables.Add(Tag.Post, postTable);

            Metrics.Set(postTable);


            switch (Format)
            {
                case FontFormat.TrueType:
                    {
                        table = tables.Find(e => e.Tag == Tag.Loca);
                        LocaTable locaTable = new(headTable, table);
                        locaTable.ReadData();
                        tables.Remove(table);
                        fontTables.Add(Tag.Loca, locaTable);

                        table = tables.Find(e => e.Tag == Tag.Glyf);
                        GlyfTable glyfTable = new(locaTable, hmtxTable, table);
                        glyfTable.ReadData();
                        tables.Remove(table);
                        fontTables.Add(Tag.Glyf, glyfTable);

                        int lowerBound = int.MaxValue;
                        int upperBound = int.MinValue;

                        Dictionary<int, int> cmap = cmapTable.GetCmap();
                        foreach (int @char in cmap.Keys)
                        {
                            if(@char <  lowerBound) lowerBound = @char;
                            if(@char > upperBound) upperBound = @char;
                            Cmap.Add(@char, glyfTable.Glyphs[cmap[@char]]);
                        }
                        GlyphIndex = new(lowerBound, upperBound);
                        break;
                    }
            }

            return fontTables;
        }
        #endregion

        #region write font
        /// <summary>
        /// Writes all tables
        /// </summary>
        /// <param name="tables"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException"></exception>
        protected byte[] Write(List<Table> tables)
        {
            ArgumentNullException.ThrowIfNull(tables);
            if (tables.Count == 0) throw new ArgumentException("expected table list but count equals zero");

            using (MemoryStream stream = new())
            {
                Write(tables, stream);
                return stream.ToArray();
            }
        }

        /// <summary>
        /// Writes tables to a stream
        /// </summary>
        /// <param name="tables"></param>
        /// <param name="stream"></param>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentException"></exception>
        protected void Write(List<Table> tables, Stream stream)
        {
            ArgumentNullException.ThrowIfNull(stream);
            if (stream.Length != 0 || !stream.CanWrite) throw new ArgumentException("stream length is zero or can not be written to");

            BigEndianStreamWriter writer = new(stream);
            TableDirectory.Write(writer, Format, tables);
        }
        #endregion
    }
}
