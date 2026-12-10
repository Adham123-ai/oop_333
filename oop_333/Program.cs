namespace oop_333
{
    using System;
    {
        #region 10 - Main

        internal class Program
        {
            static void Main(string[] args)
            {
                // a. Create a Driver.
                Driver driver = new Driver(1, "Ahmed Mohamed", "01000000000");

                // b. Create a DeliveryCenter.
                DeliveryCenter center = new DeliveryCenter();

                // c. Assign the Driver to the DeliveryCenter.
                center.Driver = driver;

                // d. Create one StandardShipment.
                StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80, "Tahrir St", "Cairo");

                // e. Create one ExpressShipment.
                ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, 30, "Nasr City St", "Cairo");

                // f. Create one InternationalShipment.
                InternationalShipment international = new InternationalShipment("SH003", "Television", 8, 120, "Germany", 100, "Main St", "Berlin");

                // g. Add all shipments to the DeliveryCenter.
                center.AddShipment(standard);
                center.AddShipment(express);
                center.AddShipment(international);

                // h. Print all shipments using PrintAllShipments().
                center.PrintAllShipments();
                Console.WriteLine("==========================================");

                // i. Call DeliveryHelper.PrintShipmentDetails() for each shipment.
                Console.WriteLine();
                Console.WriteLine("Printing Using DeliveryHelper...");
                Console.WriteLine();
                DeliveryHelper.PrintShipmentDetails(standard);
                Console.WriteLine();
                DeliveryHelper.PrintShipmentDetails(express);
                Console.WriteLine();
                DeliveryHelper.PrintShipmentDetails(international);
                Console.WriteLine();
                Console.WriteLine("==========================================");

                // j. Demonstrate both versions of UpdateWeight().
                Console.WriteLine();
                Console.WriteLine("Updating Weight...");
                Console.WriteLine();
                Console.WriteLine($"Original Weight : {standard.Weight} KG");
                standard.UpdateWeight(5);
                Console.WriteLine($"Updated Weight : {standard.Weight} KG");
                standard.UpdateWeight(5, 0.5);
                Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG");
                Console.WriteLine("==========================================");

                // k. Build a Shipment[] holding mixed types and print all of them in a loop.
                Console.WriteLine();
                Console.WriteLine("Printing Using Shipment[]...");
                Shipment[] mixed = { standard, express, international };
                foreach (Shipment s in mixed)
                {
                    Console.WriteLine();
                    s.PrintShipment(); // dynamic binding
                }
                Console.WriteLine();
                Console.WriteLine("==========================================");

                // l. Demonstrate the sealed class and sealed method.
                Console.WriteLine();
                CompletedShipment completed = new CompletedShipment("SH004", "Books", 1, 20);
                completed.PrintShipment();

                PriorityInternationalShipment priority =
                    new PriorityInternationalShipment("SH005", "Medicine", 2, 150, "France", 50);
                priority.GenerateCustomsReport();

                // class X : CompletedShipment { }                       // ERROR: sealed class cannot be inherited
                // class Y : PriorityInternationalShipment {
                //     public override void GenerateCustomsReport() { }  // ERROR: sealed method cannot be overridden
                // }
            }
        }

        #endregion
    }
