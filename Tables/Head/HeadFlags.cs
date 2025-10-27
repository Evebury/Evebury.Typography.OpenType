using System;

namespace Evebury.Typography.OpenType.Tables.Head
{
    //https://learn.microsoft.com/en-us/typography/opentype/spec/head
    /// <summary>
    /// Head flags
    /// </summary>
    [Flags]
    public enum HeadFlags : ushort
    {
        /// <summary>
        /// Baseline for font at y = 0
        /// </summary>
        BaseLineAtY0 = 0x0001,
        /// <summary>
        /// Left sidebearing point at x=0 (relevant only for TrueType rasterizers) — see additional information below regarding variable fonts.
        /// </summary>
        LeftSideBearingPointAtX0 = 0x0002,
        /// <summary>
        ///  Instructions may depend on point size
        /// </summary>
        InstructionsMayDependOnPointSize = 0x0004,
        /// <summary>
        /// Force ppem to integer values for all internal scaler math; may use fractional ppem sizes if this bit is clear. It is strongly recommended that this be set in hinted fonts.
        /// </summary>
        ForcePpemToInteger = 0x0008,
        /// <summary>
        ///  Instructions may alter advance width (the advance widths might not scale linearly).
        /// </summary>
        InstructionsMayAlterAdvanceWidth = 0x0010,
        /// <summary>
        /// This bit is not used in OpenType, and should not be set in order to ensure compatible behavior on all platforms. If set, it may result in different behavior for vertical layout in some platforms. (See Apple’s specification for details regarding behavior in Apple platforms.)
        /// </summary>
        NotUsedInOpenType = 0x07E0,
        /// <summary>
        /// Font data is “lossless” as a result of having been subjected to optimizing transformation and/or compression (such as compression mechanisms defined by ISO/IEC 14496-18, MicroType® Express, WOFF 2.0, or similar) where the original font functionality and features are retained but the binary compatibility between input and output font files is not guaranteed. As a result of the applied transform, the DSIG table may also be invalidated.
        /// </summary>
        FontDataIsLossLess = 0x0800,
        /// <summary>
        /// Font converted (produce compatible metrics).
        /// </summary>
        FontConverted = 0x1000,
        /// <summary>
        /// Font optimized for ClearType®. Note, fonts that rely on embedded bitmaps (EBDT) for rendering should not be considered optimized for ClearType, and therefore should keep this bit cleared.
        /// </summary>
        FontOptimizedForClearType = 0x2000,
        /// <summary>
        /// Last Resort font. If set, indicates that the glyphs encoded in the 'cmap' subtables are simply generic symbolic representations of code point ranges and do not truly represent support for those code points. If unset, indicates that the glyphs encoded in the 'cmap' subtables represent proper support for those code points.
        /// </summary>
        LastResortFont = 0x4000,
        /// <summary>
        /// Reserved set to 0
        /// </summary>
        Reserved = 0x8000,



    }
}
