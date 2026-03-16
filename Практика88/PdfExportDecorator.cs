namespace Module08
{
    public class PdfExportDecorator : ReportDecorator
    {
        public PdfExportDecorator(IReport report) : base(report)
        {
        }

        public override string Generate()
        {
            return report.Generate() + "\nPDF форматына экспортталды";
        }
    }
}