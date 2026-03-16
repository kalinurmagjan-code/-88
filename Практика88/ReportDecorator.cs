namespace Module08
{
    public abstract class ReportDecorator : IReport
    {
        protected IReport report;

        public ReportDecorator(IReport report)
        {
            this.report = report;
        }

        public virtual string Generate()
        {
            return report.Generate();
        }
    }
}