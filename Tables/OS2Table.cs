using Evebury.Typography.OpenType.Binary;
using Evebury.Typography.OpenType.Tables.OS2;
using System.IO;

namespace Evebury.Typography.OpenType.Tables
{
    //https://learn.microsoft.com/en-us/typography/opentype/spec/os2

    /// <summary>
    /// OS/2 — OS/2 and Windows Metrics Table
    /// </summary>
    /// <param name="table"></param>
    public sealed class OS2Table(Table table) : FontTable(table)
    {
        /// <summary>
        /// The version number for the OS/2 table: 0x0000 to 0x0005.
        /// </summary>
        public ushort Version { get; private set; }

        /// <summary>
        /// The Average Character Width field specifies the arithmetic average of the escapement (width) of all non-zero width glyphs in the font.
        /// </summary>
        public short AvgCharWidth { get; private set; }

        /// <summary>
        /// Indicates the visual weight (degree of blackness or thickness of strokes) of the characters in the font. Values from 1 to 1000 are valid.
        /// </summary>
        public short WeightClass { get; private set; }

        /// <summary>
        /// Indicates a relative change from the normal aspect ratio (width to height ratio) as specified by a font designer for the glyphs in a font.
        /// </summary>
        public WidthClass WidthClass { get; private set; }

        /// <summary>
        /// Indicates font embedding licensing rights for the font.
        /// </summary>
        public ushort TypeFlags { get; private set; }

        /// <summary>
        /// The recommended horizontal size in font design units for subscripts for this font. Should be > 0.
        /// </summary>
        public short SubScriptXSize { get; private set; }

        /// <summary>
        /// The recommended vertical size in font design units for subscripts for this font. Should be > 0.
        /// </summary>
        public short SubScriptYSize { get; private set; }

        /// <summary>
        /// The recommended horizontal offset in font design units for subscripts for this font.
        /// </summary>
        public short SubScriptXOffset { get; private set; }

        /// <summary>
        /// The recommended vertical offset in font design units from the baseline for subscripts for this font.
        /// </summary>
        public short SubScriptYOffset { get; private set; }

        /// <summary>
        /// The recommended horizontal size in font design units for superscripts for this font. Should be > 0.
        /// </summary>
        public short SuperScriptXSize { get; private set; }

        /// <summary>
        /// The recommended vertical size in font design units for superscripts for this font. Should be > 0.
        /// </summary>
        public short SuperScriptYSize { get; private set; }

        /// <summary>
        /// 	The recommended horizontal offset in font design units for superscripts for this font.
        /// </summary>
        public short SuperScriptXOffset { get; private set; }

        /// <summary>
        /// The recommended vertical offset in font design units from the baseline for superscripts for this font.
        /// </summary>
        public short SuperScriptYOffset { get; private set; }

        /// <summary>
        /// Thickness of the strikeout stroke in font design units. Should be > 0.
        /// </summary>
        public short StrikeOutSize { get; private set; }

        /// <summary>
        /// The position of the top of the strikeout stroke relative to the baseline in font design units.
        /// </summary>
        public short StrikeOutPosition { get; private set; }

        /// <summary>
        /// This field provides a classification of font-family design.
        /// </summary>
        public short FamilyClass { get; private set; }

        /// <summary>
        /// This 10-byte array of numbers is used to describe the visual characteristics of a given typeface. These characteristics are then used to associate the font with other fonts of similar appearance having different names.
        /// </summary>
        public byte[] Panose { get; private set; }

