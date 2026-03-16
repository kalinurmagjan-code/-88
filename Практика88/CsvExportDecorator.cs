namespace Module08
{
    public class CsvExportDecorator : ReportDecorator
    {
        public CsvExportDecorator(IReport report) : base(report)
        {
        }

        public override string Generate()
        {
            return report.Generate() + "\nCSV форматына экспортталды";
        }
    }
}