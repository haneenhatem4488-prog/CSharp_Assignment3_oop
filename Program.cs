
using Assignment6__;
using System;

namespace Assignment5__
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // a. Create a Deriver
            Driver driver = new Driver(
                1,
                "Ahmed Ali",
                "01012345678"
                );
            //b. ctreate a delivery center 
            DeliveryCenter center = new DeliveryCenter("Cairo Center");

            //c. Assign the driver to the delivery center
            center.CenterDriver = driver;
            Console.WriteLine("Center : " + center.CenterName);
            Console.WriteLine("Driver : " + center.CenterDriver?.FullName);
            Console.WriteLine("Phone : " + center.CenterDriver?.PhoneNumber);

            Console.WriteLine("\n===================================");

            // Create a DeliveryAddress 
            DeliveryAddress address = new DeliveryAddress(
                "Cairo", "Nasr city ", 5);

            /// d. Create one StandardShipment
            StandardShipment standard = new StandardShipment(
                "SH001",
                "Laptop",
                3m,
                80m,
                address
            );

            // e. Create one ExpressShipment
            ExpressShipment express = new ExpressShipment(
                "SH002",
                "Mobile Phone",
                2m,
                60m,
                address,
                30m
            );

            // f. Create one InternationalShipment
            InternationalShipment international = new InternationalShipment(
                "SH003",
                "Television",
                8m,
                120m,
                address,
                "Germany",
                100m
            );

            // g. Add all shipments to the DeliveryCenter
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            // h. Print all shipments
            Console.WriteLine("\nAll Shipments:");
            center.PrintAllShipments();

            // i. Call DeliveryHelper for each shipment
            Console.WriteLine("\nUsing DeliveryHelper:");

            DeliveryHelper.PrintShipmentDetails(standard);
            DeliveryHelper.PrintShipmentDetails(express);
            DeliveryHelper.PrintShipmentDetails(international);

            // j. Demonstrate both versions of UpdateWeight()

            Console.WriteLine("Updating Weight... Original Weight : "
                  + standard.Weight + " KG");

            standard.UpdateWeight(5m);

            Console.WriteLine("Updated Weight : "
                + standard.Weight + " KG");

            standard.UpdateWeight(5m, 0.5m);

            Console.WriteLine("Updated Weight After Packing : "
                + standard.Weight + " KG");
            // k. Build a Shipment[] holding mixed types
            Shipment[] mixedShipments =
            {
                standard,
                express,
                international
            };

            Console.WriteLine("\nPrinting Mixed Shipments:");

            for (int i = 0; i < mixedShipments.Length; i++)
            {
                mixedShipments[i].PrintShipment();
                Console.WriteLine("--------------------");
            }

            // l. Demonstrate Sealed Class
            CompletedShipment completed = new CompletedShipment(
                "CO101",
                "Documents",
                1m,
                40m,
                address
            );

            completed.PrintShipment();

            // CompletedShipment is sealed.
            // another class cannot inherit from it.

            // Demonstrate Sealed Method
            PriorityInternationalShipment priority =
                new PriorityInternationalShipment(
                    "PI101",
                    "Tablet",
                    3m,
                    60m,
                    address,
                    "France",
                    25m
                );

            priority.GenerateCustomsReport();

            // GenerateCustomsReport() is sealed override in
            // PriorityInternationalShipment.
            // Therefore, a further derived class cannot override it again.
        }
    }
}
