using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP03
{
    internal class ExpressShipment : Shipment
    {
        private decimal ExtraFee;

        public ExpressShipment()
        {

        }

        public ExpressShipment(string TrackingCode, string Description,
            double Weight, decimal DeliveryFee, DeliveryAddress destination,
            decimal ExtraFee)
            : base(TrackingCode, Description, Weight, DeliveryFee, destination)
        {
            this.ExtraFee = ExtraFee;
        }
        public override string PrintShipment()
        {
            return "Extra Fee: " + ExtraFee + base.PrintShipment();
        }

        public decimal ExtraFeeProperty
        {
            get { return ExtraFee; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Invalid");
                ExtraFee = value;}
        }

        public override decimal EstimatedCost
        {
            get
            { return base.EstimatedCost + ExtraFee;
            }
        }

       
    }
}
