namespace Module08
{
    public class SalesReport : IReport
    {
        public string Generate()
        {
            return "Сатылым есебі:\nТауар 1 - 5000 тг\nТауар 2 - 7000 тг\nТауар 3 - 6500 тг";
        }
    }
}