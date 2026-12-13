using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Collections.Generic;
using System.Linq;

namespace LabOTP_24.Builders
{
    public class ExcelBuilder
    {
        public void CreateDocument(string filePath, string headerText, List<string[]> rows, string[] headers, string totalLabel, string totalValue)
        {
            using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Create(filePath, SpreadsheetDocumentType.Workbook))
            {
                WorkbookPart workbookPart = spreadsheetDocument.AddWorkbookPart();
                workbookPart.Workbook = new Workbook();
                WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
                worksheetPart.Worksheet = new Worksheet(new SheetData());

                Sheets sheets = spreadsheetDocument.WorkbookPart.Workbook.AppendChild(new Sheets());
                Sheet sheet = new Sheet() { Id = spreadsheetDocument.WorkbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "Отчет" };
                sheets.Append(sheet);

                SheetData sheetData = worksheetPart.Worksheet.GetFirstChild<SheetData>();

                Row titleRow = new Row();
                titleRow.Append(new Cell() { CellValue = new CellValue(headerText), DataType = CellValues.String });
                sheetData.Append(titleRow);

                Row tableHeader = new Row();
                headers.Select(h => new Cell() { CellValue = new CellValue(h), DataType = CellValues.String }).ToList()
                       .ForEach(c => tableHeader.Append(c));
                sheetData.Append(tableHeader);

                rows.Select(rowData =>
                {
                    Row row = new Row();
                    rowData.Select(cellData => new Cell() { CellValue = new CellValue(cellData), DataType = CellValues.String }).ToList()
                           .ForEach(c => row.Append(c));
                    return row;
                }).ToList().ForEach(row => sheetData.Append(row));

                Row totalRow = new Row();
                totalRow.Append(new Cell() { CellValue = new CellValue(totalLabel), DataType = CellValues.String });
                totalRow.Append(new Cell() { CellValue = new CellValue(totalValue), DataType = CellValues.String });
                sheetData.Append(totalRow);

                Columns columns = new Columns();
                for (int i = 1; i <= headers.Length; i++)
                {
                    columns.Append(new Column() { Min = (uint)i, Max = (uint)i, Width = 25, CustomWidth = true });
                }
                worksheetPart.Worksheet.InsertAt(columns, 0);
            }
        }
    }
}