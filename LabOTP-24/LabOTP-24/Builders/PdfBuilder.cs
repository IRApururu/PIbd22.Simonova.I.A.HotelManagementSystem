using MigraDocCore.DocumentObjectModel;
using MigraDocCore.DocumentObjectModel.Shapes.Charts;
using MigraDocCore.Rendering;

namespace LabOTP_24.Builders;

public class PdfBuilder
{
    private Document _document;

    public PdfBuilder()
    {
        System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
        _document = new Document();
    }

    public PdfBuilder AddHeader(string text)
    {
        var section = _document.AddSection();
        var paragraph = section.AddParagraph(text);
        paragraph.Format.Font.Bold = true;
        paragraph.Format.Font.Size = 16;
        return this;
    }

    public PdfBuilder AddPieChart(string title, List<(string Label, double Value)> data)
    {
        var section = _document.LastSection;

        var chart = section.AddChart(ChartType.Pie2D);

        chart.Width = Unit.FromCentimeter(16);
        chart.Height = Unit.FromCentimeter(10);

        var series = chart.SeriesCollection.AddSeries();
        series.Add(data.Select(x => x.Value).ToArray());

        var xSeries = chart.XValues.AddXSeries();
        xSeries.Add(data.Select(x => x.Label).ToArray());

        chart.DataLabel.Type = DataLabelType.Percent;
        chart.DataLabel.Position = DataLabelPosition.OutsideEnd;

        chart.TopArea.AddParagraph(title);
        chart.TopArea.AddLegend();

        return this;
    }

    public void Build(string filePath)
    {
        PdfDocumentRenderer renderer = new PdfDocumentRenderer(true);
        renderer.Document = _document;
        renderer.RenderDocument();
        renderer.PdfDocument.Save(filePath);
    }
}