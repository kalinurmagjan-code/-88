using System;

namespace Module08
{
    public class ExternalLogisticsServiceA
    {
        public void ShipItem(int itemId)
        {
            Console.WriteLine("A логистикасы тауарды жөнелтті: " + itemId);
        }

        public string TrackShipment(int shipmentId)
        {
            return "Күйі: A қызметінде жолда";
        }

        public double GetPrice(int itemId)
        {
            return 1500;
        }
    }
}