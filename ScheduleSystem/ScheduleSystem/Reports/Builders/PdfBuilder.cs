using MigraDocCore.DocumentObjectModel;
using MigraDocCore.DocumentObjectModel.Shapes.Charts;
using MigraDocCore.Rendering;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ScheduleSystem.Reports.Builders
{
    internal class PdfBuilder
    {
        private readonly string _filePath;
        private readonly Document _document;
        private readonly Section _section;

        public PdfBuilder(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentNullException(nameof(filePath));
            }

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            _filePath = filePath;
            _document = new Document();

            _section = _document.AddSection();

            var style = _document.Styles["Normal"];
            style.Font.Name = "Arial";
            style.Font.Size = 10;

            var headingStyle = _document.Styles["Heading1"];
            headingStyle.Font.Name = "Arial";
            headingStyle.Font.Size = 14;
            headingStyle.Font.Bold = true;

            var heading2Style = _document.Styles["Heading2"];
            heading2Style.Font.Name = "Arial";
            heading2Style.Font.Size = 12;
            heading2Style.Font.Bold = true;
        }

        public PdfBuilder AddHeader(string header)
        {
            _section.AddParagraph(header, "Heading1");
            return this;
        }

        public PdfBuilder AddParagraph(string text)
        {
            _section.AddParagraph(text);
            return this;
        }

        public PdfBuilder AddPieChart(string title, List<string> categories, List<int> values)
        {
            if (categories == null || categories.Count == 0)
            {
                throw new ArgumentNullException(nameof(categories));
            }

            if (values == null || values.Count != categories.Count)
            {
                throw new InvalidOperationException("Количество категорий и значений не совпадает");
            }

            var chart = new Chart
            {
                Type = ChartType.Pie2D,
                Width = Unit.FromCentimeter(14),
                Height = Unit.FromCentimeter(10)
            };

            _section.AddParagraph(title, "Heading2");

            var series = chart.SeriesCollection.AddSeries();
            series.Name = "Количество";
            series.Add(values.Select(v => (double)v).ToArray());

            var xSeries = chart.XValues.AddXSeries();
            xSeries.Add(categories.ToArray());

            _section.Add(chart);

            _section.AddParagraph(" ");

            return this;
        }

        public PdfBuilder AddLegendTable(List<string> categories, List<int> values)
        {
            _section.AddParagraph("Легенда:", "Heading2");

            var table = _section.AddTable();
            table.Borders.Width = 0.5;
            table.Borders.Color = Colors.Black;

            table.AddColumn(Unit.FromCentimeter(8));
            table.AddColumn(Unit.FromCentimeter(4));


            var headerRow = table.AddRow();
            headerRow.HeadingFormat = true;
            headerRow.Cells[0].AddParagraph("Тип занятия");
            headerRow.Cells[1].AddParagraph("Количество");
            headerRow.Format.Font.Bold = true;
            headerRow.Format.Font.Size = 10;
            headerRow.Shading.Color = Colors.LightGray;


            for (int i = 0; i < categories.Count; i++)
            {
                var row = table.AddRow();
                row.Cells[0].AddParagraph(categories[i]);
                row.Cells[1].AddParagraph(values[i].ToString());
                row.Format.Font.Size = 10;
            }


            var totalRow = table.AddRow();
            totalRow.Cells[0].AddParagraph("Итого");
            totalRow.Cells[1].AddParagraph(values.Sum().ToString());
            totalRow.Format.Font.Bold = true;
            totalRow.Format.Font.Size = 10;
            totalRow.Shading.Color = Colors.LightGray;

            return this;
        }

        public void Build()
        {
            try
            {
                var renderer = new PdfDocumentRenderer(true)
                {
                    Document = _document
                };
                renderer.RenderDocument();
                renderer.PdfDocument.Save(_filePath);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при формировании PDF: {ex.Message}", ex);
            }
        }
    }
}