
using fluentBuilderPattern.Reports;

namespace FluentBuilderPattern;

internal static class Program
{
    private static void Main(string[] args)
    {
      
        var pdfReport = new PdfReportBuilder()
            .SetHeader("PDF Header")
            .SetContent("PDF Content")
            .SetFooter("PDF Footer")
            .Build();
        
        pdfReport.DisplayReport();

        var excelReport = new ExcelReportBuilder()
            .SetHeader("Excel Header")
            .SetContent("Excel Content")
            .SetFooter("Excel Footer")
            .Build();
        
        excelReport.DisplayReport();
    }
}