using Evebury.Typography.OpenType.Binary;
using Evebury.Typography.OpenType.Tables.Name;
using System.Collections.Generic;

namespace Evebury.Typography.OpenType.Tables
{
    //https://learn.microsoft.com/en-us/typography/opentype/spec/name

    /// <summary>
    /// name — Naming Table
    /// </summary>
    /// <param name="table"></param>
    public sealed class NameTable(Table table) : FontTable(table)
    {
        /// <summary>
        /// Copyright notice.
        /// </summary>
        public string CopyRightNotice { get; private set; }

        /// <summary>
        /// Font Family name. The Font Family name is used in combination with Font Subfamily name (name ID 2), and should be shared among at most four fonts that differ only in weight or style (italic/oblique)
        /// </summary>
        public string FontFamilyName { get; private set; }

        /// <summary>
        /// Font Subfamily name. The Font Subfamily is used in combination with Font Family name (name ID 1), and distinguishes the fonts in a group with the same Font Family name. This should be used for weight and style (italic/oblique) variants only
        /// </summary>
        public string FontSubFamilyName { get; private set; }

        /// <summary>
        /// Unique font identifier.
        /// </summary>
        public string UniqueFontIdentifier { get; private set; }

        /// <summary>
        /// Full font name that reflects all family and relevant subfamily descriptors. The full font name is generally a combination of name IDs 1 and 2, or of name IDs 16 and 17, or a similar human-readable variant.
        /// </summary>
        public string FullFontName { get; private set; }

        /// <summary>
        /// Version string. Should begin with the pattern “Version [number].[number]” (upper case, lower case, or mixed, with a space between “Version” and the number).
        /// </summary>
        public string Version { get; private set; }

        /// <summary>
        /// PostScript name for the font. Name ID 6 specifies a string which is used to invoke a PostScript language font that corresponds to this OpenType font. When translated to ASCII, the name string must be no longer than 63 characters and restricted to the printable ASCII subset, codes 33 to 126, except for the 10 characters '[', ']', '(', ')', '{', '}', '&lt;', '&gt;', '/', '%'.
        /// </summary>
        public string PostScriptName { get; private set; }

        /// <summary>
        /// Trademark. This is used to save any trademark notice/information for this font. Such information should be based on legal advice. This is distinctly separate from the copyright.
        /// </summary>
        public string TradeMark { get; private set; }

        /// <summary>
        /// Manufacturer Name.
        /// </summary>
        public string Manufacturer { get; private set; }

        /// <summary>
        /// Designer. Name of the designer of the typeface.
        /// </summary>
        public string Designer { get; private set; }

        /// <summary>
        /// Description. Description of the typeface. Can contain revision information, usage recommendations, history, features, etc.
        /// </summary>
        public string Description { get; private set; }

        /// <summary>
        /// URL of Vendor. URL of font vendor (with protocol, e.g., http://, ftp://). If a unique serial number is embedded in the URL, it can be used to register the font.
        /// </summary>
        public string VendorURL { get; private set; }

        /// <summary>
        /// URL of Designer. URL of typeface designer (with protocol, e.g., http://, ftp://).
        /// </summary>
        public string DesignerURL { get; private set; }

        /// <summary>
        /// License Description. Description of the license or licenses under which the font is provided. This could be a reference to a named license agreement (e.g., a common open source licenses), identification of a software-use license under which a font is bundled, information about where to locate an external license (see also name ID 14), a summary of permitted uses, or the full legal text of a license agreement. It is prudent to seek legal advice on the content of this name ID to avoid possible conflict of interpretation between it and the license(s).
        /// </summary>
        public string LicenseDescription { get; private set; }

        /// <summary>
        /// License Info URL. URL where additional licensing information can be found.
        /// </summary>
        public string LicenseInfoURL { get; private set; }

        /// <summary>
        /// Typographic Family name. The typographic family grouping doesn’t impose any constraints on the number of faces within it, in contrast with the 4-style family grouping (ID 1), which is present both for historical reasons and to express style linking groups. If name ID 16 is absent, then name ID 1 is considered to be the typographic family name. (In earlier versions of the specification, name ID 16 was known as “Preferred Family”.)
        /// </summary>
        public string TypographicFamilyName { get; private set; }

        /// <summary>
        /// Typographic Subfamily name. This allows font designers to specify a subfamily name within the typographic family grouping. This string must be unique within a particular typographic family. If it is absent, then name ID 2 is considered to be the typographic subfamily name. (In earlier versions of the specification, name ID 17 was known as “Preferred Subfamily”.)
        /// </summary>
        public string TypographicSubFamilyName { get; private set; }

        /// <summary>
        /// Compatible Full (Macintosh only). On the Macintosh, the menu name is constructed using the FOND resource. This usually matches the Full Name. If you want the name of the font to appear differently than the Full Name, you can insert the Compatible Full Name in ID 18.
        /// </summary>
        public string CompatibleFullName { get; private set; }

