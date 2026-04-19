using DocumentFormat.OpenXml.Wordprocessing;
using WordFormatter.Core.Helpers;
using WordFormatter.Core.Models;

namespace WordFormatter.Core.Services
{
    /// <summary>
    /// خدمة تنسيق العناوين (Heading 1, 2, 3)
    /// </summary>
    public class HeadingFormatter
    {
        private readonly FormattingSettings _settings;

        public HeadingFormatter(FormattingSettings settings)
        {
            _settings = settings;
        }

        /// <summary>
        /// تحديد إذا كانت الفقرة عنواناً وإرجاع مستواه (1,2,3) أو 0 إذا لم تكن
        /// </summary>
        public static int GetHeadingLevel(Paragraph paragraph)
        {
            var styleId = paragraph.ParagraphProperties?
                .ParagraphStyleId?.Val?.Value;

            if (string.IsNullOrEmpty(styleId)) return 0;

            // Word styles: Heading1, heading1, 1, إلخ
            var normalized = styleId.Replace(" ", "").ToLower();

            if (normalized is "heading1" or "1") return 1;
            if (normalized is "heading2" or "2") return 2;
            if (normalized is "heading3" or "3") return 3;
            if (normalized is "heading4" or "4") return 4;
            if (normalized is "heading5" or "5") return 5;
            if (normalized is "heading6" or "6") return 6;

            // بعض المستندات تستخدم أسماء عربية
            if (normalized.Contains("عنوان") || normalized.Contains("heading"))
            {
                if (normalized.Contains("1") || normalized.Contains("رئيسي")) return 1;
                if (normalized.Contains("2") || normalized.Contains("فرعي"))  return 2;
                if (normalized.Contains("3"))                                  return 3;
            }

            return 0;
        }

        /// <summary>
        /// تطبيق تنسيق العنوان
        /// </summary>
        public void Format(Paragraph paragraph, int level)
        {
            var headingSettings = GetSettingsForLevel(level);
            var text = paragraph.InnerText;
            bool isRtl = ArabicTextHelper.IsRtl(text, _settings.Advanced.ArabicDetectionThreshold);

            // ParagraphProperties
            var ppr = paragraph.ParagraphProperties ?? new ParagraphProperties();
            var styleId = ppr.ParagraphStyleId;
            ppr.RemoveAllChildren();
            if (styleId != null)
                ppr.Append((ParagraphStyleId)styleId.CloneNode(true));

            // المحاذاة
            ppr.Append(new Justification
            {
                Val = OpenXmlHelper.MapAlignment(headingSettings.Alignment, isRtl)
            });

            // RTL للعنوان
            if (isRtl) ppr.Append(new BiDi());

            // التباعد قبل/بعد العنوان
            ppr.Append(new SpacingBetweenLines
            {
                Before   = OpenXmlHelper.PtToTwips(headingSettings.SpaceBefore),
                After    = OpenXmlHelper.PtToTwips(headingSettings.SpaceAfter),
                Line     = "276",
                LineRule = LineSpacingRuleValues.Auto
            });

            paragraph.ParagraphProperties = ppr;

            // RunProperties
            foreach (var run in paragraph.Elements<Run>())
            {
                var runText = run.InnerText;
                bool runIsRtl = string.IsNullOrWhiteSpace(runText)
                    ? isRtl
                    : ArabicTextHelper.IsRtl(runText, _settings.Advanced.ArabicDetectionThreshold);

                string fontName = runIsRtl
                    ? headingSettings.ArabicFontName
                    : headingSettings.EnglishFontName;

                string? arabicFont = runIsRtl ? null : headingSettings.ArabicFontName;

                run.RunProperties = OpenXmlHelper.BuildRunProperties(
                    fontName,
                    headingSettings.FontSize,
                    headingSettings.Color,
                    headingSettings.Bold,
                    headingSettings.Italic,
                    headingSettings.Underline,
                    runIsRtl,
                    arabicFont);
            }
        }

        private HeadingSettings GetSettingsForLevel(int level)
        {
            return level switch
            {
                1 => _settings.Heading1,
                2 => _settings.Heading2,
                3 => _settings.Heading3,
                // مستويات 4 و5 و6 تستخدم إعدادات H3 مع حجم أصغر
                4 => new HeadingSettings
                {
                    ArabicFontName  = _settings.Heading3.ArabicFontName,
                    EnglishFontName = _settings.Heading3.EnglishFontName,
                    FontSize        = _settings.Heading3.FontSize - 1,
                    Bold            = _settings.Heading3.Bold,
                    Color           = _settings.Heading3.Color,
                    Alignment       = _settings.Heading3.Alignment,
                    SpaceBefore     = _settings.Heading3.SpaceBefore - 2,
                    SpaceAfter      = _settings.Heading3.SpaceAfter  - 2
                },
                _ => _settings.Heading3
            };
        }
    }
}
