using System;

namespace Module08
{
    public class InternalDeliveryService : IInternalDeliveryService
    {
        public void DeliverOrder(string orderId)
        {
            Console.WriteLine("Ішкі жеткізу қызметі тапсырысты жеткізіп жатыр: " + orderId);
        }

        public string GetDeliveryStatus(string orderId)
        {
            return "Күйі: ішкі қызмет арқылы жеткізіліп жатыр";
        }

        public double CalculateDeliveryCost(string orderId)
        {
            return 1000;
        }
    }
}