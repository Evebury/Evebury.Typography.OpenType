using Evebury.Typography.OpenType.Numerics;

namespace Evebury.Typography.OpenType.Text
{

    /// <summary>
    /// TextFrame
    /// </summary>
    public class TextFrame
    {
        /// <summary>
        /// BoundingBox for this textframe
        /// </summary>
        public Rectangle BoundingBox { get; private set; }

        /// <summary>
        /// Text anchors in this textframe
        /// </summary>
        public TextAnchor[] TextAnchors { get; private set; }

        /// <summary>
        /// Optional first line y offset (if superscript or positive baseline y shift for first line)
        /// </summary>
        public float YOffset { get; private set; }

        internal TextFrame(Rectangle boundingBox, TextAnchor[] textAnchors, float yOffset) 
        {
            BoundingBox = boundingBox;
            TextAnchors = textAnchors;
            YOffset = yOffset;
        }
    }
}
