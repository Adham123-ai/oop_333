using System;
using System.Collections.Generic;
using System.Text;

namespace oop_333

{
    #region 2/3/4 - StandardShipment (chaining + inherited cost + override Print)

    public class StandardShipment : Shipment
    {
        public override string ShipmentType => "Standard Shipment";

        public StandardShipment(string trackingCode, string description, double weight, double deliveryFee,
                                string street = "Unknown", string city = "Unknown")
            : base(trackingCode, description, weight, deliveryFee, street, city)
        {
        }

        // EstimatedCost is NOT overridden: uses the inherited calculation.

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine();
            PrintBaseFields();
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    #endregion
}

