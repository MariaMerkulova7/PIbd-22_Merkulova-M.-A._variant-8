using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

namespace ScheduleSystem.Reports.Builders
{
    internal class ExcelBuilder
    {
        private readonly string _filePath;
        private readonly SpreadsheetDocument _document;
        private readonly WorkbookPart _workbookPart;
        private readonly WorksheetPart _worksheetPart;
        private readonly SheetData _sheetData;
        private uint _rowIndex = 1;

        public ExcelBuilder(string filePath)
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
            _document = SpreadsheetDocument.Create(_filePath, SpreadsheetDocumentType.Workbook);
            _workbookPart = _document.AddWorkbookPart();
            _workbookPart.Workbook = new Workbook();
            _worksheetPart = _workbookPart.AddNewPart<WorksheetPart>();
            _worksheetPart.Worksheet = new Worksheet();
            _sheetData = _worksheetPart.Worksheet.AppendChild(new SheetData());

            var sheets = _workbookPart.Workbook.AppendChild(new Sheets());
            var sheet = new Sheet { Id = _workbookPart.GetIdOfPart(_worksheetPart), SheetId = 1, Name = "Отчёт" };
            sheets.Append(sheet);
        }

        public ExcelBuilder AddHeader(string header)
        {
            var row = new Row { RowIndex = _rowIndex };
            var cell = new Cell
            {
                CellValue = new CellValue(header),
                DataType = CellValues.String,
                StyleIndex = 1 // Жирный шрифт
            };
            row.Append(cell);
            _sheetData.Append(row);
            _rowIndex++;
            return this;
        }

        public ExcelBuilder AddParagraph(string text)
        {
            var row = new Row { RowIndex = _rowIndex };
            var cell = new Cell
            {
                CellValue = new CellValue(text),
                DataType = CellValues.String
            };
            row.Append(cell);
            _sheetData.Append(row);
            _rowIndex++;
            return this;
        }

        public ExcelBuilder AddTable(int[] widths, List<string[]> data)
        {
            if (widths == null || widths.Length == 0)
            {
                throw new ArgumentNullException(nameof(widths));
            }

            if (data == null || data.Count == 0)
            {
                throw new ArgumentNullException(nameof(data));
            }

            if (data.Any(x => x.Length != widths.Length))
            {
                throw new InvalidOperationException("widths.Length != data.Length");
            }

            // Заголовок таблицы (жирный)
            var headerRow = new Row { RowIndex = _rowIndex };
            for (var j = 0; j < widths.Length; ++j)
            {
                var cell = new Cell
                {
                    CellValue = new CellValue(data.First()[j]),
                    DataType = CellValues.String,
                    StyleIndex = 1
                };
                headerRow.Append(cell);
            }
            _sheetData.Append(headerRow);
            _rowIndex++;

            // Данные таблицы
            foreach (var row in data.Skip(1))
            {
                var tableRow = new Row { RowIndex = _rowIndex };
                for (var j = 0; j < widths.Length; ++j)
                {
                    var cell = new Cell
                    {
                        CellValue = new CellValue(row[j]),
                        DataType = CellValues.String
                    };
                    tableRow.Append(cell);
                }
                _sheetData.Append(tableRow);
                _rowIndex++;
            }

            return this;
        }

        public ExcelBuilder AddTotalRow(string[] totals)
        {
            var row = new Row { RowIndex = _rowIndex };
            for (var j = 0; j < totals.Length; ++j)
            {
                var cell = new Cell
                {
                    CellValue = new CellValue(totals[j]),
                    DataType = CellValues.String,
                    StyleIndex = 1 // Жирный шрифт
                };
                row.Append(cell);
            }
            _sheetData.Append(row);
            _rowIndex++;
            return this;
        }

        public void Build()
        {
            // Добавляем стили (жирный шрифт)
            var stylesPart = _workbookPart.AddNewPart<WorkbookStylesPart>();
            stylesPart.Stylesheet = new Stylesheet(
                new Fonts(
                    new DocumentFormat.OpenXml.Spreadsheet.Font(new FontSize { Val = 11 }), // Обычный
                    new DocumentFormat.OpenXml.Spreadsheet.Font(new Bold(), new FontSize { Val = 11 }) // Жирный
                ),
                new Fills(
                    new Fill(new PatternFill { PatternType = PatternValues.None }),
                    new Fill(new PatternFill { PatternType = PatternValues.Gray125 })
                ),
                new Borders(
                    new Border(),
                    new Border(
                        new LeftBorder(new DocumentFormat.OpenXml.Spreadsheet.Color { Auto = true }) { Style = BorderStyleValues.Thin },
                        new RightBorder(new DocumentFormat.OpenXml.Spreadsheet.Color { Auto = true }) { Style = BorderStyleValues.Thin },
                        new TopBorder(new DocumentFormat.OpenXml.Spreadsheet.Color { Auto = true }) { Style = BorderStyleValues.Thin },
                        new BottomBorder(new DocumentFormat.OpenXml.Spreadsheet.Color { Auto = true }) { Style = BorderStyleValues.Thin },
                        new DiagonalBorder()
                    )
                ),
                new CellStyleFormats(new CellFormat()),
                new CellFormats(
                    new CellFormat { FontId = 0, FillId = 0, BorderId = 0 }, // Обычный
                    new CellFormat { FontId = 1, FillId = 0, BorderId = 1, ApplyFont = true, ApplyBorder = true } // Жирный с границами
                )
            );
            stylesPart.Stylesheet.Save();

            _worksheetPart.Worksheet.Save();
            _workbookPart.Workbook.Save();
            _document.Dispose();
        }
    }
}