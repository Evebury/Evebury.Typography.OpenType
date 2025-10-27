using Evebury.Typography.OpenType.Binary;
using System.Text;

namespace Evebury.Typography.OpenType.Tables.Name
{
    internal class NameRecord
    {
        /// <summary>
        /// Platform ID.
        /// </summary>
        public PlatformID PlatformID { get; set; }

        /// <summary>
        /// Platform-specific encoding ID. see https://learn.microsoft.com/en-us/typography/opentype/spec/name#platform-encoding-and-language-ids
        /// </summary>
        public ushort EncodingID { get; set; }

        /// <summary>
        /// Name ID.
        /// </summary>
        public ushort NameID { get; set; }

        /// <summary>
        /// Language ID.
        /// </summary>
        public ushort LanguageID { get; set; }

        /// <summary>
        /// String value
        /// </summary>
        public string String { get; set; }

        public NameRecord() { }


        public void Read(BigEndianByteReader reader, int storageOffset) 
        {
            PlatformID = (PlatformID)reader.ReadUInt16();
            EncodingID = reader.ReadUInt16();
            LanguageID = reader.ReadUInt16();
            NameID = reader.ReadUInt16();
            ushort length = reader.ReadUInt16();
            ushort offset = reader.ReadUInt16();

            int position = reader.Position;
            reader.Position = offset + storageOffset;

            byte[] bytes = reader.ReadBytes(length);
            Encoding encoding = Encoding.UTF8;

            //TODO encoding is platform specific
            if (EncodingID == 1 || EncodingID == 3) 
            {
                encoding = Encoding.BigEndianUnicode;
            }

            String = encoding.GetString(bytes);

            reader.Position = position;
        }

    }
}
