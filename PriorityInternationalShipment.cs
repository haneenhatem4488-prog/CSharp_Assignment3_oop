using Assignment5__;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment6__
{
    internal class PriorityInternationalShipment:InternationalShipment
    {
        public PriorityInternationalShipment(
            string code,
            string description,
            decimal weight,
            decimal fee,
            DeliveryAddress address,
           string country,decimal customs )
            :base(code, description , weight ,fee, address , country , customs )
        {
        }
        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("Priority International Customs Report");
            Console.WriteLine("Tracking Code: " + TrackingCode);
            Console.WriteLine("Destination Country: " + DestinationCountry);
            Console.WriteLine("Customs Fee: " + CustomsFee);
            Console.WriteLine("Priority Shipment");
        }
    }
}
