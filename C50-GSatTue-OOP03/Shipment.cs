using System;
using System.Collections.Generic;
using System.Text;

namespace C50_GSatTue_OOP03
{
    internal class Shipment
    {
        private string TrackingCode;
        private string Description;
        private double Weight;
        private decimal DeliveryFee;

        public DeliveryAddress destination;

        public Shipment()
        {

        }

        public Shipment(string TrackingCode)
        {
            this.TrackingCode = TrackingCode;
            Description = Description;
            Weight = Weight;
            DeliveryFee = DeliveryFee;
            destination = destination;
        }

        public Shipment(string TrackingCode, string Description,
            double Weight, decimal DeliveryFee, DeliveryAddress destination)
        {
            this.TrackingCode = TrackingCode;
            this.Description = Description;
            this.Weight = Weight;
            this.DeliveryFee = DeliveryFee;
            this.destination = destination;
        }

        public double UpdateDeliveryFee(decimal newFee)
        {
            if (DeliveryFee > 0)
            {
                DeliveryFee += newFee;
                return (double)DeliveryFee;
            }
        }


        public void UpdateWeight(double newweight)
        {
            Weight = newweight;
        }

        public void UpdateWeight(double newweight, double packingweight)
        {
            Weight = newweight + packingweight;
        }

    

        public virtual string PrintShipment()
        {
            return "TrackingCode: " + TrackingCode + "Description: " + Description +
             "Weight: " + Weight +"Delivery Fee: " + DeliveryFee +
                   "Estimated Cost: " + EstimatedCost;
        }


        public virtual decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (decimal)(Weight * 5);
            }
        }

       
    }
}