using DocumentFormat.OpenXml.Wordprocessing;
using WordFormatter.Core.Helpers;
using WordFormatter.Core.Models;

namespace WordFormatter.Core.Services
{
    /// <summary>
    /// خدمة تنسيق الفقرات العادية (غير العناوين)
    /// </summary>
    public class ParagraphFormatter
    {
        private readonly FormattingSettings _settings;

        public ParagraphFormatter(FormattingSettings settings)
        {
            _settings = settings;
        }

        /// <summary>
        /// تطبيق التنسيق على فقرة واحدة
        /// </summary>
        public void Format(Paragraph paragraph)
        {
            var text = paragraph.InnerText;
            if (string.IsNullOrWhiteSpace(text)) return;

            // كشف اتجاه النص
            bool isRtl = ArabicTextHelper.IsRtl(text, _settings.Advanced.ArabicDetectionThreshold);
            var paraSettings = isRtl ? _settings.ArabicParagraph : _settings.EnglishParagraph;

            // تنظيف النص إذا مطلوب
            if (_settings.Advanced.RemoveExtraSpaces)
                CleanParagraphText(paragraph);

            if (_settings.Advanced.FixArabicPunctuation && isRtl)
                FixPunctuation(paragraph);

            // بناء ParagraphProperties الجديدة
            var ppr = paragraph.ParagraphProperties ?? new ParagraphProperties();

            // إزالة التنسيق القديم مع الحفاظ على الـ Style
            var styleId = ppr.ParagraphStyleId;
            ppr.RemoveAllChildren();
            if (styleId != null) ppr.Append(styleId.CloneNode(true));

            // تطبيق الإعدادات الجديدة
            var newPpr = OpenXmlHelper.BuildParagraphProperties(
                paraSettings.Alignment,
                paraSettings.LineSpacing,
                paraSettings.SpaceBefore,
                paraSettings.SpaceAfter,
                paraSettings.FirstLineIndent,
                isRtl);

            foreach (var child in newPpr.ChildElements.ToList())
                ppr.Append((DocumentFormat.OpenXml.OpenXmlElement)child.CloneNode(true));

            paragraph.ParagraphProperties = ppr;

            // تنسيق الـ Runs
            FormatRuns(paragraph, paraSettings, isRtl);
        }

        private void FormatRuns(Paragraph paragraph, ParagraphSettings paraSettings, bool paragraphIsRtl)
        {
            foreach (var run in paragraph.Elements<Run>())
            {
                var runText = run.InnerText;
                bool runIsRtl = string.IsNullOrWhiteSpace(runText)
                    ? paragraphIsRtl
                    : ArabicTextHelper.IsRtl(runText, _settings.Advanced.ArabicDetectionThreshold);

                // اختيار اسم الخط المناسب
                string fontName;
                string? arabicFont = null;

                if (runIsRtl)
                {
                    fontName   = _settings.ArabicParagraph.FontName;
                }
                else
                {
                    fontName   = _settings.EnglishParagraph.FontName;
                    arabicFont = _settings.ArabicParagraph.FontName;
                }

                double fontSize = runIsRtl
                    ? _settings.ArabicParagraph.FontSize
                    : _settings.EnglishParagraph.FontSize;

                var rpr = OpenXmlHelper.BuildRunProperties(
                    fontName, fontSize,
                    paraSettings.Color,
                    paraSettings.Bold,
                    paraSettings.Italic,
                    paraSettings.Underline,
                    runIsRtl,
                    arabicFont);

                // حافظ على أي خصائص خاصة (hyperlink، إلخ) ثم استبدل
                run.RunProperties = rpr;
            }
        }

        private void CleanParagraphText(Paragraph paragraph)
        {
            foreach (var run in paragraph.Elements<Run>())
            {
                foreach (var text in run.Elements<Text>())
                {
                    if (text.Text != null)
                    {
                        var cleaned = ArabicTextHelper.CleanSpaces(text.Text);
                        if (cleaned != text.Text)
                        {
                            text.Text = cleaned;
                            text.Space = DocumentFormat.OpenXml.SpaceProcessingModeValues.Preserve;
                        }
                    }
                }
            }
        }

        private void FixPunctuation(Paragraph paragraph)
        {
            foreach (var run in paragraph.Elements<Run>())
            {
                foreach (var text in run.Elements<Text>())
                {
                    if (text.Text != null)
                    {
                        text.Text = ArabicTextHelper.FixArabicPunctuation(text.Text);

                        if (_settings.Advanced.FixQuotationMarks)
                        {
                            bool isArabic = ArabicTextHelper.ContainsArabic(text.Text);
                            text.Text = ArabicTextHelper.FixQuotationMarks(text.Text, isArabic);
                        }
                    }
                }
            }
        }
    }
}
