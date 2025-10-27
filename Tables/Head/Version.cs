namespace Evebury.Typography.OpenType.Tables.Head
{
    /// <summary>
    /// Version
    /// </summary>
    public struct Version
    {
        /// <summary>
        /// Major version number
        /// </summary>
        public int Major { get; private set; }

        /// <summary>
        /// Minor version number
        /// </summary>
        public int Minor { get; private set; }

        /// <summary>
        /// String as $"{Major}.{Minor}"
        /// </summary>
        public readonly string String => $"{Major}.{Minor}";

        /// <summary>
        /// Object.ToString()
        /// </summary>
        /// <returns>String</returns>
        public override readonly string ToString()
        {
            return String;
        }

        internal Version(int major, int minor)
        {
            Major = major;
            Minor = minor;
        }
    }
}
