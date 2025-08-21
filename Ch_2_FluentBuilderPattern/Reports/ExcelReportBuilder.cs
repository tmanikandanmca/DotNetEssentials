 

using BuilderDesignPattern;
 

public class ExcelReportBuilder

{
    private readonly Report _report = new();

    public ExcelReportBuilder SetHeader(string header)
    {
        _report.ReportHeader = header;
        return this;
    }

    public ExcelReportBuilder SetContent(string content)
    {
        _report.ReportContent = content;
        return this;
    }

    public ExcelReportBuilder SetFooter(string footer)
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