        /// <summary>
        /// This field is used to specify the Unicode blocks or ranges encompassed by the font file in 'cmap' subtables for platform 3, encoding ID 1 (Microsoft platform, Unicode BMP) and platform 3, encoding ID 10 (Microsoft platform, Unicode full repertoire). If a bit is set (1), then the Unicode ranges assigned to that bit are considered functional. If the bit is clear (0), then the range is not considered functional. Each of the bits is treated as an independent flag and the bits can be set in any combination. The determination of “functional” is left up to the font designer, although character set selection should attempt to be functional by ranges if at all possible.
        /// </summary>
        public uint UnicodeRange1 { get; private set; }
        /// <summary>
        /// This field is used to specify the Unicode blocks or ranges encompassed by the font file in 'cmap' subtables for platform 3, encoding ID 1 (Microsoft platform, Unicode BMP) and platform 3, encoding ID 10 (Microsoft platform, Unicode full repertoire). If a bit is set (1), then the Unicode ranges assigned to that bit are considered functional. If the bit is clear (0), then the range is not considered functional. Each of the bits is treated as an independent flag and the bits can be set in any combination. The determination of “functional” is left up to the font designer, although character set selection should attempt to be functional by ranges if at all possible.
        /// </summary>
        public uint UnicodeRange2 { get; private set; }
        /// <summary>
        /// This field is used to specify the Unicode blocks or ranges encompassed by the font file in 'cmap' subtables for platform 3, encoding ID 1 (Microsoft platform, Unicode BMP) and platform 3, encoding ID 10 (Microsoft platform, Unicode full repertoire). If a bit is set (1), then the Unicode ranges assigned to that bit are considered functional. If the bit is clear (0), then the range is not considered functional. Each of the bits is treated as an independent flag and the bits can be set in any combination. The determination of “functional” is left up to the font designer, although character set selection should attempt to be functional by ranges if at all possible.
        /// </summary>
        public uint UnicodeRange3 { get; private set; }
        /// <summary>
        /// This field is used to specify the Unicode blocks or ranges encompassed by the font file in 'cmap' subtables for platform 3, encoding ID 1 (Microsoft platform, Unicode BMP) and platform 3, encoding ID 10 (Microsoft platform, Unicode full repertoire). If a bit is set (1), then the Unicode ranges assigned to that bit are considered functional. If the bit is clear (0), then the range is not considered functional. Each of the bits is treated as an independent flag and the bits can be set in any combination. The determination of “functional” is left up to the font designer, although character set selection should attempt to be functional by ranges if at all possible.
        /// </summary>
        public uint UnicodeRange4 { get; private set; }

        /// <summary>
        /// The four character identifier for the vendor of the given typeface.
        /// </summary>
        public uint VendorID { get; private set; }

        /// <summary>
        /// Contains information concerning the nature of the font patterns
        /// </summary>
        public SelectionFlags SelectionFlags { get; private set; }

        /// <summary>
        /// Uses typo metrics
        /// </summary>
        public bool UseTypoMetrics => (SelectionFlags & SelectionFlags.USE_TYPO_METRICS) == SelectionFlags.USE_TYPO_METRICS;

        /// <summary>
        /// The minimum Unicode index (character code) in this font, according to the 'cmap' subtable for platform ID 3 and platform- specific encoding ID 0 or 1. For most fonts supporting Win-ANSI or other character sets, this value would be 0x0020. This field cannot represent supplementary character values (codepoints greater than 0xFFFF). Fonts that support supplementary characters should set the value in this field to 0xFFFF if the minimum index value is a supplementary character.
        /// </summary>
        public ushort FirstCharIndex { get; private set; }

        /// <summary>
        /// The maximum Unicode index (character code) in this font, according to the 'cmap' subtable for platform ID 3 and encoding ID 0 or 1. This value depends on which character sets the font supports. This field cannot represent supplementary character values (codepoints greater than 0xFFFF). Fonts that support supplementary characters should set the value in this field to 0xFFFF.
        /// </summary>
        public ushort LastCharIndex { get; private set; }

        /// <summary>
        /// The typographic ascender for this font. This field should be combined with the sTypoDescender and sTypoLineGap values to determine default line spacing.
        /// </summary>
        public short TypoAscender { get; private set; }

        /// <summary>
        /// The typographic descender for this font. This field should be combined with the sTypoAscender and sTypoLineGap values to determine default line spacing.
        /// </summary>
        public short TypoDescender { get; private set; }

        /// <summary>
        /// The typographic line gap for this font. This field should be combined with the sTypoAscender and sTypoDescender values to determine default line spacing.
        /// </summary>
        public short TypoLineGap { get; private set; }

        /// <summary>
        /// The “Windows ascender” metric. This should be used to specify the height above the baseline for a clipping region.
        /// </summary>
        public ushort WinAscent { get; private set; }

