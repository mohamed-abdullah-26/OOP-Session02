using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session02.Smart_Delivery_Management_System
{
    internal class InternationalShipment:Shipment
    {
      
        private string DestinationCountry;
        private decimal CustomsFee;
        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
                 : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public string destinationCountry
        {
            get { return DestinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    DestinationCountry = value;
                else
                {
                    throw new ArgumentException("Destination country cannot be empty.");
                }
            }
        }
        public decimal customsFee
        {
            get { return CustomsFee; }
            set
            {
                if (value > 0)
                    CustomsFee = value;
                else
                {
                    throw new ArgumentException("Customs fee must be greater than zero.");
                }
            }
        }
        public override decimal EstimatedCost ()
        {
           return DeliveryFee + (Weight * 5m) + CustomsFee;

        }
        public override void printShipmentDetails()
        {
            Console.WriteLine("International Shipment");
            base.printShipmentDetails();
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: ${CustomsFee}");
        }



    }
}