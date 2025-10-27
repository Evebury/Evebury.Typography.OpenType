namespace Evebury.Typography.OpenType.Text.Calculation
{
    internal static class Character
    {

        public const string LINE_FEED = "\r\n";
        public const string NEW_LINE = "\n";
        public const string CARRIAGE_RETURN = "\r";

        public static bool IsBreak(char @char) 
        {
            //new line or carriage return
            return @char == 13 || @char == 10;
        }

        public static bool IsSpace(int @char, out int space) 
        {
            space = @char;
            switch (@char)
            {
                case 32: //SPACE (U+0020)
                case 160: //NO-BREAK SPACE (U+00A0)
                case 5760: //OGHAM SPACE MARK (U+1680)
                case 8192: //EN QUAD (U+2000)
                case 8193: //EM QUAD(U+2001)
                case 8194: //EN SPACE (U+2002)
                case 8195: //EM SPACE (U+2003)
                case 8196: //THREE-PER-EM SPACE (U+2004)
                case 8197: //FOUR-PER-EM SPACE (U+2005)
                case 8198: //SIX-PER-EM SPACE (U+2006)
                case 8199: //FIGURE SPACE (U+2007)
                case 8200: //PUNCTUATION SPACE (U+2008)
                case 8201: //THIN SPACE (U+2009)
                case 8202: //HAIR SPACE (U+200A)
                case 8239: //NARROW NO-BREAK SPACE (U+202F)
                case 8287: //MEDIUM MATHEMATICAL SPACE (U+205F)
                case 12288: //IDEOGRAPHIC SPACE (U+3000)
                    {
                        //return SPACE (U+0020)
                        space = 32;
                        return true;
                    }
            }
            return false;
        }
    }
}
