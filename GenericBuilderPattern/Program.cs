using BuilderDesignPattern;
using GenericBuilderPattern;

internal static class Program
{
    private static void Main(string[] args)
    {
   
        var excalReport= new GenericBuilder<Report>()
            .Set(report => report.ReportType = "Excel")
            .Set(report => report.ReportHeader = "Excel Header")
            .Set(report => report.ReportContent = "Excel Content")
            .Set(report => report.ReportFooter = "Excel Footer")
            .Build();
        
        excalReport.DisplayReport();
 
    }
}