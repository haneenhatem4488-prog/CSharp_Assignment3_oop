using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment5__
{
    internal class ExpressShipment : Shipment
    {
        private decimal extraFee;
        public decimal ExtraaFee
        {
            get { return extraFee; }
            set
            {
                if (value >= 0)
                    extraFee = value;
            }
        }
        
        public virtual decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraaFee;
            }
        }
        public ExpressShipment(
            string code, string shipmentDescription,
            decimal shipmentWeight, decimal fee ,
            DeliveryAddress address,decimal extraFee
            ):base(code,shipmentDescription,shipmentWeight,fee, address)
        {
            ExtraaFee = extraFee;
        }
        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            base.PrintShipment();
            Console.WriteLine("Extra Fee: "+ ExtraaFee);
        }
    }
        
}
