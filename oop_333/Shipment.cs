using System;
using System.Collections.Generic;
using System.Text;

namespace oop_333


{
    #region 1 - Shipment (virtual members + UpdateWeight overloading) + 2 - Constructor chaining base

    public class Shipment
    {
        public string TrackingCode { get; set; }
        public string Description { get; set; }
        public double Weight { get; private set; }
        public double DeliveryFee { get; set; }

        // Composition: the shipment creates and owns its address.
        public DeliveryAddress Address { get; }

        public virtual string ShipmentType => "Shipment";

        // Virtual so each derived class can calculate its own cost.
        public virtual double EstimatedCost => DeliveryFee + (Weight * 5);

        public Shipment(string trackingCode, string description, double weight, double deliveryFee,
                        string street = "Unknown", string city = "Unknown")
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Address = new DeliveryAddress(street, city);
        }

        // Overload 1: updates the weight.
        public void UpdateWeight(double newWeight)
        {
            Weight = newWeight;
        }

        // Overload 2: updates the weight after adding the extra packing weight.
        public void UpdateWeight(double newWeight, double extraPackingWeight)
        {
            Weight = newWeight + extraPackingWeight;
        }

        // Prints the fields shared by all shipments (without estimated cost).
        protected void PrintBaseFields()
        {
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
        }

        // Virtual so every child class can override it.
        public virtual void PrintShipment()
        {
            PrintBaseFields();
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    #endregion
}
