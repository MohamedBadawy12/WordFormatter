# Word Formatter - منسق ملفات Word الاحترافي

تطبيق Desktop احترافي مبني بـ **C# + WPF** لتنسيق ملفات Word تلقائياً مع دعم كامل للنصوص العربية والإنجليزية والمختلطة.

---

## 🛠️ التقنيات المستخدمة

| المكون | التقنية |
|--------|---------|
| لغة البرمجة | C# 12 / .NET 8 |
| واجهة المستخدم | WPF (Windows Presentation Foundation) |
| معالجة DOCX | DocumentFormat.OpenXml 3.1 (Microsoft SDK) |
| حفظ الإعدادات | Newtonsoft.Json |
| النمط المعماري | MVVM (Model-View-ViewModel) |

---

## 📁 هيكل المشروع

```
WordFormatter/
├── WordFormatter.sln
└── src/
    ├── WordFormatter.Core/          # منطق الأعمال (Business Logic)
    │   ├── Models/
    │   │   └── FormattingSettings.cs    # كل نماذج البيانات
    │   ├── Services/
    │   │   ├── DocumentProcessor.cs     # المحرك الرئيسي
    │   │   ├── ParagraphFormatter.cs    # تنسيق الفقرات
    │   │   ├── HeadingFormatter.cs      # تنسيق العناوين
    │   │   ├── TableFormatter.cs        # تنسيق الجداول
    │   │   └── PresetManager.cs         # حفظ/تحميل الإعدادات
    │   └── Helpers/
    │       ├── ArabicTextHelper.cs      # كشف النص العربي
    │       └── OpenXmlHelper.cs         # أدوات OpenXml
    │
    └── WordFormatter.UI/            # واجهة المستخدم
        ├── Views/
        │   ├── MainWindow.xaml          # الشاشة الرئيسية
        │   └── SavePresetDialog.xaml    # نافذة حفظ الإعدادات
        ├── ViewModels/
        │   └── MainViewModel.cs         # ViewModel الرئيسي
        ├── Converters/
        │   └── ValueConverters.cs       # محولات القيم
        └── Resources/
            ├── Colors.xaml              # ألوان التطبيق
            └── Styles.xaml              # أنماط العناصر
```

---

## ⚙️ المتطلبات

- **Windows 10/11** (x64)
- **.NET 8 Runtime** أو أحدث
- **Visual Studio 2022** (للتطوير)

---

## 🚀 كيفية التشغيل

### من Visual Studio:
```
1. افتح WordFormatter.sln
2. Build → Build Solution (Ctrl+Shift+B)
3. اضغط F5 للتشغيل
```

### من Command Line:
```bash
cd WordFormatter
dotnet restore
dotnet build --configuration Release
dotnet run --project src/WordFormatter.UI/WordFormatter.UI.csproj
```

### إنشاء ملف EXE قابل للتوزيع:
```bash
dotnet publish src/WordFormatter.UI/WordFormatter.UI.csproj ^
  --configuration Release ^
  --runtime win-x64 ^
  --self-contained true ^
  -p:PublishSingleFile=true ^
  --output ./publish
```

---

## 📦 تثبيت NuGet Packages

```bash
cd src/WordFormatter.Core
dotnet add package DocumentFormat.OpenXml --version 3.1.0
dotnet add package Newtonsoft.Json --version 13.0.3

cd ../WordFormatter.UI
dotnet add package Microsoft.Xaml.Behaviors.Wpf --version 1.1.77
```

---

## 🎯 الميزات الرئيسية

### ✅ دعم ملفات Word
- استيراد وتصدير `.docx`
- الحفاظ على محتوى المستند الأصلي
- إنشاء ملف جديد دون المساس بالأصل

### ✅ تنسيق النص
- **النص العربي**: خط، حجم، محاذاة، تباعد، RTL
- **النص الإنجليزي**: خط، حجم، محاذاة، تباعد، LTR
- **المختلط**: كشف تلقائي للغة لكل فقرة وكل جملة

### ✅ العناوين
- H1, H2, H3 بإعدادات مستقلة لكل مستوى
- خط عربي وإنجليزي منفصل
- لون، حجم، محاذاة، مسافات

### ✅ الجداول
- تنسيق رأس الجدول (لون خلفية، نص أبيض، سماكة)
- تلوين صفوف بالتناوب
- حدود مخصصة وألوان
- محاذاة الجدول في الصفحة

### ✅ إعدادات متقدمة
- إزالة المسافات الزائدة
- تصحيح علامات الترقيم العربية (، ؛ ؟)
- تصحيح علامات الاقتباس
- كشف تلقائي للغة قابل للضبط

### ✅ نظام Presets
- حفظ الإعدادات كملف JSON
- تحميل وحذف الإعدادات المحفوظة
- 3 إعدادات افتراضية جاهزة:
  - **عربي رسمي**: للمستندات العربية الرسمية
  - **English Report**: للتقارير الإنجليزية
  - **مختلط عربي إنجليزي**: للمستندات المختلطة

---

## 🔧 كيف يعمل المحرك الرئيسي

```
DocumentProcessor.ProcessAsync()
    │
    ├─── يفتح الملف الأصلي ونسخه للمسار الجديد
    │
    ├─── يمشي على كل Paragraph في المستند
    │       ├─── HeadingFormatter.GetHeadingLevel() → هل هو عنوان؟
    │       │         ├─── نعم → HeadingFormatter.Format()
    │       │         └─── لا  → ParagraphFormatter.Format()
    │       │
    │       └─── ArabicTextHelper.IsRtl() → عربي أم إنجليزي؟
    │                 ├─── عربي → يطبق ArabicParagraph settings
    │                 └─── إنجليزي → يطبق EnglishParagraph settings
    │
    └─── يمشي على كل Table في المستند
              └─── TableFormatter.Format()
                        ├─── الصف الأول → Header style
                        └─── باقي الصفوف → Body style (+ alternating colors)
```

---

## 📋 ملاحظات تقنية مهمة

### كشف اللغة
التطبيق يكشف اللغة على مستويين:
1. **مستوى الفقرة**: لتحديد المحاذاة واتجاه الفقرة
2. **مستوى الـ Run**: لتحديد نوع الخط لكل جزء من النص

### Presets
تُحفظ في مجلد `Presets/` بجانب ملف التطبيق كملفات JSON يمكن تعديلها يدوياً.

### الأداء
تم استخدام `async/await` لضمان عدم تجمّد الواجهة أثناء المعالجة، مع دعم إلغاء العملية في أي وقت.

---

## 🔮 إضافات مقترحة مستقبلاً

- [ ] معاينة المستند قبل وبعد التنسيق
- [ ] معالجة دفعة من الملفات (Batch processing)
- [ ] استيراد إعدادات من مستند Word موجود
- [ ] دعم `.doc` (تحويل تلقائي)
- [ ] تصدير الإعدادات كـ Word Style Template
- [ ] دعم الصور وعناصر SmartArt

---

## 📄 الترخيص

هذا المشروع للاستخدام الخاص. جميع الحقوق محفوظة.
