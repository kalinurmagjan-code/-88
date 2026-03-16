using System;

namespace Module08
{
    public class LogisticsAdapterC : IInternalDeliveryService
    {
        private ExternalLogisticsServiceC serviceC = new ExternalLogisticsServiceC();

        public void DeliverOrder(string orderId)
        {
            try
            {
                Console.WriteLine("[Лог] C адаптері арқылы жеткізу басталды");
                serviceC.StartDelivery(orderId);
            }
            catch
            {
                Console.WriteLine("[Қате] C қызметіне тапсырыс жіберілмеді");
            }
        }

        public string GetDeliveryStatus(string orderId)
        {
            try
            {
                return serviceC.GetStatusByCode(orderId);
            }
            catch
            {
                return "[Қате] C қызметінен күйін алу мүмкін болмады";
            }
        }

        public double CalculateDeliveryCost(string orderId)
        {
            try
            {
                return serviceC.CountPrice(orderId);
            }
            catch
            {
                return 0;
            }
        }
    }
}