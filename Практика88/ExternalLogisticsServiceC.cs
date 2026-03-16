using System;

namespace Module08
{
    public class ExternalLogisticsServiceC
    {
        public void StartDelivery(string code)
        {
            Console.WriteLine("C логистикасы жеткізуді бастады: " + code);
        }

        public string GetStatusByCode(string code)
        {
            return "Күйі: C қызметінде жеткізуге дайын";
        }

        public double CountPrice(string code)
        {
            return 2000;
        }
    }
}