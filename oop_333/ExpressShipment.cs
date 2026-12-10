using System;
using System.Collections.Generic;
using System.Text;

namespace oop_333
{
    #region 2/3/4 - ExpressShipment (chaining + override cost + override Print)

    public class ExpressShipment : Shipment
    {
        public double ExtraFee { get; set; }

        public override string ShipmentType => "Express Shipment";

        public ExpressShipment(string trackingCode, string description, double weight, double deliveryFee,
                               double extraFee, string street = "Unknown", string city = "Unknown")
            : base(trackingCode, description, weight, deliveryFee, street, city)
        {
            ExtraFee = extraFee;
        }

        public override double EstimatedCost => DeliveryFee + (Weight * 5) + ExtraFee;

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine();
            PrintBaseFields();
            Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    #endregion
}
