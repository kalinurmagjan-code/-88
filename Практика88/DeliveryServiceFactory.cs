using System;

namespace Module08
{
    public static class DeliveryServiceFactory
    {
        public static IInternalDeliveryService CreateService(string type)
        {
            switch (type)
            {
                case "Ішкі":
                    return new InternalDeliveryService();
                case "A":
                    return new LogisticsAdapterA();
                case "B":
                    return new LogisticsAdapterB();
                case "C":
                    return new LogisticsAdapterC();
                default:
                    throw new Exception("Белгісіз жеткізу қызметі");
            }
        }
    }
}