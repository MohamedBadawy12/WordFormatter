using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using WordFormatter.Core.Helpers;
using WordFormatter.Core.Models;

namespace WordFormatter.Core.Services
{
    /// <summary>
    /// المحرك الرئيسي لمعالجة وتنسيق ملفات Word
    /// </summary>
    public class DocumentProcessor
    {
        private readonly FormattingSettings _settings;
        private readonly ParagraphFormatter _paragraphFormatter;
        private readonly HeadingFormatter   _headingFormatter;
        private readonly TableFormatter     _tableFormatter;

        // Progress reporting
        public event Action<int, string>? ProgressChanged;
        public event Action<string>?      LogMessage;

        public DocumentProcessor(FormattingSettings settings)
        {
            _settings           = settings;
            _paragraphFormatter = new ParagraphFormatter(settings);
            _headingFormatter   = new HeadingFormatter(settings);
            _tableFormatter     = new TableFormatter(settings);
        }

        /// <summary>
        /// معالجة ملف Word وإنتاج ملف جديد منسق
        /// </summary>
        /// <param name="inputPath">مسار الملف الأصلي</param>
        /// <param name="outputPath">مسار الملف الجديد</param>
        /// <param name="cancellationToken">للإلغاء</param>
        public async Task ProcessAsync(
            string inputPath,
            string outputPath,
            CancellationToken cancellationToken = default)
        {
            Log("بدء المعالجة...");
            Report(0, "جاري فتح الملف...");

            // نسخ الملف الأصلي للملف الجديد أولاً
            File.Copy(inputPath, outputPath, overwrite: true);

            await Task.Run(() =>
            {
                using var doc = WordprocessingDocument.Open(outputPath, isEditable: true);

                var body = doc.MainDocumentPart?.Document?.Body
                    ?? throw new InvalidOperationException("لا يمكن قراءة محتوى المستند");

                // جمع كل العناصر
                var allElements = body.ChildElements.ToList();
                int total       = allElements.Count;
                int processed   = 0;

                // ── المرحلة الأولى: الفقرات والعناوين ─────────
                Report(5, "معالجة الفقرات والعناوين...");

                var paragraphs = body.Descendants<Paragraph>().ToList();
                Log($"عدد الفقرات: {paragraphs.Count}");

                int paraCount = paragraphs.Count;
                for (int i = 0; i < paraCount; i++)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    var para = paragraphs[i];

                    // تجاهل الفقرات الفارغة تماماً
                    if (string.IsNullOrWhiteSpace(para.InnerText))
                    {
                        if (_settings.Advanced.RemoveEmptyParagraphs)
                        {
                            // نتركها بدون تنسيق أو نمسحها حسب الإعداد
                        }
                        continue;
                    }

                    // هل هذه فقرة عنوان؟
                    int headingLevel = HeadingFormatter.GetHeadingLevel(para);

                    if (headingLevel > 0)
                    {
                        _headingFormatter.Format(para, headingLevel);
                        Log($"  [H{headingLevel}] {para.InnerText.Truncate(50)}");
                    }
                    else
                    {
                        _paragraphFormatter.Format(para);
                    }

                    // تقرير التقدم
                    int progress = 5 + (int)((double)(i + 1) / paraCount * 60);
                    Report(progress, $"فقرة {i + 1} من {paraCount}");
                }

                // ── المرحلة الثانية: الجداول ───────────────────
                Report(65, "معالجة الجداول...");

                var tables = body.Descendants<Table>().ToList();
                Log($"عدد الجداول: {tables.Count}");

                for (int i = 0; i < tables.Count; i++)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    _tableFormatter.Format(tables[i]);
                    Log($"  [جدول {i + 1}] تم التنسيق");
                    int progress = 65 + (int)((double)(i + 1) / Math.Max(tables.Count, 1) * 25);
                    Report(progress, $"جدول {i + 1} من {tables.Count}");
                }

                // ── المرحلة الثالثة: حفظ ──────────────────────
                Report(90, "حفظ المستند...");
                doc.MainDocumentPart!.Document.Save();

            }, cancellationToken);

            Report(100, "تم الانتهاء بنجاح!");
            Log($"تم حفظ الملف: {outputPath}");
        }

        /// <summary>
        /// الحصول على معلومات المستند قبل المعالجة
        /// </summary>
        public static DocumentInfo GetDocumentInfo(string filePath)
        {
            using var doc = WordprocessingDocument.Open(filePath, isEditable: false);
            var body = doc.MainDocumentPart?.Document?.Body;
            if (body == null) return new DocumentInfo();

            var paragraphs = body.Descendants<Paragraph>().ToList();
            var tables     = body.Descendants<Table>().ToList();

            int arabicParas   = paragraphs.Count(p =>
                !string.IsNullOrWhiteSpace(p.InnerText) &&
                ArabicTextHelper.ContainsArabic(p.InnerText));

            int headings = paragraphs.Count(p =>
                HeadingFormatter.GetHeadingLevel(p) > 0);

            return new DocumentInfo
            {
                TotalParagraphs = paragraphs.Count(p =>
                    !string.IsNullOrWhiteSpace(p.InnerText)),
                TotalTables     = tables.Count,
                TotalHeadings   = headings,
                ArabicParagraphs   = arabicParas,
                EnglishParagraphs  = paragraphs.Count(p =>
                    !string.IsNullOrWhiteSpace(p.InnerText) &&
                    !ArabicTextHelper.ContainsArabic(p.InnerText)) - headings
            };
        }

        private void Report(int percent, string message) =>
            ProgressChanged?.Invoke(percent, message);

        private void Log(string message) =>
            LogMessage?.Invoke($"[{DateTime.Now:HH:mm:ss}] {message}");
    }

    public class DocumentInfo
    {
        public int TotalParagraphs    { get; set; }
        public int TotalTables        { get; set; }
        public int TotalHeadings      { get; set; }
        public int ArabicParagraphs   { get; set; }
        public int EnglishParagraphs  { get; set; }
    }

    internal static class StringExtensions
    {
        public static string Truncate(this string value, int maxLength)
        {
            if (string.IsNullOrEmpty(value)) return value;
            return value.Length <= maxLength ? value : value[..maxLength] + "...";
        }
    }
}
