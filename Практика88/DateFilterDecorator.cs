namespace Module08
{
    public class DateFilterDecorator : ReportDecorator
    {
        private string dateRange;

        public DateFilterDecorator(IReport report, string dateRange) : base(report)
        {
            this.dateRange = dateRange;
        }

        public override string Generate()
        {
            return report.Generate() + "\nКүн бойынша сүзгі: " + dateRange;
        }
    }
}