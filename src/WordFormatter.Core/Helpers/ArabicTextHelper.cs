namespace WordFormatter.Core.Helpers
{
    /// <summary>
    /// مساعد للتعامل مع النصوص العربية وكشف اتجاه النص
    /// </summary>
    public static class ArabicTextHelper
    {
        // نطاق Unicode للحروف العربية
        private const int ArabicStart = 0x0600;
        private const int ArabicEnd   = 0x06FF;
        private const int ArabicPresentationFormsAStart = 0xFB50;
        private const int ArabicPresentationFormsAEnd   = 0xFDFF;
        private const int ArabicPresentationFormsBStart = 0xFE70;
        private const int ArabicPresentationFormsBEnd   = 0xFEFF;

        /// <summary>
        /// هل النص يحتوي على عربي؟
        /// </summary>
        public static bool ContainsArabic(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return false;
            return text.Any(IsArabicChar);
        }

        /// <summary>
        /// نسبة الحروف العربية في النص (0.0 - 1.0)
        /// </summary>
        public static double GetArabicRatio(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return 0;
            var letters = text.Where(char.IsLetter).ToArray();
            if (letters.Length == 0) return 0;
            var arabicCount = letters.Count(IsArabicChar);
            return (double)arabicCount / letters.Length;
        }

        /// <summary>
        /// هل الحرف عربي؟
        /// </summary>
        public static bool IsArabicChar(char c)
        {
            return (c >= ArabicStart && c <= ArabicEnd)
                || (c >= ArabicPresentationFormsAStart && c <= ArabicPresentationFormsAEnd)
                || (c >= ArabicPresentationFormsBStart && c <= ArabicPresentationFormsBEnd);
        }

        /// <summary>
        /// كشف اتجاه النص بناءً على نسبة العربي
        /// </summary>
        public static bool IsRtl(string text, double threshold = 0.3)
        {
            return GetArabicRatio(text) >= threshold;
        }

        /// <summary>
        /// تنظيف النص: إزالة مسافات زائدة
        /// </summary>
        public static string CleanSpaces(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            // إزالة مسافات متعددة متتالية
            var result = System.Text.RegularExpressions.Regex.Replace(text, @"[ \t]+", " ");
            return result.Trim();
        }

        /// <summary>
        /// تصحيح علامات الترقيم العربية
        /// </summary>
        public static string FixArabicPunctuation(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;

            // استبدال الفاصلة الإنجليزية بالعربية في النص العربي
            if (ContainsArabic(text))
            {
                text = text.Replace(",", "،");
                text = text.Replace(";", "؛");
                text = text.Replace("?", "؟");
            }
            return text;
        }

        /// <summary>
        /// تصحيح علامات الاقتباس حسب اللغة
        /// </summary>
        public static string FixQuotationMarks(string text, bool isArabic)
        {
            if (string.IsNullOrEmpty(text)) return text;

            if (isArabic)
            {
                // استبدال علامات الاقتباس الإنجليزية بالعربية
                text = text.Replace("\"", "\u201C").Replace("\u201D", "\u201C");
                text = System.Text.RegularExpressions.Regex.Replace(
                    text, "\u201C([^\"]*)\u201C", "\u00AB$1\u00BB");
            }
            return text;
        }

        /// <summary>
        /// الحروف العربية الشائعة للفحص السريع
        /// </summary>
        public static readonly HashSet<char> CommonArabicChars = new(
            "ابتثجحخدذرزسشصضطظعغفقكلمنهويءآأإةىلالاله"
        );
    }
}
