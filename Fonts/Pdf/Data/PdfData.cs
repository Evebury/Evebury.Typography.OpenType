using Evebury.Typography.OpenType.Metrics;
using Evebury.Typography.OpenType.Tables;
using Evebury.Typography.OpenType.Tables.Glyf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Evebury.Typography.OpenType.Fonts.Pdf.Data
{

    /// <summary>
    /// All pdf data elements needed to write this font to a pdf
    /// </summary>
    public class PdfData : IDisposable
    {
     
        /// <summary>
        /// Font PostScript CID FindFont Name with a tag of exactly six uppercase letters to the font name 
        /// according to PDF Reference Section 5.5.3 'Font Subsets'
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// Font. Adding a reference to the cmap as "/ToUnicode {id} R" is required. Adding a reference to the descendant as "/DescendantFonts[{id} R]" is required.
        /// </summary>
        public string Font => $"/Type/Font/Subtype/Type0/Encoding/Identity-H/BaseFont/{Name}";


        /// <summary>
        /// File containing the raw font byte font data
        /// </summary>
        public byte[] File { get; internal set; }

       
        /// <summary>
        /// Cmap containing the raw cmap byte data
        /// </summary>
        public byte[] CMap { get; private set; }

        /// <summary>
        /// FontDescriptor. Adding a reference to the font file as "/FontFile2 {id} R" is required
        /// </summary>
        public string Descriptor { get; private set; }


        /// <summary>
        /// FontDescendant. Adding a reference to the font descriptor as "/FontDescriptor {id} R" is required
        /// </summary>
        public string Descendant { get; private set; }


        internal PdfData(string postScriptCIDName) 
        {
            WriteName(postScriptCIDName);
        }


        /// <summary>
        /// Adds a tag of exactly six uppercase letters to the font name 
        /// according to PDF Reference Section 5.5.3 'Font Subsets'
        /// </summary>
        private void WriteName(string postScriptCIDName) 
        {
            StringBuilder sb = new();
            byte[] bytes = Guid.NewGuid().ToByteArray();
            for (int idx = 0; idx < 6; idx++)
                sb.Append((char)('A' + bytes[idx] % 26));
            sb.Append('+');
            if (postScriptCIDName.StartsWith('/'))
            {
                sb.Append(postScriptCIDName[1..]);
            }
            else
            {
                sb.Append(postScriptCIDName);
            }
            Name = sb.ToString();
        }

        internal void Write(FontMetrics metrics, Dictionary<int, Glyph> cmap, string fontFamily) 
        {
            WriteCMap(cmap);
            WriteDescriptor(fontFamily, metrics);
            WriteDescendant(cmap);
        }

        private void WriteCMap(Dictionary<int, Glyph> cmap) 
        {

            StringBuilder sb = new();

            int lowIndex = 65536, highIndex = -1;
            foreach (int @char in cmap.Keys)
            {
                int index = cmap[@char].Index;
                lowIndex = Math.Min(lowIndex, index);
                highIndex = Math.Max(highIndex, index);
                sb.AppendLine($"<{index:X4}><{index:X4}><{@char:X4}>");
            }

            string cmapIndex = sb.ToString();


            using (MemoryStream stream = new())
            {
                using (StreamWriter sw = new(stream, Encoding.UTF8))
                {
                    sw.WriteLine("/CIDInit/ProcSet findresource begin");
                    sw.WriteLine("12 dict begin");
                    sw.WriteLine("begincmap");
                    sw.WriteLine("/CIDSystemInfo<</Registry (Adobe)/Ordering (UCS)/Supplement 0>> def");
                    sw.WriteLine("/CMapName/Adobe-Identity-UCS def/CMapType 2 def");
                    sw.WriteLine("1 begincodespacerange");
                    sw.WriteLine($"<{lowIndex:X4}><{highIndex:X4}>");
                    sw.WriteLine("endcodespacerange");
                    sw.WriteLine($"{cmap.Count} beginbfrange");
                    sw.Write(cmapIndex);
                    sw.WriteLine("endbfrange");
                    sw.WriteLine("endcmap CMapName currentdict /CMap defineresource pop end end");
                    sw.Flush();
                    CMap = stream.ToArray();
                }
            }
        }

        private void WriteDescriptor(string fontFamily, FontMetrics metrics) 
        {
            Descriptor descriptor = new();
            descriptor.Set(fontFamily, metrics);
            Descriptor = descriptor.Write(Name);
        }

        private void WriteDescendant(Dictionary<int, Glyph> cmap) 
        {
            StringBuilder sb = new();
            sb.Append("/Type/Font");
            sb.Append($"/BaseFont/{Name}");
            sb.Append("/Subtype/CIDFontType2");
            sb.Append("/CIDSystemInfo");
            sb.Append("<</Ordering(Identity)/Registry(Adobe)/Supplement 0>>");
            sb.Append("/W[");

            int length = cmap.Count;
            int index = 0;
            foreach (int @char in cmap.Keys)
            {
                Glyph glyph = cmap[@char];
                index++;
                if (index < length) 
                {
                    sb.Append($"{glyph.Index}[{glyph.AdvanceWidth}] ");
                }
                else sb.Append($"{glyph.Index}[{glyph.AdvanceWidth}]");

            }
            sb.Append(']');
            Descendant = sb.ToString();
        }


        #region dispose
        private bool disposedValue;

        /// <summary>
        /// Dispose
        /// </summary>
        /// <param name="disposing"></param>
        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    File = null;
                    CMap = null;
                    // TODO: dispose managed state (managed objects)
                }

                // TODO: free unmanaged resources (unmanaged objects) and override finalizer
                // TODO: set large fields to null
                disposedValue = true;
            }
        }

        // // TODO: override finalizer only if 'Dispose(bool disposing)' has code to free unmanaged resources
        // ~PdfData()
        // {
        //     // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
        //     Dispose(disposing: false);
        // }

        void IDisposable.Dispose()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
        #endregion
    }
}
