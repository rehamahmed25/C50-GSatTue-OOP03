using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP03
{
    internal class InternationalShipment : Shipment
    {
        private string DestinationCountry;
        private decimal CustomsFee;

        public InternationalShipment()
        {

        }

        public InternationalShipment(string TrackingCode, string Description,
            double Weight, decimal DeliveryFee, DeliveryAddress destination,
            string DestinationCountry, decimal CustomsFee)
            : base(TrackingCode, Description, Weight, DeliveryFee, destination)
        {
            this.DestinationCountry = DestinationCountry;
            this.CustomsFee = CustomsFee;
        }

        public string DestinationCountryProperty
        {
            get { return DestinationCountry; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Invalid");

                DestinationCountry = value;
            }
        }

        public decimal CustomsFeeProperty
        {
            get { return CustomsFee; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Invalid");
                CustomsFee = value;
            }
        }

        public override decimal EstimatedCost
        {
            get
            {
                return base.EstimatedCost + CustomsFee;
            }
        }

        public override string PrintShipment()
        {
            return "International Shipment" +base.PrintShipment() + "Destination Country: " + DestinationCountry +"Customs Fee: " + CustomsFee;
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("report");
        }
    }
}
