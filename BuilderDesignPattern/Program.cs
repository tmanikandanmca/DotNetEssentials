using BuilderDesignPattern.Reports;

namespace BuilderDesignPattern;

internal static class Program
{
    private static void Main(string[] args)
    {
        IReportBuilder excelBuilder = new ExcelReportBuilder();
        
        

        excelBuilder.SetHeader("Excel Header");
        excelBuilder.SetContent("Excel Content");
        excelBuilder.SetFooter("Excel Footer");
        excelBuilder.GetReport().DisplayReport();
        
        Console.WriteLine();

        IReportBuilder pdfBuilder = new PdfReportBuilder(); 
        pdfBuilder.SetHeader("PDF Header"); 
        pdfBuilder.SetContent("PDF Content"); 
        pdfBuilder.SetFooter("PDF Footer");
        pdfBuilder.GetReport().DisplayReport(); 

        /// with Director

        
        Console.WriteLine("With Director \n" );
        var director = new ReportDirector(excelBuilder);
        director.GetReport("Excel Header", "Excel Content", "Excel Footer").DisplayReport();
        
        Console.WriteLine();
        
        director = new ReportDirector(pdfBuilder);
        director.GetReport("PDF Header", "PDF Content", "PDF Footer").DisplayReport();
        
    }
}