        /// <summary>
        /// The “Windows descender” metric. This should be used to specify the vertical extent below the baseline for a clipping region.
        /// </summary>
        public ushort WinDescent { get; private set; }

        /// <summary>
        /// This field is used to specify the code pages encompassed by the font file in the 'cmap' subtable for platform 3, encoding ID 1 (Windows platform, Unicode BMP). If the font file is encoding ID 0, then the Symbol Character Set bit should be set.
        /// </summary>
        public uint CodePageRange1 { get; private set; }
        /// <summary>
        /// This field is used to specify the code pages encompassed by the font file in the 'cmap' subtable for platform 3, encoding ID 1 (Windows platform, Unicode BMP). If the font file is encoding ID 0, then the Symbol Character Set bit should be set.
        /// </summary>
        public uint CodePageRange2 { get; private set; }

        /// <summary>
        /// This metric specifies the distance between the baseline and the approximate height of non-ascending lowercase letters measured in font design units. This value would normally be specified by a type designer but in situations where that is not possible, for example when a legacy font is being converted, the value may be set equal to the top of the unscaled and unhinted glyph bounding box of the glyph encoded at U+0078 (LATIN SMALL LETTER X). If no glyph is encoded in this position the field should be set to 0.
        /// </summary>
        public short XHeight { get; private set; }

        /// <summary>
        /// This metric specifies the distance between the baseline and the approximate height of uppercase letters measured in font design units. This value would normally be specified by a type designer but in situations where that is not possible, for example when a legacy font is being converted, the value may be set equal to the top of the unscaled and unhinted glyph bounding box of the glyph encoded at U+0048 (LATIN CAPITAL LETTER H). If no glyph is encoded in this position the field should be set to 0.
        /// </summary>
        public short CapHeight { get; private set; }

        /// <summary>
        /// This is the Unicode code point, in UTF-16 encoding, of a character that can be used for a default glyph if a requested character is not supported in the font. If the value of this field is zero, glyph ID 0 is to be used for the default character. This field cannot represent supplementary-plane character values (code points greater than 0xFFFF), and so applications are strongly discouraged from using this field.
        /// </summary>
        public ushort DefaultChar { get; private set; }

        /// <summary>
        /// This is the Unicode code point, in UTF-16 encoding, of a character that can be used as a default break character. The break character is used to separate words and justify text. Most fonts specify U+0020 SPACE as the break character. This field cannot represent supplementary-plane character values (code points greater than 0xFFFF), and so applications are strongly discouraged from using this field.
        /// </summary>
        public ushort BreakChar { get; private set; }

        /// <summary>
        /// The maximum length of a target glyph context for any feature in this font. For example, a font which has only a pair kerning feature should set this field to 2. If the font also has a ligature feature in which the glyph sequence “f f i” is substituted by the ligature “ffi”, then this field should be set to 3. This field could be useful to sophisticated line-breaking engines in determining how far they should look ahead to test whether something could change that affects the line breaking. For chaining contextual lookups, the length of the string (covered glyph) + (input sequence) + (lookahead sequence) should be considered.
        /// </summary>
        public ushort MaxContext { get; private set; }

        /// <summary>
        /// This field is used for fonts with multiple optical styles.
        /// </summary>
        public ushort LowerOpticalPointSize { get; private set; }

        /// <summary>
        /// This field is used for fonts with multiple optical styles.
        /// </summary>
        public ushort UpperOpticalPointSize { get; private set; }

