using System;

namespace Module08
{
    public class LogisticsAdapterA : IInternalDeliveryService
    {
        private ExternalLogisticsServiceA serviceA = new ExternalLogisticsServiceA();

        public void DeliverOrder(string orderId)
        {
            try
            {
                int id = int.Parse(orderId);
                Console.WriteLine("[Лог] A адаптері арқылы жеткізу басталды");
                serviceA.ShipItem(id);
            }
            catch
            {
                Console.WriteLine("[Қате] A қызметіне тапсырыс жіберілмеді");
            }
        }

        public string GetDeliveryStatus(string orderId)
        {
            try
            {
                int id = int.Parse(orderId);
                return serviceA.TrackShipment(id);
            }
            catch
            {
                return "[Қате] A қызметінен күйін алу мүмкін болмады";
            }
        }

        public double CalculateDeliveryCost(string orderId)
        {
            try
            {
                int id = int.Parse(orderId);
                return serviceA.GetPrice(id);
            }
            catch
            {
                return 0;
            }
        }
    }
}