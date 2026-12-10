using System;
using System.Collections.Generic;
using System.Text;

namespace oop_333
{
    #region 9 - Sealed Method (PriorityInternationalShipment)

    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, double weight, double deliveryFee,
                                             string destinationCountry, double customsFee,
                                             string street = "Unknown", string city = "Unknown")
            : base(trackingCode, description, weight, deliveryFee, destinationCountry, customsFee, street, city)
        {
        }

        // 'sealed override': no class inheriting from this one can override this method again.
        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"[PRIORITY] Customs report for {TrackingCode} -> {DestinationCountry}");
        }
    }

    #endregion
}
