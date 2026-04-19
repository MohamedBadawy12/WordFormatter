using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using A = DocumentFormat.OpenXml.Drawing;

namespace WordFormatter.Core.Helpers
{
    /// <summary>
    /// أدوات مساعدة للتعامل مع OpenXml
    /// </summary>
    public static class OpenXmlHelper
    {
        // ─── تحويل الوحدات ───────────────────────────────────

        /// <summary>نقطة → نصف نقطة (half-points) لـ OpenXml</summary>
        public static string PtToHalfPt(double pt) => ((int)(pt * 2)).ToString();

        /// <summary>نقطة → Twips (twentieth of a point) للمسافات</summary>
        public static string PtToTwips(double pt) => ((int)(pt * 20)).ToString();

        /// <summary>سم → DXA</summary>
        public static int CmToDxa(double cm) => (int)(cm * 566.929);

        // ─── بناء RunProperties ──────────────────────────────

        public static RunProperties BuildRunProperties(
            string fontName, double fontSize, string color = "000000",
            bool bold = false, bool italic = false, bool underline = false,
            bool isRtl = false, string? arabicFontName = null)
        {
            var rpr = new RunProperties();

            // الخط
            var fonts = new RunFonts();
            fonts.Ascii = fontName;
            fonts.HighAnsi = fontName;
            if (arabicFontName != null)
            {
                fonts.ComplexScript = arabicFontName;
                fonts.EastAsia = arabicFontName;
            }
            else
            {
                fonts.ComplexScript = fontName;
            }
            rpr.Append(fonts);

            // الحجم
            rpr.Append(new FontSize { Val = PtToHalfPt(fontSize) });
            rpr.Append(new FontSizeComplexScript { Val = PtToHalfPt(fontSize) });

            // اللون
            if (!string.IsNullOrEmpty(color) && color != "000000")
                rpr.Append(new Color { Val = color });

            // Bold / Italic / Underline
            if (bold) rpr.Append(new Bold(), new BoldComplexScript());
            if (italic) rpr.Append(new Italic(), new ItalicComplexScript());
            if (underline) rpr.Append(new Underline { Val = UnderlineValues.Single });

            // RTL
            if (isRtl) rpr.Append(new RightToLeftText());

            return rpr;
        }

        // ─── بناء ParagraphProperties ────────────────────────

        public static ParagraphProperties BuildParagraphProperties(
            Models.TextAlignment alignment,
            double lineSpacing,
            double spaceBefore,
            double spaceAfter,
            double firstLineIndent,
            bool isRtl)
        {
            var ppr = new ParagraphProperties();

            // المحاذاة
            ppr.Append(new Justification { Val = MapAlignment(alignment, isRtl) });

            // اتجاه النص
            if (isRtl) ppr.Append(new BiDi());

            // التباعد
            var spacing = new SpacingBetweenLines
            {
                Before = PtToTwips(spaceBefore),
                After  = PtToTwips(spaceAfter)
            };

            // Line spacing: 240 = single, 360 = 1.5x, 480 = double
            if (Math.Abs(lineSpacing - 1.0) < 0.01)
            {
                spacing.Line = "240";
                spacing.LineRule = LineSpacingRuleValues.Auto;
            }
            else if (Math.Abs(lineSpacing - 1.5) < 0.01)
            {
                spacing.Line = "360";
                spacing.LineRule = LineSpacingRuleValues.Auto;
            }
            else if (Math.Abs(lineSpacing - 2.0) < 0.01)
            {
                spacing.Line = "480";
                spacing.LineRule = LineSpacingRuleValues.Auto;
            }
            else
            {
                // قيمة مخصصة
                spacing.Line = ((int)(lineSpacing * 240)).ToString();
                spacing.LineRule = LineSpacingRuleValues.Auto;
            }
            ppr.Append(spacing);

            // الإزاحة
            if (Math.Abs(firstLineIndent) > 0.1)
            {
                ppr.Append(new Indentation
                {
                    FirstLine = PtToTwips(firstLineIndent)
                });
            }

            return ppr;
        }

        // ─── ألوان الجداول ───────────────────────────────────

        public static TableCellProperties BuildHeaderCellProperties(string bgColor)
        {
            return new TableCellProperties(
                new Shading
                {
                    Val = ShadingPatternValues.Clear,
                    Color = "auto",
                    Fill = bgColor
                }
            );
        }

        public static TableCellProperties BuildBodyCellProperties(string? altColor = null)
        {
            var tcp = new TableCellProperties();
            if (altColor != null)
            {
                tcp.Append(new Shading
                {
                    Val = ShadingPatternValues.Clear,
                    Color = "auto",
                    Fill = altColor
                });
            }
            tcp.Append(new TableCellMargin(
                new TopMargin   { Width = "80",  Type = TableWidthUnitValues.Dxa },
                new BottomMargin{ Width = "80",  Type = TableWidthUnitValues.Dxa },
                new LeftMargin  { Width = "120", Type = TableWidthUnitValues.Dxa },
                new RightMargin { Width = "120", Type = TableWidthUnitValues.Dxa }
            ));
            return tcp;
        }

        // ─── حدود الجداول ───────────────────────────────────

        public static TableProperties BuildTableProperties(
            Models.TableAlignment alignment, string borderColor)
        {
            var borderVal = new EnumValue<BorderValues>(BorderValues.Single);
            var border = () => new TopBorder
            {
                Val = borderVal,
                Color = borderColor,
                Size = 4,
                Space = 0
            };

            var tp = new TableProperties(
                new TableJustification
                {
                    Val = alignment switch
                    {
                        Models.TableAlignment.Left   => TableRowAlignmentValues.Left,
                        Models.TableAlignment.Right  => TableRowAlignmentValues.Right,
                        _                            => TableRowAlignmentValues.Center
                    }
                },
                new TableBorders(
                    new TopBorder    { Val = BorderValues.Single, Color = borderColor, Size = 4 },
                    new BottomBorder { Val = BorderValues.Single, Color = borderColor, Size = 4 },
                    new LeftBorder   { Val = BorderValues.Single, Color = borderColor, Size = 4 },
                    new RightBorder  { Val = BorderValues.Single, Color = borderColor, Size = 4 },
                    new InsideHorizontalBorder { Val = BorderValues.Single, Color = borderColor, Size = 4 },
                    new InsideVerticalBorder   { Val = BorderValues.Single, Color = borderColor, Size = 4 }
                ),
                new TableLayout { Type = TableLayoutValues.Autofit }
            );
            return tp;
        }

        // ─── Mapping ─────────────────────────────────────────

        public static JustificationValues MapAlignment(Models.TextAlignment align, bool isRtl)
        {
            return align switch
            {
                Models.TextAlignment.Left    => JustificationValues.Left,
                Models.TextAlignment.Right   => JustificationValues.Right,
                Models.TextAlignment.Center  => JustificationValues.Center,
                Models.TextAlignment.Justify => JustificationValues.Both,
                _                           => isRtl ? JustificationValues.Right : JustificationValues.Left
            };
        }
    }
}
