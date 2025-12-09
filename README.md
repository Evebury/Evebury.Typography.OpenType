# Evebury.Typography.OpenType

A comprehensive .NET library for reading and manipulating OpenType fonts. This library provides advanced typography capabilities including font metrics calculation, text layout, and glyph rendering for PDF embedding and image rendering applications.

## 🚀 Features

- **OpenType Font Reading**: Complete support for OpenType and TrueType font formats
- **Font Metrics Calculation**: Precise text and glyph metrics for layout calculations
- **Multiple Font Types**: Specialized font classes for different use cases
- **Text Layout Engine**: Advanced text frame calculation with overflow handling
- **Glyph Rendering**: Support for raster and vector glyph rendering
- **PDF Integration**: Optimized font embedding for PDF documents
- **Script Support**: SuperScript and SubScript text styling
- **Unicode Support**: Full Unicode character mapping via CMAP tables

## 📦 Installation

```bash
dotnet add package Evebury.Typography.OpenType
```

## 🎯 Quick Start

```csharp
using Evebury.Typography.OpenType;
using Evebury.Typography.OpenType.Fonts.Info;
using Evebury.Typography.OpenType.Text;

// Load a font
var font = new Font();
font.Load(fontBytes);

// Create text style
var textStyle = new TextStyle(12.0f); // 12pt font size

// Get text metrics
var metrics = font.GetTextMetrics("Hello World", textStyle);
Console.WriteLine($"Width: {metrics.Width}pt, Height: {metrics.Height}pt");

// Get individual glyph metrics
var glyphMetrics = font.GetGlyphMetrics('A', 12.0f);
```

## 📊 Version Compatibility Table

| Library Version | .NET Target | OpenType Spec | TrueType Support | CFF Support | Status |
|-----------------|-------------|---------------|------------------|-------------|---------|
| 1.0.x           | .NET 10.0    | 1.9           | ✅ Full          | ⚠️ Limited  | Current |

### Supported OpenType Tables

| Table | Description | Support Level | Notes |
|-------|-------------|---------------|-------|
| `head` | Font Header | ✅ Complete | Font metrics, version info |
| `hhea` | Horizontal Header | ✅ Complete | Line metrics |
| `hmtx` | Horizontal Metrics | ✅ Complete | Glyph advance widths |
| `maxp` | Maximum Profile | ✅ Complete | Font limits |
| `cmap` | Character Mapping | ✅ Complete | Unicode support |
| `name` | Naming | ✅ Complete | Font names and metadata |
| `OS/2` | OS/2 and Windows | ✅ Complete | Font selection, metrics |
| `post` | PostScript | ✅ Complete | PostScript compatibility |
| `glyf` | Glyph Data | ✅ Complete | TrueType glyph outlines |
| `loca` | Index to Location | ✅ Complete | Glyph location table |
| `fpgm` | Font Program | ✅ Complete | TrueType instructions |
| `prep` | Control Value Program | ✅ Complete | TrueType hinting |
| `cvt ` | Control Value | ✅ Complete | TrueType control values |

## 🏗️ Architecture

### Core Components

- **`Font`** - Abstract base class for all font implementations
- **`FontMetrics`** - Comprehensive font-level metrics
- **`TextMetrics`** - Text-specific measurement data
- **`GlyphMetrics`** - Individual glyph measurements

## 🎨 Text Styling Features

### Supported Text Styles
- **Font Size**: 0.1pt to 100pt range
- **Script Types**: Normal, SuperScript, SubScript
- **Decorations**: Underline, StrikeOut
- **Alignment**: Left, Center, Right, Justified
- **Overflow**: Auto, Size, Point Size, None

### Text Frame Layout
```csharp
var boundingBox = new Rectangle(0, 0, 400, 200);
var textRanges = new List<TextStyleRange>
{
    new TextStyleRange("Hello ", font, new TextStyle(12.0f)),
    new TextStyleRange("World", font, new TextStyle(14.0f) { ScriptType = ScriptType.SuperScript })
};

var textFrame = Font.GetTextFrame(boundingBox, textRanges);
foreach (var line in textFrame.Lines)
{
    Console.WriteLine($"Line: {line.Text}, Width: {line.Width}");
}
```

## 🔧 Advanced Usage

### Custom Font Loading
```csharp
public class MyCustomFont : Font
{
    protected override void Load(Dictionary<Tag, FontTable> defaultTables, List<Table> tables)
    {
        // Handle custom tables or processing
        base.Load(defaultTables, tables);
    }
}
```

### Glyph-Level Operations
```csharp
// Check if character exists in font
try 
{
    var glyph = font.GetGlyphForChar('€');
    Console.WriteLine($"Euro symbol supported: advance={glyph.AdvanceWidth}");
}
catch (GlyphNotFoundException ex)
{
    Console.WriteLine($"Character not supported: {ex.Message}");
}
```

## 📋 Requirements

- **.NET 9.0** or later
- **Memory**: Varies by font size (typically 1-10MB per font)
- **Dependencies**: None (pure .NET implementation)

## 🐛 Error Handling

The library provides specific exceptions for common scenarios:

- `GlyphNotFoundException`: Character not found in font
- `ArgumentOutOfRangeException`: Invalid point sizes or parameters
- `NotSupportedException`: Unsupported font formats (CFF)

## 📚 Documentation

### Font Metrics Reference
- **UnitsPerEm**: Font design units (typically 1000 or 2048)
- **Ascender**: Maximum height above baseline
- **Descender**: Maximum depth below baseline  
- **LineGap**: Additional spacing between lines

### Coordinate System
All measurements use the font's native coordinate system and are scaled by:
```
scale = pointSize / unitsPerEm
```

## 📄 License

This project is licensed under the MIT License - see below for details:

```
MIT License

Copyright (c) 2025 Evebury

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

*This library implements the OpenType specification version 1.9 with focus on practical typography applications.*

