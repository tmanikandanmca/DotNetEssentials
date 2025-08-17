namespace BuilderDesignPattern.Reports;

public class ExcelReportBuilder : IReportBuilder
{
    private readonly Report _report = new();
    public void SetHeader(string header) => _report.ReportHeader = header;

    public void SetContent(string content) => _report.ReportContent = content;

    public void SetFooter(string footer) => _report.ReportFooter = footer;
    public Report GetReport()
    {
        _report.ReportType = "Excel";
        return _report;
    }
}