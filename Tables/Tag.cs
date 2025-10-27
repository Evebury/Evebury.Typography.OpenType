namespace Evebury.Typography.OpenType.Tables
{
    /// <summary>
    /// Table tag
    /// </summary>
    public enum Tag : uint
    {
        /// <summary>
        /// head — Font Header Table
        /// </summary>
        Head = 0x68656164,
        /// <summary>
        /// cmap — Character to Glyph Index Mapping Table
        /// </summary>
        Cmap = 0x636d6170,
        /// <summary>
        /// loca — Index to Location
        /// </summary>
        Loca = 0x6c6f6361,
        /// <summary>
        /// name — Naming Table
        /// </summary>
        Name = 0x6e616d65,
        /// <summary>
        /// cvt — Control Value Table
        /// </summary>
        Cvt = 0x63767420,
        /// <summary>
        /// fpgm — Font Program
        /// </summary>
        Fpgm = 0x6670676d,
        /// <summary>
        /// prep — Control Value Program
        /// </summary>
        Prep = 0x70726570,
        /// <summary>
        /// hhea — Horizontal Header Table
        /// </summary>
        Hhea = 0x68686561,
        /// <summary>
        /// hmtx — Horizontal Metrics Table
        /// </summary>
        Hmtx = 0x686d7478,
        /// <summary>
        /// maxp — Maximum Profile
        /// </summary>
        Maxp = 0x6d617870,
        /// <summary>
        /// OS/2 — OS/2 and Windows Metrics Table
        /// </summary>
        OS2 = 0x4f532f32,
        /// <summary>
        /// glyf — Glyph Data
        /// </summary>
        Glyf = 0x676c7966,
        /// <summary>
        /// post — PostScript Table
        /// </summary>
        Post = 0x706f7374

    }
}
