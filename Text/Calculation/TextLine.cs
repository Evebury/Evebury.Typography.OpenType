using Evebury.Typography.OpenType.Metrics;
using Evebury.Typography.OpenType.Numerics;
using System.Collections.Generic;

namespace Evebury.Typography.OpenType.Text.Calculation
{
    internal class TextLine(float x, float y)
    {
        private float _x = x;
        private readonly float _y = y;
        private float _descender = 0;
        private float _baseLine = 0;
        private float _pointSize = 0;
        private float _height = 0;
        private float _width = 0;
        private readonly List<TextPart> _texts = [];
        private bool _lastLineOffset = false;
        private bool _firstLineOffset = false;
        private float _firstLineYOffset = 0f;


        public float YOffset { get; private set; } = 0f;

        /// <summary>
        /// Total advance width (use this to be InDesign compliant instead of justifyng with with first leftseidebearing and last rightsidebearing)
        /// </summary>
        public float Width => _width;

        /// <summary>
        /// Line height including leading set to the line pointsize * range.leading
        /// </summary>
        public float Height => _height;

        public void Add(TextStyleRange range, TextMetrics metrics) 
        {
            range.PointSize = metrics.PointSize;

            float xOffset = metrics.XOffset;

            if (metrics.YOffset > 0f) 
            {
                _firstLineOffset = true;
            }

            if (metrics.YOffset < 0f || metrics.UnderLine != null) 
            {
                _lastLineOffset = true;
            }

            _texts.Add(new TextPart(new Vector(_x + xOffset, _y - metrics.YOffset), range, metrics));

            _width += metrics.Width + xOffset;
            _x += metrics.Width + xOffset;

            if (metrics.PointSize > _pointSize) 
            {
                _pointSize = metrics.PointSize;
                _height = _pointSize * range.Leading;
            }

            if (metrics.BaseLine > _baseLine)
            {
                _baseLine = metrics.BaseLine;
            }

            if (metrics.Descender < _descender)
            {
                _descender = metrics.Descender;
            }
        }

        /// <summary>
        /// Align only the first line to top left anchor (fonts are aligned to bottom left)
        /// Only set the first line all others will automatically align to the baseline and shift down
        /// any inline baseline shifts are set but ignored for the line height
        /// </summary>
        /// <returns>offset in points to the largest baseline</returns>
        public float AlignFirstLine() 
        {

            if (_firstLineOffset) // there is a baselineshift that might affect the top offset
            {
                for (int i = 0; i < _texts.Count; i++)
                {
                    TextPart part = _texts[i];
                    TextMetrics metrics = part.Metrics;
                    if (metrics.YOffset > 0f)
                    {
                        float baseLine = metrics.BaseLine + metrics.YOffset;
                        float baseLineShift = baseLine - _baseLine;
                        if (_firstLineYOffset < baseLineShift) _firstLineYOffset = baseLineShift;
                    }
                }

                YOffset = -1 * _firstLineYOffset;
            }

            //add any Y offset to the first line height
            _height += _firstLineYOffset;

            float yOffset = _baseLine + _firstLineYOffset;

            for (int i = 0; i < _texts.Count; i++)
            {
                TextPart part = _texts[i];
                part.SetOffset(new Vector(0, yOffset));
            }

            return yOffset;
        }

        /// <summary>
        /// Get the height without leading
        /// </summary>
        public float GetLastLineHeight(int lineCount) 
        {
            float offset = 0f;
            if (lineCount == 0)
            {
                offset = _firstLineYOffset;
            }
            
            if (!_lastLineOffset) 
            {
                return _baseLine - _descender + offset;
            }

            float height = 0f;
            for (int i = 0; i < _texts.Count; ++i)
            {
                TextPart part = _texts[i];
                float ph = GetLineHeight(part);
                if(ph > height) height = ph;
            }
            return height + offset;
        }

        private float GetLineHeight(TextPart part) 
        {
            TextMetrics metrics = part.Metrics;

            float underLine = 0f;
            if (metrics.UnderLine != null)
            {
                underLine = -1 * metrics.UnderLine.YOffset + metrics.UnderLine.Thickness;
            }

            float height = metrics.Height;

            if (metrics.YOffset < 0f) 
            {
                float baseLine = metrics.BaseLine + metrics.YOffset;
                float baseLineShift = _baseLine - baseLine;
                height += baseLineShift;
            }
            return height + underLine;
        }

        public TextAnchor[] GetTextAnchors()
        {
            TextAnchor[] texts = new TextAnchor[_texts.Count];
            for (int i = 0; i < _texts.Count; i++)
            {
                TextPart part = _texts[i];
                texts[i] = part.Text;
            }
            return texts;
        }

        /// <summary>
        /// Aligns this textline within the bounding box
        /// </summary>
        public void Align(Rectangle boundingBox, Align align, float offsetY)
        {
            Rectangle bounds = new(_x, _y, _width, _height);
            Vector offset = boundingBox.GetOffsets(align, bounds.Width, bounds.Height);
            float offsetX = offset.X;
            if (offset.X < 0f) offsetX = 0f; // can never align out of bounds
            if (offsetX != 0f || offsetY != 0f)
            {
                for (int i = 0; i < _texts.Count; i++)
                {
                    TextPart part = _texts[i];
                    part.SetOffset(new Vector(offsetX, offsetY));
                }
            }
        }
    }
}
