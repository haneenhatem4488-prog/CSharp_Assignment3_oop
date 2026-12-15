using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment5__
{
    internal class InternationalShipment : Shipment
    {
        private string destinationCountry;
        private decimal customsFee;
        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
            }
        }
        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value > 0)
                    customsFee = value;
            }
        }
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }
        public InternationalShipment(string code,
            string shipmentDescription, decimal shipmentWeight,
            decimal fee, DeliveryAddress adress, string country,
            decimal customFee) : base(code, shipmentDescription,
                shipmentWeight, fee,adress)
        {
            DestinationCountry = country;
            CustomsFee = customFee;
        }
        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            base.PrintShipment();
            Console.WriteLine("Destination Country :"+DestinationCountry);
            Console.WriteLine("Custom Fee: "+CustomsFee);
        }
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("Customs Report");
            Console.WriteLine("Tracking Code: " + TrackingCode);
            Console.WriteLine("Destination Country: " + DestinationCountry);
            Console.WriteLine("Customs Fee: " + CustomsFee);
        }

    }
}
