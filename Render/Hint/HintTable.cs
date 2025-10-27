namespace Evebury.Typography.OpenType.Render.Hint
{
    /// <summary>
    /// table to store all values needed for hinting in memory
    /// </summary>
    internal class HintTable
    {
        public short[] CvtTable { get; set; }
        public byte[] FpgmTable { get; set; }
        public byte[] PrepTable { get; set; }
        public int MaxStackElements { get; set; } 
        public int MaxStorage { get; set; }
        public int NumberOfFunctionDefs { get; set; }
        public int NumberOfInstructionDefs { get; set; }
        public int MaxTwilightPoints { get; set; } 
    }
}
