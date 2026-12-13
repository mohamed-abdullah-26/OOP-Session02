using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session02.Smart_Delivery_Management_System
{
    internal class DeliveryAddress
    {
        public string city;
        public string street;
        public int buildingNumber;
        public DeliveryAddress(string c, string s, int b)
        {
            city = c;
            street = s;
            buildingNumber = b;
        }
        public string GetFullAddress()
        {
            return $"{buildingNumber} {street}, {city}";
        }
    }
}
