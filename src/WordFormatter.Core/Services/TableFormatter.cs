using DocumentFormat.OpenXml.Wordprocessing;
using WordFormatter.Core.Helpers;
using WordFormatter.Core.Models;

namespace WordFormatter.Core.Services
{
    /// <summary>
    /// خدمة تنسيق الجداول
    /// </summary>
    public class TableFormatter
    {
        private readonly FormattingSettings _settings;

        public TableFormatter(FormattingSettings settings)
        {
            _settings = settings;
        }

        /// <summary>
        /// تطبيق التنسيق على جدول كامل
        /// </summary>
        public void Format(Table table)
        {
            var ts = _settings.Table;

            // ── تنسيق الجدول نفسه ──────────────────────────
            // إزالة خصائص الجدول القديمة
            var existingProps = table.Elements<TableProperties>().FirstOrDefault();
            existingProps?.Remove();

            // بناء خصائص جديدة
            var tableProps = OpenXmlHelper.BuildTableProperties(ts.TableAlignment, ts.BorderColor);

            // مسافة قبل/بعد الجدول (عبر paragraph قبل/بعد)
            table.InsertBeforeSelf(BuildSpacingParagraph(ts.SpaceBefore));
            table.InsertAfterSelf(BuildSpacingParagraph(ts.SpaceAfter));

            table.InsertAt(tableProps, 0);

            // ── تنسيق الصفوف ───────────────────────────────
            var rows = table.Elements<TableRow>().ToList();
            for (int rowIndex = 0; rowIndex < rows.Count; rowIndex++)
            {
                bool isHeader = rowIndex == 0;
                bool isAltRow = !isHeader && ts.UseAlternateRowColor && rowIndex % 2 == 0;
                FormatRow(rows[rowIndex], isHeader, isAltRow);
            }
        }

        private void FormatRow(TableRow row, bool isHeader, bool isAlternate)
        {
            var ts = _settings.Table;

            // تمييز صف العنوان
            if (isHeader)
            {
                var rowProps = row.TableRowProperties ?? new TableRowProperties();
                rowProps.Append(new TableHeader());
                row.TableRowProperties = rowProps;
            }

            foreach (var cell in row.Elements<TableCell>())
            {
                FormatCell(cell, isHeader, isAlternate);
            }
        }

        private void FormatCell(TableCell cell, bool isHeader, bool isAlternate)
        {
            var ts = _settings.Table;

            // خصائص الخلية
            var cellProps = cell.TableCellProperties ?? new TableCellProperties();

            // إزالة التنسيق القديم للـ shading
            cellProps.Elements<Shading>().ToList().ForEach(s => s.Remove());
            cellProps.Elements<TableCellMargin>().ToList().ForEach(m => m.Remove());

            // لون الخلفية
            if (isHeader)
            {
                cellProps.Append(new Shading
                {
                    Val   = ShadingPatternValues.Clear,
                    Color = "auto",
                    Fill  = ts.HeaderBackgroundColor
                });
            }
            else if (isAlternate)
            {
                cellProps.Append(new Shading
                {
                    Val   = ShadingPatternValues.Clear,
                    Color = "auto",
                    Fill  = ts.AlternateRowColor
                });
            }

            // مسافة داخلية
            cellProps.Append(new TableCellMargin(
                new TopMargin    { Width = "80",  Type = TableWidthUnitValues.Dxa },
                new BottomMargin { Width = "80",  Type = TableWidthUnitValues.Dxa },
                new LeftMargin   { Width = "120", Type = TableWidthUnitValues.Dxa },
                new RightMargin  { Width = "120", Type = TableWidthUnitValues.Dxa }
            ));

            // محاذاة عمودية للمحتوى
            cellProps.Append(new TableCellVerticalAlignment
            {
                Val = TableVerticalAlignmentValues.Center
            });

            cell.TableCellProperties = cellProps;

            // تنسيق الفقرات داخل الخلية
            foreach (var para in cell.Elements<Paragraph>())
            {
                FormatCellParagraph(para, isHeader);
            }
        }

        private void FormatCellParagraph(Paragraph para, bool isHeader)
        {
            var ts = _settings.Table;
            var text = para.InnerText;
            bool isRtl = ArabicTextHelper.IsRtl(text, _settings.Advanced.ArabicDetectionThreshold);

            // ParagraphProperties
            var ppr = para.ParagraphProperties ?? new ParagraphProperties();
            var styleId = ppr.ParagraphStyleId;
            ppr.RemoveAllChildren();
            if (styleId != null) ppr.Append((ParagraphStyleId)styleId.CloneNode(true));

            ppr.Append(new Justification
            {
                Val = OpenXmlHelper.MapAlignment(ts.TextAlignment, isRtl)
            });

            if (isRtl) ppr.Append(new BiDi());

            ppr.Append(new SpacingBetweenLines
            {
                Before   = "40",
                After    = "40",
                Line     = "276",
                LineRule = LineSpacingRuleValues.Auto
            });

            para.ParagraphProperties = ppr;

            // تنسيق النص
            string fontName   = isHeader ? ts.HeaderFontName : ts.BodyFontName;
            double fontSize   = isHeader ? ts.HeaderFontSize  : ts.BodyFontSize;
            string color      = isHeader ? ts.HeaderTextColor  : ts.BodyTextColor;
            bool bold         = isHeader && ts.HeaderBold;

            foreach (var run in para.Elements<Run>())
            {
                run.RunProperties = OpenXmlHelper.BuildRunProperties(
                    fontName, fontSize, color, bold, false, false, isRtl);
            }
        }

        private Paragraph BuildSpacingParagraph(double spacePt)
        {
            return new Paragraph(
                new ParagraphProperties(
                    new SpacingBetweenLines
                    {
                        Before   = "0",
                        After    = OpenXmlHelper.PtToTwips(spacePt),
                        Line     = "240",
                        LineRule = LineSpacingRuleValues.Auto
                    }
                )
            );
        }
    }
}
