using Evebury.Typography.OpenType.Metrics;
using Evebury.Typography.OpenType.Numerics;
using System.Collections.Generic;
using System.Text;

namespace Evebury.Typography.OpenType.Text.Calculation
{
    internal class LineCalculator(Rectangle textFrame, TextFrameOptions options)
    {
        private float _width;
        private float _height;
        private float _yOffset;

        private readonly TextFrameOptions _options = options;
        private readonly Rectangle _textFrame = textFrame;

        public TextFrame Calculate(List<TextStyleRange> textStyleRanges)
        {
            List<TextStyleRange> ranges = SetLineBreaks(textStyleRanges);
            List<TextLine> textLines = CalculateTextLines(ranges);
            Rectangle boundingBox = GetBoundingBox();
            TextAnchor[] textAnchors = GetAlignedTextAnchors(boundingBox, textLines);
            return new TextFrame(boundingBox, textAnchors, _yOffset);
        }

        private Rectangle GetBoundingBox() 
        {
            Rectangle rectangle = new(_textFrame.X, _textFrame.Y, _textFrame.Width, _textFrame.Height);
            switch (_options.OverFlowMode)
            {
                case OverFlowMode.Auto:
                    {
                        rectangle = new(_textFrame.X, _textFrame.Y, _textFrame.Width, _height);
                        break;
                    }
                case OverFlowMode.Size:
                    {
                        rectangle = new(_textFrame.X, _textFrame.Y, _width, _height);
                        break;
                    }
            }
            return rectangle;
        }

        private TextAnchor[] GetAlignedTextAnchors(Rectangle boundingBox, List<TextLine> textLines) 
        {
            //already left aligned
            bool alignText = _options.Align != Align.Left;
            float yOffset = 0f;
            if (alignText)
            {
                yOffset = boundingBox.GetOffsets(_options.Align, _width, _height).Y;
                //can never align out of bounds
                if (yOffset < 0f) yOffset = 0f;
            }

            List<TextAnchor> anchors = [];
            for (int i = 0; i < textLines.Count; i++)
            {
                TextLine line = textLines[i];

                if (alignText)
                {
                    line.Align(boundingBox, _options.Align, yOffset);
                }

                anchors.AddRange(line.GetTextAnchors());
            }

            return [.. anchors];
        }

        private List<TextLine> CalculateTextLines(List<TextStyleRange> ranges)
        {
            List<TextLine> lines = GetTextLines(ranges);
            if (_options.OverFlowMode == OverFlowMode.PointSize)
            {
                bool overFlows = _width > _textFrame.Width || _height > _textFrame.Height;

                while (overFlows)
                {
                    foreach (TextStyleRange range in ranges)
                    {
                        range.PointSize -= 0.1f;
                        if (range.PointSize < 2)
                        {
                            overFlows = false;
                            break;
                        }
                    }

                    if (overFlows)
                    {
                        lines = GetTextLines(ranges);
                        overFlows = _width > _textFrame.Width || _height > _textFrame.Height;
                    }

                }
            }
            return lines;
        }

