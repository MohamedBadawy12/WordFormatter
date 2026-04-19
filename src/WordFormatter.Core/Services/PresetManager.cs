using Newtonsoft.Json;
using WordFormatter.Core.Models;

namespace WordFormatter.Core.Services
{
    /// <summary>
    /// إدارة حفظ وتحميل إعدادات التنسيق (Presets / Profiles)
    /// </summary>
    public class PresetManager
    {
        private readonly string _presetsFolder;

        public PresetManager()
        {
            // مجلد الـ Presets بجانب التطبيق
            _presetsFolder = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory, "Presets");
            Directory.CreateDirectory(_presetsFolder);

            // إنشاء الـ presets الافتراضية إذا لم تكن موجودة
            CreateDefaultPresets();
        }

        /// <summary>
        /// حفظ الإعدادات الحالية كـ Preset
        /// </summary>
        public void Save(FormattingSettings settings, string name)
        {
            settings.ProfileName = name;
            settings.CreatedAt   = DateTime.Now;

            var filePath = GetFilePath(name);
            var json = JsonConvert.SerializeObject(settings, Formatting.Indented);
            File.WriteAllText(filePath, json, System.Text.Encoding.UTF8);
        }

        /// <summary>
        /// تحميل Preset بالاسم
        /// </summary>
        public FormattingSettings? Load(string name)
        {
            var filePath = GetFilePath(name);
            if (!File.Exists(filePath)) return null;

            var json = File.ReadAllText(filePath, System.Text.Encoding.UTF8);
            return JsonConvert.DeserializeObject<FormattingSettings>(json);
        }

        /// <summary>
        /// قائمة كل الـ Presets المتاحة
        /// </summary>
        public List<string> GetAllPresets()
        {
            return Directory
                .GetFiles(_presetsFolder, "*.json")
                .Select(f => Path.GetFileNameWithoutExtension(f))
                .OrderBy(n => n)
                .ToList();
        }

        /// <summary>
        /// حذف Preset
        /// </summary>
        public bool Delete(string name)
        {
            var filePath = GetFilePath(name);
            if (!File.Exists(filePath)) return false;
            File.Delete(filePath);
            return true;
        }

        private string GetFilePath(string name)
        {
            // تنظيف الاسم من الأحرف غير المسموح بها
            var safeName = string.Concat(name.Select(c =>
                Path.GetInvalidFileNameChars().Contains(c) ? '_' : c));
            return Path.Combine(_presetsFolder, $"{safeName}.json");
        }

        private void CreateDefaultPresets()
        {
            // Preset 1: مستندات عربية رسمية
            if (!File.Exists(GetFilePath("عربي رسمي")))
            {
                var arabicFormal = new FormattingSettings
                {
                    ProfileName = "عربي رسمي",
                    ArabicParagraph = new ParagraphSettings
                    {
                        FontName        = "Traditional Arabic",
                        FontSize        = 14,
                        TextDirection   = TextDirection.RTL,
                        Alignment       = TextAlignment.Justify,
                        LineSpacing     = 1.5,
                        SpaceBefore     = 6,
                        SpaceAfter      = 6,
                        FirstLineIndent = 0
                    },
                    Heading1 = new HeadingSettings
                    {
                        ArabicFontName  = "Traditional Arabic",
                        EnglishFontName = "Arial",
                        FontSize        = 20,
                        Bold            = true,
                        Color           = "1F3864",
                        Alignment       = TextAlignment.Center
                    }
                };
                Save(arabicFormal, "عربي رسمي");
            }

            // Preset 2: تقارير إنجليزية
            if (!File.Exists(GetFilePath("English Report")))
            {
                var englishReport = new FormattingSettings
                {
                    ProfileName = "English Report",
                    EnglishParagraph = new ParagraphSettings
                    {
                        FontName        = "Times New Roman",
                        FontSize        = 12,
                        TextDirection   = TextDirection.LTR,
                        Alignment       = TextAlignment.Justify,
                        LineSpacing     = 2.0,
                        SpaceBefore     = 0,
                        SpaceAfter      = 12,
                        FirstLineIndent = 36
                    },
                    Heading1 = new HeadingSettings
                    {
                        ArabicFontName  = "Arial",
                        EnglishFontName = "Arial",
                        FontSize        = 16,
                        Bold            = true,
                        Color           = "000000",
                        Alignment       = TextAlignment.Left
                    }
                };
                Save(englishReport, "English Report");
            }

            // Preset 3: مختلط عربي/إنجليزي
            if (!File.Exists(GetFilePath("مختلط عربي إنجليزي")))
            {
                var mixed = new FormattingSettings
                {
                    ProfileName = "مختلط عربي إنجليزي",
                    Advanced = new AdvancedSettings
                    {
                        FixArabicPunctuation  = true,
                        FixMixedTextDirection = true,
                        RemoveExtraSpaces     = true,
                        ArabicDetectionThreshold = 0.3
                    }
                };
                Save(mixed, "مختلط عربي إنجليزي");
            }
        }
    }
}
