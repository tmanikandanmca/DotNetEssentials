namespace BuilderDesignPattern;

public class ReportDirector(IReportBuilder builder)
{
    public Report GetReport(string header, string content, string footer)
    {
        builder.SetHeader(header);
        builder.SetContent(content);
        builder.SetFooter(footer);
        return builder.GetReport();
    }
}