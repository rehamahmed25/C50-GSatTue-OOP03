using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP03
{
    internal class StandardShipment : Shipment
    {

        public StandardShipment()
        {

        }

        public StandardShipment(string TrackingCode, string Description,
            double Weight, decimal DeliveryFee, DeliveryAddress destination)
            : base(TrackingCode, Description, Weight, DeliveryFee, destination)
        {

        }

        public override string PrintShipment()
        {
            return "Standard Shipment" + base.PrintShipment();
        }
    }
}
