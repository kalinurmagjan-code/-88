using System;

namespace Module08
{
    public class LogisticsAdapterB : IInternalDeliveryService
    {
        private ExternalLogisticsServiceB serviceB = new ExternalLogisticsServiceB();

        public void DeliverOrder(string orderId)
        {
            try
            {
                Console.WriteLine("[Лог] B адаптері арқылы жеткізу басталды");
                serviceB.SendPackage("Тапсырыс №" + orderId);
            }
            catch
            {
                Console.WriteLine("[Қате] B қызметіне тапсырыс жіберілмеді");
            }
        }

        public string GetDeliveryStatus(string orderId)
        {
            try
            {
                return serviceB.CheckPackageStatus(orderId);
            }
            catch
            {
                return "[Қате] B қызметінен күйін алу мүмкін болмады";
            }
        }

        public double CalculateDeliveryCost(string orderId)
        {
            try
            {
                return serviceB.DeliveryPrice(orderId);
            }
            catch
            {
                return 0;
            }
        }
    }
}