        private List<TextLine> GetTextLines(List<TextStyleRange> textStyleRanges)
        {

            _width = 0;
            _height = 0;
            _yOffset = 0;

            float y = _textFrame.Y;
            float x = _textFrame.X;
            TextLine line = null;
            List<TextLine> lines = [];
            int count = textStyleRanges.Count;

            //clone list for it is mutable in this method
            List<TextStyleRange> ranges = Clone(textStyleRanges, count);
           
            for (int i = 0; i < count; i++)
            {
                TextStyleRange range = ranges[i];

                if (range.Text == Character.CARRIAGE_RETURN)
                {
                    if (line != null)
                    {
                        float totalYOffset = 0f;
                        if (lines.Count == 0)
                        {
                           totalYOffset = line.AlignFirstLine();
                           _yOffset = line.YOffset;
                        }
                        lines.Add(line);
                        _height += line.Height;
                        y += totalYOffset + line.Height;
                        if (line.Width > _width) _width = line.Width;

                        line = null;
                    }
                    else //text starts with an enter no line so shift y
                    {
                        float height = range.PointSize * range.Leading;
                        _height += height;
                        y += height;
                    }
                    continue;
                }

                line ??= new(x, y);

                TextMetrics metrics = range.Font.GetTextMetrics(range.Text, range);
                float lineWidth = line.Width;

                if (lineWidth + metrics.Width > _textFrame.Width)
                {
                    StringBuilder sb = new();
                    string text = range.Text;
                    char[] chars = text.ToCharArray();
                    int length = chars.Length;
                    string rangeText = null;

                    for (int index = 0; index < length; index++)
                    {
                        char @char = chars[index];
                        if (Character.IsSpace(@char, out int space))
                        {
                            if (index == 0)
                            {
                                sb.Append((char)space);
                                continue;
                            }

                            range.Text = sb.ToString();
                            TextMetrics rangeMetrics = range.Font.GetTextMetrics(range.Text, range);

                            if (lineWidth + rangeMetrics.Width > _textFrame.Width)
                            {
                                break;
                            }
                            else
                            {
                                metrics = rangeMetrics;
                                rangeText = range.Text;
                                sb.Append((char)space);
                            }

                        }
                        else
                        {
                            sb.Append(@char);
                        }
                    }

                    if (rangeText == null)
                    {
                        if (lineWidth > 0)
                        {
                            //add new line and try again for empty new line only if line already has text
                            TextStyleRange newRange = range.Clone();
                            newRange.Text = text;
                            ranges.Insert(i + 1, newRange);
                            count++;

                            range.Text = Character.CARRIAGE_RETURN;
                            i--;
                            continue;

                        }
                        else
                        {
                            // text did not fit anyway so output and let overflow
                            range.Text = text;
                        }
                    }
                    else
                    {
                        range.Text = rangeText;

                        string remainingText = text[rangeText.Length..];
                        //trim all starting spaces this will start on a new line
                        chars = remainingText.ToCharArray();
                        int index = 0;
                        while (index < chars.Length)
                        {
                            if (Character.IsSpace(chars[index], out _))
                            {
                                index++;
                            }
                            else break;
                        }

                        if (index > 0) remainingText = remainingText[index..];

                        if (remainingText.Length > 0)
                        {
                            TextStyleRange breakRange = range.Clone();
                            breakRange.Text = Character.CARRIAGE_RETURN;
                            ranges.Insert(i + 1, breakRange);
                            count++;

                            TextStyleRange newRange = range.Clone();
                            newRange.Text = remainingText;
                            ranges.Insert(i + 2, newRange);
                            count++;
                        }


                    }
                }

                line.Add(range, metrics);
            }


            //handle any unclosed line
            if (line != null)
            {
                if (lines.Count == 0)
                {
                    line.AlignFirstLine();
                    _yOffset = line.YOffset;
                }
                float height = line.GetLastLineHeight(lines.Count);
                _height += height;
                lines.Add(line);
                if (line.Width > _width) _width = line.Width;
            }
            else if (lines.Count > 0)
            {
                //adjust the height for last line without leading
                line = lines[^1];
                float dh = line.Height - line.GetLastLineHeight(lines.Count - 1);
                _height -= dh;
            }


            return lines;
        }

        private static List<TextStyleRange> Clone(List<TextStyleRange> textStyleRanges, int count) 
        {
            List<TextStyleRange> ranges = [];
            for (int i = 0; i < count; i++)
            {
                TextStyleRange range = textStyleRanges[i];
                ranges.Add(range.Clone());
            }
            return ranges;
        }

        private static List<TextStyleRange> SetLineBreaks(List<TextStyleRange> ranges)
        {
            List<TextStyleRange> list = [];
            int count = ranges.Count;
            for (int i = 0; i < count; i++)
            {
                TextStyleRange range = ranges[i];

                if (string.IsNullOrEmpty(range.Text)) continue;

                if (range.Text.Contains(Character.NEW_LINE) || range.Text.Contains(Character.NEW_LINE))
                {
                    if (range.Text.Contains(Character.LINE_FEED))
                    {
                        range.Text = range.Text.Replace(Character.LINE_FEED, Character.CARRIAGE_RETURN);
                    }

                    StringBuilder sb = new();
                    char[] chars = range.Text.ToCharArray();
                    int length = chars.Length;
                    for (int c = 0; c < length; c++)
                    {
                        char @char = chars[c];

                        if (Character.IsBreak(@char))
                        {
                            TextStyleRange tr;
                            string txt = sb.ToString();
                            if (!string.IsNullOrEmpty(txt))
                            {
                                tr = range.Clone();
                                tr.Text = txt;
                                ranges.Add(tr);
                            }

                            sb.Clear();

                            tr = range.Clone();
                            tr.Text = Character.CARRIAGE_RETURN;
                            ranges.Add(tr);
                        }
                        else if (c + 1 == length)
                        {
                            sb.Append(@char);
                            string txt = sb.ToString();
                            if (!string.IsNullOrEmpty(txt))
                            {
                                TextStyleRange tr = range.Clone();
                                tr.Text = txt;
                                ranges.Add(tr);
                            }
                        }
                        else sb.Append(@char);

                    }

                }
                else list.Add(range);

            }
            return list;
        }
    }
}
