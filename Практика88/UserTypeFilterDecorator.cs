namespace Module08
{
    public class UserTypeFilterDecorator : ReportDecorator
    {
        private string userType;

        public UserTypeFilterDecorator(IReport report, string userType) : base(report)
        {
            this.userType = userType;
        }

        public override string Generate()
        {
            return report.Generate() + "\nҚолданушы түрі бойынша сүзгі: " + userType;
        }
    }
}