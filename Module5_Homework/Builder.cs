using System;

class Programka
{
    static void Main(string[] args)
    {
        ReportDirector director = new ReportDirector();
        
        Console.WriteLine("=== текстовый отчет ===");
        IReportBuilder textBuilder = new TextReportBuilder();
        director.ConstructReport(textBuilder);
        Report textReport = textBuilder.GetReport();
        textReport.Display();
        
        Console.WriteLine("\n=== html отчет ===");
        IReportBuilder htmlBuilder = new HtmlReportBuilder();
        director.ConstructReport(htmlBuilder);
        Report htmlReport = htmlBuilder.GetReport();
        htmlReport.Display();
        
        Console.WriteLine("\n=== xml отчет ===");
        IReportBuilder xmlBuilder = new XmlReportBuilder();
        director.ConstructReport(xmlBuilder);
        Report xmlReport = xmlBuilder.GetReport();
        xmlReport.Display();
    }
}

public class Report
{
    public string header { get; set; } = string.Empty;
    public string content { get; set; } = string.Empty;
    public string footer { get; set; } = string.Empty;
    
    public void Display()
    {
        Console.WriteLine(header);
        Console.WriteLine(content);
        Console.WriteLine(footer);
    }
}

public interface IReportBuilder
{
    void SetHeader(string header);
    void SetContent(string content);
    void SetFooter(string footer);
    Report GetReport();
}

public class TextReportBuilder : IReportBuilder
{
    private Report report = new Report();
    
    public void SetHeader(string header)
    {
        report.header = $"===== {header.ToUpper()} =====";
    }
    
    public void SetContent(string content)
    {
        report.content = content;
    }
    
    public void SetFooter(string footer)
    {
        report.footer = $"----- {footer} -----";
    }
    
    public Report GetReport()
    {
        return report;
    }
}

public class HtmlReportBuilder : IReportBuilder
{
    private Report report = new Report();
    
    public void SetHeader(string header)
    {
        report.header = $"<html><head><title>{header}</title></head><body><h1>{header}</h1>";
    }
    
    public void SetContent(string content)
    {
        report.content = $"<p>{content}</p>";
    }
    
    public void SetFooter(string footer)
    {
        report.footer = $"<footer>{footer}</footer></body></html>";
    }
    
    public Report GetReport()
    {
        return report;
    }
}

public class XmlReportBuilder : IReportBuilder
{
    private Report report = new Report();
    
    public void SetHeader(string header)
    {
        report.header = $"<?xml version=\"1.0\"?>\n<report>\n  <header>{header}</header>";
    }
    
    public void SetContent(string content)
    {
        report.content = $"  <content>{content}</content>";
    }
    
    public void SetFooter(string footer)
    {
        report.footer = $"  <footer>{footer}</footer>\n</report>";
    }
    
    public Report GetReport()
    {
        return report;
    }
}

public class ReportDirector
{
    public void ConstructReport(IReportBuilder builder)
    {
        builder.SetHeader("ежемесячный отчет");
        builder.SetContent("данные за ноябрь 2024: продажи выросли на 15%");
        builder.SetFooter("конец отчета");
    }
}