        /// <inheritdoc/>
        protected override void ReadData(BigEndianByteReader reader)
        {
            Version = reader.ReadUInt16();
            AvgCharWidth = reader.ReadInt16();
            WeightClass = (short)reader.ReadUInt16();
            WidthClass =(WidthClass) reader.ReadUInt16();
            TypeFlags = reader.ReadUInt16();
            SubScriptXSize = reader.ReadInt16();
            SubScriptYSize = reader.ReadInt16();
            SubScriptXOffset = reader.ReadInt16();
            SubScriptYOffset = reader.ReadInt16();
            SuperScriptXSize = reader.ReadInt16();
            SuperScriptYSize = reader.ReadInt16();
            SuperScriptXOffset = reader.ReadInt16();
            SuperScriptYOffset = reader.ReadInt16();
            StrikeOutSize = reader.ReadInt16();
            StrikeOutPosition = reader.ReadInt16();
            FamilyClass = reader.ReadInt16();
            Panose = reader.ReadBytes(10);
            UnicodeRange1 = reader.ReadUInt32();
            UnicodeRange2 = reader.ReadUInt32();
            UnicodeRange3 = reader.ReadUInt32();
            UnicodeRange4 = reader.ReadUInt32();
            VendorID = reader.ReadUInt32();
            SelectionFlags = (SelectionFlags)reader.ReadUInt16();
            FirstCharIndex = reader.ReadUInt16();
            LastCharIndex = reader.ReadUInt16();
            TypoAscender = reader.ReadInt16();
            TypoDescender = reader.ReadInt16();
            TypoLineGap = reader.ReadInt16();
            WinAscent = reader.ReadUInt16();
            WinDescent = reader.ReadUInt16();
            if (Version > 0)
            {
                CodePageRange1 = reader.ReadUInt32();
                CodePageRange2 = reader.ReadUInt32();
                if (Version > 1)
                {
                    XHeight = reader.ReadInt16();
                    CapHeight = reader.ReadInt16();
                    DefaultChar = reader.ReadUInt16();
                    BreakChar = reader.ReadUInt16();
                    MaxContext = reader.ReadUInt16();
                }
                if (Version > 4)
                {
                    LowerOpticalPointSize = reader.ReadUInt16();
                    UpperOpticalPointSize = reader.ReadUInt16();
                }
            }
        }

        /// <inheritdoc/>
        public override Table GetTable()
        {
            using (MemoryStream stream = new())
            {
                BigEndianStreamWriter writer = new(stream);
                writer.WriteInt16(Version);

                writer.WriteInt16(AvgCharWidth);
                writer.WriteUInt16((ushort)WeightClass);
                writer.WriteUInt16((ushort)WidthClass);
                writer.WriteUInt16(TypeFlags);
                writer.WriteInt16(SubScriptXSize);
                writer.WriteInt16(SubScriptYSize);
                writer.WriteInt16(SubScriptXOffset);
                writer.WriteInt16(SubScriptYOffset);
                writer.WriteInt16(SuperScriptXSize);
                writer.WriteInt16(SuperScriptYSize);
                writer.WriteInt16(SuperScriptXOffset);
                writer.WriteInt16(SuperScriptYOffset);
                writer.WriteInt16(StrikeOutSize);
                writer.WriteInt16(StrikeOutPosition);
                writer.WriteInt16(FamilyClass);
                writer.WriteBytes(Panose);
                writer.WriteUInt32(UnicodeRange1);
                writer.WriteUInt32(UnicodeRange2);
                writer.WriteUInt32(UnicodeRange3);
                writer.WriteUInt32(UnicodeRange4);
                writer.WriteUInt32(VendorID);
                writer.WriteUInt16((ushort)SelectionFlags);
                writer.WriteUInt16(FirstCharIndex);
                writer.WriteUInt16(LastCharIndex);
                writer.WriteInt16(TypoAscender);
                writer.WriteInt16(TypoDescender);
                writer.WriteInt16(TypoLineGap);
                writer.WriteUInt16(WinAscent);
                writer.WriteUInt16(WinDescent);
                if (Version > 0)
                {
                    writer.WriteUInt32(CodePageRange1);
                    writer.WriteUInt32(CodePageRange2);
                    if (Version > 1)
                    {
                        writer.WriteInt16(XHeight);
                        writer.WriteInt16(CapHeight);
                        writer.WriteUInt16(DefaultChar);
                        writer.WriteUInt16(BreakChar);
                        writer.WriteUInt16(MaxContext);
                    }
                    if (Version > 4)
                    {
                        writer.WriteUInt16(LowerOpticalPointSize);
                        writer.WriteUInt16(UpperOpticalPointSize);
                    }
                }

                SetData(stream.ToArray());
            }
            return base.GetTable();
        }

    }
}
