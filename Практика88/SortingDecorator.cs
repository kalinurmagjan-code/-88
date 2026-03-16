namespace Module08
{
    public class SortingDecorator : ReportDecorator
    {
        private string criteria;

        public SortingDecorator(IReport report, string criteria) : base(report)
        {
            this.criteria = criteria;
        }

        public override string Generate()
        {
            return report.Generate() + "\nСұрыптау өлшемі: " + criteria;
        }
    }
}