using System;

namespace Evebury.Typography.OpenType.Exceptions
{
    /// <summary>
    /// Glyph not found exception throw when use default char = false
    /// </summary>
    /// <param name="font"></param>
    /// <param name="char"></param>
    public class GlyphNotFoundException(string font, int @char) : Exception($"Font {font} does not contain a glyph for character '{(char)@char}' ({@char}).")
    {
        /// <summary>
        /// Font name
        /// </summary>
        public string Font { get; set; } = font;

        /// <summary>
        /// Char for which no glyph is found
        /// </summary>
        public string Char { get; set; } = ((char)@char).ToString();
    }
}
