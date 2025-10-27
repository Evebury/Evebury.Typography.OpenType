using System;

namespace Evebury.Typography.OpenType.Tables.Glyf
{
    //https://learn.microsoft.com/en-us/typography/opentype/spec/glyf
    /// <summary>
    /// Composite Glyph flags
    /// </summary>
    [Flags]
    public enum CompositeGlyphFlags : ushort
    {
        /// <summary>
        /// Bit 0: If this is set, the arguments are 16-bit (uint16 or int16); otherwise, they are bytes (uint8 or int8).
        /// </summary>
        ARG_1_AND_2_ARE_WORDS = 0x0001,
        /// <summary>
        /// Bit 1: If this is set, the arguments are signed xy values; otherwise, they are unsigned point numbers.
        /// </summary>
        ARGS_ARE_XY_VALUES = 0x0002,
        /// <summary>
        /// Bit 2: If set and ARGS_ARE_XY_VALUES is also set, the xy values are rounded to the nearest grid line. Ignored if ARGS_ARE_XY_VALUES is not set.
        /// </summary>
        ROUND_XY_TO_GRID = 0x0004,
        /// <summary>
        /// Bit 3: This indicates that there is a simple scale for the component. Otherwise, scale = 1.0.
        /// </summary>
        WE_HAVE_A_SCALE = 0x0008,
        /// <summary>
        /// Bit 5: Indicates at least one more glyph after this one.
        /// </summary>
        MORE_COMPONENTS = 0x0020,
        /// <summary>
        /// Bit 6: The x direction will use a different scale from the y direction.
        /// </summary>
        WE_HAVE_AN_X_AND_Y_SCALE = 0x0040,
        /// <summary>
        /// Bit 7: There is a 2 by 2 transformation that will be used to scale the component.
        /// </summary>
        WE_HAVE_A_TWO_BY_TWO = 0x0080,
        /// <summary>
        /// Bit 8: Following the last component are instructions for the composite glyph.
        /// </summary>
        INSTRUCTIONS = 0x0100,
        /// <summary>
        /// Bit 9: If set, this forces the aw and lsb (and rsb) for the composite to be equal to those from this component glyph. This works for hinted and unhinted glyphs.
        /// </summary>
        USE_MY_METRICS = 0x0200,
        /// <summary>
        /// Bit 10: If set, the components of the compound glyph overlap. Use of this flag is not required — that is, component glyphs may overlap without having this flag set. When used, it must be set on the flag word for the first component. Some rasterizer implementations may require fonts to use this flag to obtain correct behavior — see additional remarks, above, for the similar OVERLAP_SIMPLE flag used in simple-glyph descriptions.
        /// </summary>
        OVERLAP_COMPOUND = 0x0400,
        /// <summary>
        /// Bit 11: The composite is designed to have the component offset scaled. Ignored if ARGS_ARE_XY_VALUES is not set.
        /// </summary>
        SCALED_COMPONENT_OFFSET = 0x0800,
        /// <summary>
        /// Bit 12: The composite is designed not to have the component offset scaled. Ignored if ARGS_ARE_XY_VALUES is not set.
        /// </summary>
        UNSCALED_COMPONENT_OFFSET = 0x1000,
        /// <summary>
        /// Bits 4, 13, 14 and 15 are reserved: set to 0.
        /// </summary>
        RESERVED = 0xE010,
    }
}
