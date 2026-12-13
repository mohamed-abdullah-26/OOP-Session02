using System;

namespace OOP_Session02.Smart_Delivery_Management_System
{
    internal class DeliveryCenter
    {
        private Shipment[] shipments;
        private int count;

        public string CenterName { get; set; }

        public DeliveryCenter(string centerName = "Default Center")
        {
            CenterName = centerName;
            EnsureInitialized();
        }

        private void EnsureInitialized()
        {
            if (shipments == null)
            {
                shipments = new Shipment[20];
                count = 0;
            }
        }

        public Shipment this[int index]
        {
            get
            {
                EnsureInitialized();
                if (index >= 0 && index < count)
                {
                    return shipments[index];
                }
                return default;
            }
            set
            {
                EnsureInitialized();
                if (index >= 0 && index < count)
                {
                    shipments[index] = value;
                }
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                EnsureInitialized();
                if (string.IsNullOrWhiteSpace(trackingCode))
                {
                    return default;
                }

                for (int i = 0; i < count; i++)
                {
                    if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }
                return default;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            EnsureInitialized();

            if (shipment == null || count >= shipments.Length)
            {
                return false;
            }

            shipments[count] = shipment;
            count++;
            return true;
        }

        public bool RemoveShipment(string trackingCode)
        {
            EnsureInitialized();

            if (string.IsNullOrWhiteSpace(trackingCode))
            {
                return false;
            }

            for (int i = 0; i < count; i++)
            {
                if (shipments[i] != null && shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < count - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }

                    shipments[count - 1] = default;
                    count--;
                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            EnsureInitialized();

            Console.WriteLine($"Delivery Center: {CenterName}");
            Console.WriteLine("==========================================");

            if (count == 0)
            {
                Console.WriteLine("No shipments available.");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                shipments[i].printShipmentDetails();
                Console.WriteLine("------------------------------------------");
            }
        }
    }
}