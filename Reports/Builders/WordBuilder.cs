using System;
using System.Collections.Generic;
using System.Linq;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;

namespace PolyclinicLab.Reports.Builders
{
    /// <summary>Строитель документа Word (.docx): заголовки, текст и таблицы с границами.</summary>
    public class WordBuilder
    {
        private readonly Body _body = new Body();

        public WordBuilder AddHeading(string text)
        {
            var run = new Run(
                new RunProperties(new Bold(), new FontSize { Val = "32" }),
                new Text(text) { Space = SpaceProcessingModeValues.Preserve });
            _body.Append(new Paragraph(run));
            return this;
        }

        public WordBuilder AddText(string text)
        {
            _body.Append(new Paragraph(new Run(new Text(text) { Space = SpaceProcessingModeValues.Preserve })));
            return this;
        }

        public WordBuilder AddTable(IList<string> headers, IEnumerable<IList<string>> rows, IList<int> columnWidths)
        {
            if (headers.Count != columnWidths.Count)
            {
                throw new ArgumentException("Количество ширин колонок не совпадает с количеством заголовков");
            }

            var table = new Table();
            table.AppendChild(new TableProperties(
                new TableWidth { Width = columnWidths.Sum().ToString(), Type = TableWidthUnitValues.Dxa },
                new TableBorders(
                    new TopBorder { Val = BorderValues.Single, Size = 4 },
                    new BottomBorder { Val = BorderValues.Single, Size = 4 },
                    new LeftBorder { Val = BorderValues.Single, Size = 4 },
                    new RightBorder { Val = BorderValues.Single, Size = 4 },
                    new InsideHorizontalBorder { Val = BorderValues.Single, Size = 4 },
                    new InsideVerticalBorder { Val = BorderValues.Single, Size = 4 })));
            table.AppendChild(new TableGrid(columnWidths.Select(w => new GridColumn { Width = w.ToString() }).ToArray()));

            table.Append(BuildRow(headers, columnWidths, true));
            foreach (var row in rows)
            {
                if (row.Count != headers.Count)
                {
                    throw new ArgumentException("Строка таблицы не совпадает по количеству колонок");
                }
                table.Append(BuildRow(row, columnWidths, false));
            }

            _body.Append(table);
            _body.Append(new Paragraph());
            return this;
        }

        public void Save(string filePath)
        {
            using var document = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document);
            var mainPart = document.AddMainDocumentPart();
            mainPart.Document = new Document(_body);
            mainPart.Document.Save();
        }

        private static TableRow BuildRow(IList<string> values, IList<int> widths, bool bold)
        {
            var row = new TableRow();
            var cells = values.Select((value, i) => new TableCell(
                new TableCellProperties(new TableCellWidth { Width = widths[i].ToString(), Type = TableWidthUnitValues.Dxa }),
                new Paragraph(new Run(
                    bold ? new RunProperties(new Bold()) : new RunProperties(),
                    new Text(value) { Space = SpaceProcessingModeValues.Preserve }))));
            row.Append(cells.Cast<OpenXmlElement>().ToArray());
            return row;
        }
    }
}
