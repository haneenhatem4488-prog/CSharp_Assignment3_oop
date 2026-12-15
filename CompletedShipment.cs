using Assignment5__;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment6__
{
    internal sealed class CompletedShipment:Shipment
    {
        public CompletedShipment (
            string code , string description , decimal weight,
            decimal fee , DeliveryAddress address)
            :base(code, description , weight , fee , address) 
        {
        }
    }
}
