namespace Module08
{
    public interface IInternalDeliveryService
    {
        void DeliverOrder(string orderId);
        string GetDeliveryStatus(string orderId);
        double CalculateDeliveryCost(string orderId);
    }
}