        /// <summary>
        /// Sample text. This can be the font name, or any other text that the designer thinks is the best sample to display the font in.
        /// </summary>
        public string SampleText { get; private set; }

        /// <summary>
        /// PostScript CID findfont name. Its presence in a font means that the nameID 6 holds a PostScript font name that is meant to be used with the “composefont” invocation in order to invoke the font in a PostScript interpreter. See the definition of name ID 6.
        /// </summary>
        public string PostScriptCIDName { get; private set; }

        /// <summary>
        /// WWS Family Name. Used to provide a WWS-conformant family name in case the entries for IDs 16 and 17 do not conform to the WWS model. (That is, in case the entry for ID 17 includes qualifiers for some attribute other than weight, width or slope.) If bit 8 of the OS/2 fsSelection field is set, a WWS Family Name entry should not be needed and should not be included. Conversely, if an entry for this ID is included, bit 8 should not be set. (See OS/2.fsSelection field for details.) Examples of name ID 21: “Minion Pro Caption” and “Minion Pro Display”. (Name ID 16 would be “Minion Pro” for these examples.)
        /// </summary>
        public string WWSFamilyName { get; private set; }

        /// <summary>
        /// WWS Subfamily Name. Used in conjunction with ID 21, this ID provides a WWS-conformant subfamily name (reflecting only weight, width and slope attributes) in case the entries for IDs 16 and 17 do not conform to the WWS model. As in the case of ID 21, use of this ID should correlate inversely with bit 8 of the OS/2 fsSelection field being set. Examples of name ID 22: “Semibold Italic”, “Bold Condensed”. (Name ID 17 could be “Semibold Italic Caption”, or “Bold Condensed Display”, for example.)
        /// </summary>
        public string WWSSubFamilyName { get; private set; }

        /// <summary>
        /// Light Background Palette. This ID, if used in the CPAL table’s Palette Labels Array, specifies that the corresponding color palette in the CPAL table is appropriate to use with the font when displaying it on a light background such as white. Strings for this ID are for use as user interface strings associated with this palette.
        /// </summary>
        public string LightBackgroundPalette { get; private set; }

        /// <summary>
        /// Dark Background Palette. This ID, if used in the CPAL table’s Palette Labels Array, specifies that the corresponding color palette in the CPAL table is appropriate to use with the font when displaying it on a dark background such as black. Strings for this ID are for use as user interface strings associated with this palette.
        /// </summary>
        public string DarkBackgroundPalette { get; private set; }

        /// <summary>
        /// Variations PostScript Name Prefix. If present in a variable font, it may be used as the family prefix in the PostScript Name Generation for Variation Fonts algorithm. The character set is restricted to ASCII-range uppercase Latin letters, lowercase Latin letters, and digits. All name strings for name ID 25 within a font, when converted to ASCII, must be identical.
        /// </summary>
        public string VariationsPostScriptNamePrefix { get; private set; }

        internal void ReadInitialData()
        {
            BigEndianByteReader reader = GetBigEndianByteReader();
            ReadData(reader);
        }

        /// <inheritdoc/>
        protected override void ReadData(BigEndianByteReader reader)
        {
            //skip table version in first two bytes
            reader.Position = 2;
            ushort count = reader.ReadUInt16();
            ushort storageOffset = reader.ReadUInt16();

            Dictionary<ushort, NameRecord> records = [];
            for (int i = 0; i < count; i++)
            {
                NameRecord record = new();
                record.Read(reader, storageOffset);

                //skip all translations, different platforms and take only 1 record per nameID
                records.TryAdd(record.NameID, record);
            }


            //https://learn.microsoft.com/en-us/typography/opentype/spec/name#name-ids
            foreach (ushort nameID in records.Keys)
            {
                string value = records[nameID].String;

                switch (nameID)
                {
                    case 0: CopyRightNotice = value; break;
                    case 1: FontFamilyName = value; break;
                    case 2: FontSubFamilyName = value; break;
                    case 3: UniqueFontIdentifier = value; break;
                    case 4: FullFontName = value; break;
                    case 5: Version = value; break;
                    case 6: PostScriptName = value; break;
                    case 7: TradeMark = value; break;
                    case 8: Manufacturer = value; break;
                    case 9: Designer = value; break;
                    case 10: Description = value; break;
                    case 11: VendorURL = value; break;
                    case 12: DesignerURL = value; break;
                    case 13: LicenseDescription = value; break;
                    case 14: LicenseInfoURL = value; break;
                    case 15: break; //reserved
                    case 16: TypographicFamilyName = value; break;
                    case 17: TypographicSubFamilyName = value; break;
                    case 18: CompatibleFullName = value; break;
                    case 19: SampleText = value; break;
                    case 20: PostScriptCIDName = value; break;
                    case 21: WWSFamilyName = value; break;
                    case 22: WWSSubFamilyName = value; break;
                    case 23: LightBackgroundPalette = value; break;
                    case 24: DarkBackgroundPalette = value; break;
                    case 25: VariationsPostScriptNamePrefix = value; break;


                }
            }
        }
    }
}
