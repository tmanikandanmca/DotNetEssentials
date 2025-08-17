using BuilderDesignPattern;

namespace fluentBuilderPattern;

public interface IReportBuilder
{
    Report SetHeader(string header);
    Report SetContent( string content);
    Report SetFooter( string footer);
    Report GetReport();
}