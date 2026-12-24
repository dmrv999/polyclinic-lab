using System.Collections.Generic;
using System.Linq;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Shapes.Charts;
using MigraDoc.Rendering;

namespace PolyclinicLab.Reports.Builders
{
    /// <summary>Строитель PDF на основе MigraDoc: заголовок, текст и круговая диаграмма.</summary>
    public class PdfBuilder
    {
        private readonly Document _document = new Document();
        private readonly Section _section;

        public PdfBuilder()
        {
            _document.Styles["Normal"].Font.Name = "Arial";
            _section = _document.AddSection();
        }

        public PdfBuilder AddHeading(string text)
        {
            var paragraph = _section.AddParagraph(text);
            paragraph.Format.Font.Size = 16;
            paragraph.Format.Font.Bold = true;
            paragraph.Format.SpaceAfter = "0.5cm";
            return this;
        }

        public PdfBuilder AddText(string text)
        {
            _section.AddParagraph(text);
            return this;
        }

        public PdfBuilder AddPieChart(IDictionary<string, double> values)
        {
            var chart = new Chart(ChartType.Pie2D)
            {
                Width = Unit.FromCentimeter(15),
                Height = Unit.FromCentimeter(10)
            };

            var series = chart.SeriesCollection.AddSeries();
            series.Add(values.Values.ToArray());
            series.HasDataLabel = true;

            var categories = chart.XValues.AddXSeries();
            categories.Add(values.Keys.ToArray());

            _section.Add(chart);
            return this;
        }

        public void Save(string filePath)
        {
            var renderer = new PdfDocumentRenderer(unicode: true) { Document = _document };
            renderer.RenderDocument();
            renderer.PdfDocument.Save(filePath);
        }
    }
}
