using System;
using System.Collections.Generic;
using System.Text;

namespace oop_333
{
    #region 8 - Sealed Class (CompletedShipment)

    // 'sealed' class: nothing can inherit from CompletedShipment.
    public sealed class CompletedShipment : Shipment
    {
        public override string ShipmentType => "Completed Shipment";

        public CompletedShipment(string trackingCode, string description, double weight, double deliveryFee,
                                 string street = "Unknown", string city = "Unknown")
            : base(trackingCode, description, weight, deliveryFee, street, city)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Completed Shipment");
            Console.WriteLine();
            PrintBaseFields();
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    // class ArchivedShipment : CompletedShipment { }   // ERROR: cannot derive from sealed type 'CompletedShipment'

    #endregion
}
