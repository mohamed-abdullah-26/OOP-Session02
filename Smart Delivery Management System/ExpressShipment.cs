using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session02.Smart_Delivery_Management_System
{
    internal class ExpressShipment:Shipment
    {


       
        
        private decimal ExtraFee;
        public decimal extraFee
        {
            get { return ExtraFee; }
            set {
                if (value > 0)
                    ExtraFee = value;
                else {
                    throw new ArgumentException("Extra fee must be greater than zero.");
                }




            }
        }

        public override decimal EstimatedCost()
        {
            return base.EstimatedCost() + ExtraFee;
        }
        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }
    }
}
