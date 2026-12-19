using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Collections.Generic;
using System.Linq;

namespace LabOTP_24.Builders
{
    public class WordBuilder : IDisposable
    {
        private WordprocessingDocument _wordDocument;
        private Body _body;

        public WordBuilder(string filePath)
        {
            _wordDocument = WordprocessingDocument.Create(filePath, WordprocessingDocumentType.Document);
            MainDocumentPart mainPart = _wordDocument.AddMainDocumentPart();
            mainPart.Document = new Document();
            _body = mainPart.Document.AppendChild(new Body());
        }

        public void AddHeader(string text)
        {
            Paragraph para = _body.AppendChild(new Paragraph());
            Run run = para.AppendChild(new Run());
            run.AppendChild(new Text(text));
            run.RunProperties = new RunProperties(new Bold());
        }

        public void AddTable(string[] headers, List<string[]> rows)
        {
            Table table = new Table();

            TableProperties tblProp = new TableProperties(
                new TableBorders(
                    new TopBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                    new BottomBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                    new LeftBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                    new RightBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                    new InsideHorizontalBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 },
                    new InsideVerticalBorder() { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 4 }
                )
            );
            table.AppendChild(tblProp);

            TableRow headerRow = new TableRow();
            headers.Select(h => new TableCell(new Paragraph(new Run(new Text(h))))).ToList()
                   .ForEach(cell => headerRow.Append(cell));
            table.Append(headerRow);

            rows.Select(rowData =>
            {
                TableRow row = new TableRow();
                rowData.Select(cellData => new TableCell(new Paragraph(new Run(new Text(cellData))))).ToList()
                       .ForEach(cell => row.Append(cell));
                return row;
            }).ToList().ForEach(row => table.Append(row));

            _body.Append(table);
            _body.Append(new Paragraph(new Run(new Text(""))));

            var width = new TableWidth { Width = "5000", Type = TableWidthUnitValues.Pct };
            tblProp.AppendChild(width);
        }

        public void Dispose()
        {
            _wordDocument?.Dispose();
        }
    }
}