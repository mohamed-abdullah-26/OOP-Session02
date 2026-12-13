using OOP_Session02.Smart_Delivery_Management_System;

namespace OOP_Session02
{
    internal class Program
    {
        static void Main(string[] args)
        {


            #region Q1
            //a) What is the difference between a class and a struct? 

            //    A class is a reference type supporting inheritance and polymorphism, whereas a struct is a value type copied by value that does not support inheritance.

            // b) Why are classes more suitable than structs for large applications? 

            //Classes are better suited for large applications because they support inheritance and polymorphism, avoid expensive copying of large data, and naturally handle shared references and null states.
            #endregion

            #region Q2
            // a) Which class is the parent class?
            // Shipment
            //b) Which class is the child class? 
            //  ExpressShipment
            //c) What members are inherited by ExpressShipment? 
            // string trackingcode
            //d) Why is inheritance better than duplicating the same code in multiple classes? 
            //
            #endregion

            #region 1. Create DeliveryCenter and Read Center Name
            Console.WriteLine("Enter Delivery Center Name:");
                string centerName = Console.ReadLine();
                DeliveryCenter dc = new DeliveryCenter(centerName);
                #endregion

                #region 2. Read & Create StandardShipment
                Console.WriteLine("\n--- Enter Standard Shipment Details ---");
                Console.Write("Tracking Code: ");
                string stdCode = Console.ReadLine();

                Console.Write("Description: ");
                string stdDesc = Console.ReadLine();

                Console.Write("Weight: ");
                decimal stdWeight = decimal.Parse(Console.ReadLine());

                Console.Write("Delivery Fee: ");
                decimal stdFee = decimal.Parse(Console.ReadLine());

                Console.Write("City: ");
                string stdCity = Console.ReadLine();

                Console.Write("Street: ");
                string stdStreet = Console.ReadLine();

                Console.Write("Building/Postal Number: ");
                int stdNum = int.Parse(Console.ReadLine());

                DeliveryAddress stdAddr = new DeliveryAddress(stdCity, stdStreet, stdNum);
                StandardShipment standardShipment = new StandardShipment(stdCode, stdDesc, stdWeight, stdFee, stdAddr);
                #endregion

                #region 3. Read & Create ExpressShipment
                Console.WriteLine("\n--- Enter Express Shipment Details ---");
                Console.Write("Tracking Code: ");
                string expCode = Console.ReadLine();

                Console.Write("Description: ");
                string expDesc = Console.ReadLine();

                Console.Write("Weight: ");
                decimal expWeight = decimal.Parse(Console.ReadLine());

                Console.Write("Delivery Fee: ");
                decimal expFee = decimal.Parse(Console.ReadLine());

                Console.Write("Extra Fee: ");
                decimal extraFee = decimal.Parse(Console.ReadLine());

                Console.Write("City: ");
                string expCity = Console.ReadLine();

                Console.Write("Street: ");
                string expStreet = Console.ReadLine();

                Console.Write("Building/Postal Number: ");
                int expNum = int.Parse(Console.ReadLine());

                DeliveryAddress expAddr = new DeliveryAddress(expCity, expStreet, expNum);
                ExpressShipment expressShipment = new ExpressShipment(expCode, expDesc, expWeight, expFee, expAddr, extraFee);
                #endregion

                #region 4. Read & Create InternationalShipment
                Console.WriteLine("\n--- Enter International Shipment Details ---");
                Console.Write("Tracking Code: ");
                string intCode = Console.ReadLine();

                Console.Write("Description: ");
                string intDesc = Console.ReadLine();

                Console.Write("Weight: ");
                decimal intWeight = decimal.Parse(Console.ReadLine());

                Console.Write("Delivery Fee: ");
                decimal intFee = decimal.Parse(Console.ReadLine());

                Console.Write("Destination Country: ");
                string country = Console.ReadLine();

                Console.Write("Customs Fee: ");
                decimal customsFee = decimal.Parse(Console.ReadLine());

                Console.Write("City: ");
                string intCity = Console.ReadLine();

                Console.Write("Street: ");
                string intStreet = Console.ReadLine();

                Console.Write("Building/Postal Number: ");
                int intNum = int.Parse(Console.ReadLine());

                DeliveryAddress intAddr = new DeliveryAddress(intCity, intStreet, intNum);
                InternationalShipment internationalShipment = new InternationalShipment(intCode, intDesc, intWeight, intFee, intAddr, country, customsFee);
                #endregion

                #region 5. Add Shipments to DeliveryCenter
                if (dc.AddShipment(standardShipment))
                    Console.WriteLine("Shipment Added Successfully.");

                if (dc.AddShipment(expressShipment))
                    Console.WriteLine("Shipment Added Successfully.");

                if (dc.AddShipment(internationalShipment))
                    Console.WriteLine("Shipment Added Successfully.");
                #endregion

                #region 6. Print All Shipments
                Console.WriteLine("\n==========================================");
                dc.PrintAllShipments();
                #endregion

                #region 7. Search Using Tracking Code Indexer
                Console.Write("\nEnter Tracking Code to Search: ");
                string targetCode = Console.ReadLine();

                Shipment result = dc[targetCode];
                if (result != null)
                {
                    Console.WriteLine("Shipment Found:");
                    result.printShipmentDetails();
                }
                else
                {
                    Console.WriteLine("Shipment not found.");
                }
                #endregion

                #region 8. Remove Shipment & Print Remaining Shipments
                Console.WriteLine("\nEnter Tracking Code to Remove:");
                string removeCode = Console.ReadLine();

                if (dc.RemoveShipment(removeCode))
                {
                    Console.WriteLine("Shipment Removed Successfully.");
                }
                else
                {
                    Console.WriteLine("Shipment not found.");
                }

                Console.WriteLine("==========================================");
                Console.WriteLine("Remaining Shipments");
                Console.WriteLine("==========================================");

                for (int i = 0; i < 20; i++)
                {
                    if (dc[i] != null)
                    {
                        Console.WriteLine($"Tracking Code: {dc[i].TrackingCode}");
                    }
                }
                #endregion
            }
        }
    }

