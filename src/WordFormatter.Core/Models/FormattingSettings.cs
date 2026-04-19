using Newtonsoft.Json;

namespace WordFormatter.Core.Models
{
    /// <summary>
    /// الموديل الرئيسي لكل إعدادات التنسيق
    /// </summary>
    public class FormattingSettings
    {
        public string ProfileName { get; set; } = "Default";
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // ── إعدادات النص العام ──────────────────────────────
        public ParagraphSettings ArabicParagraph { get; set; } = new()
        {
            FontName = "Traditional Arabic",
            FontSize = 14,
            TextDirection = TextDirection.RTL,
            Alignment = TextAlignment.Justify,
            LineSpacing = 1.5,
            SpaceBefore = 6,
            SpaceAfter = 6,
            FirstLineIndent = 0
        };

        public ParagraphSettings EnglishParagraph { get; set; } = new()
        {
            FontName = "Times New Roman",
            FontSize = 12,
            TextDirection = TextDirection.LTR,
            Alignment = TextAlignment.Justify,
            LineSpacing = 1.5,
            SpaceBefore = 6,
            SpaceAfter = 6,
            FirstLineIndent = 0
        };

        // ── إعدادات العناوين ────────────────────────────────
        public HeadingSettings Heading1 { get; set; } = new()
        {
            ArabicFontName = "Traditional Arabic",
            EnglishFontName = "Arial",
            FontSize = 18,
            Bold = true,
            Italic = false,
            Color = "1F3864",
            Alignment = TextAlignment.Center,
            SpaceBefore = 12,
            SpaceAfter = 8
        };

        public HeadingSettings Heading2 { get; set; } = new()
        {
            ArabicFontName = "Traditional Arabic",
            EnglishFontName = "Arial",
            FontSize = 16,
            Bold = true,
            Italic = false,
            Color = "2E75B6",
            Alignment = TextAlignment.Right,
            SpaceBefore = 10,
            SpaceAfter = 6
        };

        public HeadingSettings Heading3 { get; set; } = new()
        {
            ArabicFontName = "Traditional Arabic",
            EnglishFontName = "Arial",
            FontSize = 14,
            Bold = true,
            Italic = false,
            Color = "2E75B6",
            Alignment = TextAlignment.Right,
            SpaceBefore = 8,
            SpaceAfter = 4
        };

        // ── إعدادات الجداول ─────────────────────────────────
        public TableSettings Table { get; set; } = new()
        {
            BodyFontName = "Arial",
            BodyFontSize = 11,
            HeaderFontName = "Arial",
            HeaderFontSize = 12,
            HeaderBold = true,
            HeaderBackgroundColor = "2E75B6",
            HeaderTextColor = "FFFFFF",
            BodyTextColor = "000000",
            TextAlignment = TextAlignment.Center,
            TableAlignment = TableAlignment.Center,
            SpaceBefore = 6,
            SpaceAfter = 6,
            ShowBorders = true,
            BorderColor = "BFBFBF",
            AlternateRowColor = "EBF3FB"
        };

        // ── إعدادات إضافية ──────────────────────────────────
        public AdvancedSettings Advanced { get; set; } = new();
    }

    public class ParagraphSettings
    {
        public string FontName { get; set; } = "Traditional Arabic";
        public double FontSize { get; set; } = 14;
        public string Color { get; set; } = "000000";
        public bool Bold { get; set; } = false;
        public bool Italic { get; set; } = false;
        public bool Underline { get; set; } = false;
        public TextAlignment Alignment { get; set; } = TextAlignment.Justify;
        public double LineSpacing { get; set; } = 1.5;
        public double SpaceBefore { get; set; } = 6;
        public double SpaceAfter { get; set; } = 6;
        public double FirstLineIndent { get; set; } = 0;
        public TextDirection TextDirection { get; set; } = TextDirection.RTL;
    }

    public class HeadingSettings
    {
        public string ArabicFontName { get; set; } = "Traditional Arabic";
        public string EnglishFontName { get; set; } = "Arial";
        public double FontSize { get; set; } = 16;
        public bool Bold { get; set; } = true;
        public bool Italic { get; set; } = false;
        public bool Underline { get; set; } = false;
        public string Color { get; set; } = "000000";
        public TextAlignment Alignment { get; set; } = TextAlignment.Right;
        public double SpaceBefore { get; set; } = 10;
        public double SpaceAfter { get; set; } = 6;
    }

    public class TableSettings
    {
        public string BodyFontName { get; set; } = "Arial";
        public double BodyFontSize { get; set; } = 11;
        public string BodyTextColor { get; set; } = "000000";
        public string HeaderFontName { get; set; } = "Arial";
        public double HeaderFontSize { get; set; } = 12;
        public bool HeaderBold { get; set; } = true;
        public string HeaderBackgroundColor { get; set; } = "2E75B6";
        public string HeaderTextColor { get; set; } = "FFFFFF";
        public TextAlignment TextAlignment { get; set; } = TextAlignment.Center;
        public TableAlignment TableAlignment { get; set; } = TableAlignment.Center;
        public double SpaceBefore { get; set; } = 6;
        public double SpaceAfter { get; set; } = 6;
        public bool ShowBorders { get; set; } = true;
        public string BorderColor { get; set; } = "BFBFBF";
        public string AlternateRowColor { get; set; } = "EBF3FB";
        public bool UseAlternateRowColor { get; set; } = true;
    }

    public class AdvancedSettings
    {
        public bool RemoveExtraSpaces { get; set; } = true;
        public bool FixArabicPunctuation { get; set; } = true;
        public bool UnifyParagraphStyle { get; set; } = true;
        public bool FixMixedTextDirection { get; set; } = true;
        public bool RemoveEmptyParagraphs { get; set; } = false;
        public bool FixQuotationMarks { get; set; } = true;
        public double ArabicDetectionThreshold { get; set; } = 0.3;
    }

    public enum TextDirection { RTL, LTR, Auto }
    public enum TextAlignment { Right, Left, Center, Justify }
    public enum TableAlignment { Right, Left, Center }
}
