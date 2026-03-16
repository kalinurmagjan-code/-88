using System;
using System.Text;

namespace Module08
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("====================================");
            Console.WriteLine("      ДЕКОРАТОР: ЕСЕП БЕРУЛЕР");
            Console.WriteLine("====================================\n");

            IReport report = new SalesReport();
            report = new DateFilterDecorator(report, "01.01.2025 - 10.01.2025");
            report = new SortingDecorator(report, "Сату сомасы");
            report = new CsvExportDecorator(report);

            Console.WriteLine(report.Generate());

            Console.WriteLine("\n------------------------------------\n");

            IReport userReport = new UserReport();
            userReport = new UserTypeFilterDecorator(userReport, "Белсенді қолданушылар");
            userReport = new PdfExportDecorator(userReport);

            Console.WriteLine(userReport.Generate());

            Console.WriteLine("\n====================================");
            Console.WriteLine("      АДАПТЕР: ЖЕТКІЗУ ҚЫЗМЕТІ");
            Console.WriteLine("====================================\n");

            IInternalDeliveryService service;

            service = DeliveryServiceFactory.CreateService("Ішкі");
            service.DeliverOrder("1001");
            Console.WriteLine(service.GetDeliveryStatus("1001"));
            Console.WriteLine("Жеткізу құны: " + service.CalculateDeliveryCost("1001") + " тг\n");

            service = DeliveryServiceFactory.CreateService("A");
            service.DeliverOrder("1002");
            Console.WriteLine(service.GetDeliveryStatus("1002"));
            Console.WriteLine("Жеткізу құны: " + service.CalculateDeliveryCost("1002") + " тг\n");

            service = DeliveryServiceFactory.CreateService("B");
            service.DeliverOrder("1003");
            Console.WriteLine(service.GetDeliveryStatus("1003"));
            Console.WriteLine("Жеткізу құны: " + service.CalculateDeliveryCost("1003") + " тг\n");

            service = DeliveryServiceFactory.CreateService("C");
            service.DeliverOrder("1004");
            Console.WriteLine(service.GetDeliveryStatus("1004"));
            Console.WriteLine("Жеткізу құны: " + service.CalculateDeliveryCost("1004") + " тг\n");

            Console.WriteLine("Бағдарлама аяқталды.");
        }
    }
}