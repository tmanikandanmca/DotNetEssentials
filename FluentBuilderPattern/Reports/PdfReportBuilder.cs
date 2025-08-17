using BuilderDesignPattern;

namespace fluentBuilderPattern.Reports;

public class PdfReportBuilder
{
    private readonly Report _report = new();

    public PdfReportBuilder SetHeader(string header)
    {
        _report.ReportHeader = header;
        return this;
    }

    public PdfReportBuilder SetContent(string content)
    {
        _report.ReportContent = content;
        return this;
    }

    public PdfReportBuilder SetFooter(string footer)
    {
        _report.ReportFooter = footer;
        return this;
    }

    public Report Build()
    {
        _report.ReportType = "PDF";
        return _report;
    }

}