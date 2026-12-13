using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session02.Smart_Delivery_Management_System
{
    internal class StandardShipment:Shipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override void printShipmentDetails()
        {
            Console.WriteLine("Standard Shipment");
            base.printShipmentDetails();
        }
    }
}
