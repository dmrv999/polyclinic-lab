using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace PolyclinicLab.Reports.Builders
{
    /// <summary>Строитель книги Excel (.xlsx): заголовок, текст, таблица с проверкой колонок и строка «Итого».</summary>
    public class ExcelBuilder
    {
        private const uint PlainStyle = 0;
        private const uint HeaderStyle = 1;
        private const uint BodyStyle = 2;
        private const uint TotalStyle = 3;
        private const uint TitleStyle = 4;
        private const int MaxColumns = 26;

        private readonly SheetData _sheetData = new SheetData();
        private uint _rowIndex = 1;
        private int _columnCount;

        public ExcelBuilder AddTitle(string text)
        {
            AppendRow(new List<object> { text }, TitleStyle);
            return this;
        }

        public ExcelBuilder AddText(string text)
        {
            AppendRow(new List<object> { text }, PlainStyle);
            return this;
        }

        public ExcelBuilder AddTable(IList<string> headers, IEnumerable<IList<object>> rows)
        {
            if (headers.Count == 0 || headers.Count > MaxColumns)
            {
                throw new ArgumentException($"Таблица должна содержать от 1 до {MaxColumns} колонок");
            }

            AppendRow(headers.Cast<object>().ToList(), HeaderStyle);
            foreach (var row in rows)
            {
                if (row.Count != headers.Count)
                {
                    throw new ArgumentException($"В строке {row.Count} значений, а колонок {headers.Count}");
                }
                AppendRow(row, BodyStyle);
            }

            _columnCount = headers.Count;
            return this;
        }

        public ExcelBuilder AddTotalRow(IList<object> values)
        {
            if (_columnCount == 0 || values.Count != _columnCount)
            {
                throw new ArgumentException("Строка «Итого» должна соответствовать колонкам таблицы");
            }

            AppendRow(values, TotalStyle);
            return this;
        }

        public void Save(string filePath)
        {
            using var spreadsheet = SpreadsheetDocument.Create(filePath, SpreadsheetDocumentType.Workbook);
            var workbookPart = spreadsheet.AddWorkbookPart();
            workbookPart.Workbook = new Workbook();

            var stylesPart = workbookPart.AddNewPart<WorkbookStylesPart>();
            stylesPart.Stylesheet = CreateStylesheet();
            stylesPart.Stylesheet.Save();

            var worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
            var worksheet = new Worksheet();
            worksheet.Append(new Columns(new Column { Min = 1, Max = MaxColumns, Width = 24, CustomWidth = true }));
            worksheet.Append(_sheetData);
            worksheetPart.Worksheet = worksheet;
            worksheetPart.Worksheet.Save();

            var sheets = workbookPart.Workbook.AppendChild(new Sheets());
            sheets.Append(new Sheet
            {
                Id = workbookPart.GetIdOfPart(worksheetPart),
                SheetId = 1,
                Name = "Отчет"
            });
            workbookPart.Workbook.Save();
        }

        private void AppendRow(IList<object> values, uint style)
        {
            var row = new Row { RowIndex = _rowIndex };
            var cells = values.Select((value, i) => CreateCell(ColumnName(i) + _rowIndex, value, style));
            row.Append(cells.Cast<OpenXmlElement>().ToArray());
            _sheetData.Append(row);
            _rowIndex++;
        }

        private static Cell CreateCell(string reference, object value, uint style)
        {
            var cell = new Cell { CellReference = reference, StyleIndex = style };
            if (value is int || value is double || value is decimal)
            {
                var number = Convert.ToDouble(value, CultureInfo.InvariantCulture);
                cell.CellValue = new CellValue(number.ToString(CultureInfo.InvariantCulture));
            }
            else
            {
                cell.DataType = CellValues.InlineString;
                cell.InlineString = new InlineString(new Text(Convert.ToString(value, CultureInfo.CurrentCulture) ?? "")
                {
                    Space = SpaceProcessingModeValues.Preserve
                });
            }
            return cell;
        }

        private static string ColumnName(int index) => ((char)('A' + index)).ToString();

        private static Stylesheet CreateStylesheet()
        {
            var fonts = new Fonts(
                new Font(new FontSize { Val = 11 }, new FontName { Val = "Calibri" }),
                new Font(new Bold(), new FontSize { Val = 11 }, new FontName { Val = "Calibri" }),
                new Font(new Bold(), new FontSize { Val = 14 }, new FontName { Val = "Calibri" })) { Count = 3 };

            var fills = new Fills(
                new Fill(new PatternFill { PatternType = PatternValues.None }),
                new Fill(new PatternFill { PatternType = PatternValues.Gray125 })) { Count = 2 };

            var borders = new Borders(
                new Border(new LeftBorder(), new RightBorder(), new TopBorder(), new BottomBorder(), new DiagonalBorder()),
                new Border(
                    new LeftBorder { Style = BorderStyleValues.Thin },
                    new RightBorder { Style = BorderStyleValues.Thin },
                    new TopBorder { Style = BorderStyleValues.Thin },
                    new BottomBorder { Style = BorderStyleValues.Thin },
                    new DiagonalBorder())) { Count = 2 };

            var cellFormats = new CellFormats(
                new CellFormat { NumberFormatId = 0, FontId = 0, FillId = 0, BorderId = 0 },
                new CellFormat
                {
                    FontId = 1, FillId = 0, BorderId = 1,
                    ApplyFont = true, ApplyBorder = true, ApplyAlignment = true,
                    Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Center, WrapText = true }
                },
                new CellFormat { FontId = 0, FillId = 0, BorderId = 1, ApplyBorder = true },
                new CellFormat { FontId = 1, FillId = 0, BorderId = 1, ApplyFont = true, ApplyBorder = true },
                new CellFormat { FontId = 2, FillId = 0, BorderId = 0, ApplyFont = true }) { Count = 5 };

            return new Stylesheet(fonts, fills, borders, cellFormats);
        }
    }
}
