using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment5__
{
    internal class Shipment
    {
        //private fields
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        
        //properties 
        public string TrackingCode
        {
            get { return trackingCode; }
        }
        public string Description
        {
            get { return description; }
            set
            {
                if(!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }
        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }
        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if(value > 0)
                    deliveryFee = value;
            }
        }
        public DeliveryAddress Destination { get; set; }
        
        //First Constructor 
        public Shipment(string code)
        {
            trackingCode = "";
            if(!string.IsNullOrWhiteSpace(code))
                trackingCode += code;

            description = "UnKnown";
            weight = 1;
            deliveryFee = 50;
            Destination = default;
        }
        //Second Constructor
        public Shipment(string code,string shipmentDescription,
            decimal shipmentWeight,decimal fee,DeliveryAddress address)
        {
            trackingCode = "";
            description = "unknown";
            weight = 1;
            deliveryFee = 50;

            if (!string.IsNullOrWhiteSpace(code))
                trackingCode = code;
            Description = shipmentDescription;
            weight = shipmentWeight;
            deliveryFee = fee;
            Destination = address;
        }
        //Update DeliveryFee
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }
        public void UpdateWeight(decimal newWeight)
        {
            if(newWeight >0)
                weight = newWeight;
        }
        public void UpdateWeight(decimal newWeight,decimal extraPackingWeight)
        {
            if( newWeight>0 && extraPackingWeight >=0)
                weight = newWeight+ extraPackingWeight;
        }
        public virtual decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (weight*5);
            }
        }
        public virtual void PrintShipment()
        {
            Console.WriteLine("Tracking Code : " + TrackingCode);
            Console.WriteLine("Description : " + Description);
            Console.WriteLine("Weight : " + Weight + " KG");
            Console.WriteLine("Delivery Fee : " + DeliveryFee + " EGP");
            Console.WriteLine("Estimated Cost : " + EstimatedCost + " EGP");
        }
    }
}
