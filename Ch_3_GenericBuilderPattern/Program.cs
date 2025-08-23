using BuilderDesignPattern;

namespace GenericBuilderPattern;

internal static class Program
{
    private static void Main()
    {
   
        var excelReport= new GenericBuilder<Report>()
            .Set(report => report.ReportType = "Excel")
            .Set(report => report.ReportHeader = "Excel Header")
            .Set(report => report.ReportContent = "Excel Content")
            .Set(report => report.ReportFooter = "Excel Footer")
            .Build();
        
        excelReport.DisplayReport();
 
    }
}