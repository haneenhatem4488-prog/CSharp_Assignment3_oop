using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment5__
{
    internal class StandardShipment : Shipment
    {
        public StandardShipment(string code,string shipmentDescription,
            decimal shipmentWeight,
            decimal fee,
            DeliveryAddress address 
            ) : base(code, shipmentDescription, shipmentWeight,
                fee , address)
        {
        }
        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            base.PrintShipment();
        }
    }
}
