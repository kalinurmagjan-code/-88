using System;

namespace Module08
{
    public class ExternalLogisticsServiceB
    {
        public void SendPackage(string packageInfo)
        {
            Console.WriteLine("B логистикасы сәлемдемені жіберді: " + packageInfo);
        }

        public string CheckPackageStatus(string trackingCode)
        {
            return "Күйі: B қызметінде сұрыптаудан өтті";
        }

        public double DeliveryPrice(string trackingCode)
        {
            return 1800;
        }
    }
}