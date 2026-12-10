using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Net;
using System.Runtime.ConstrainedExecution;

namespace OOPSession01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1

            //a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?
            //  Struct is a value type, so when a DeliveryAddress variable is copied into another variable,
            //    a new copy of the data is created.
            //  Modifying the copy does not affect the original variable.

            //b) What happens when a Customer variable is copied into another variable and one variable modifies the object
            //  Class is a Reference Type. When it is copied, both variables reference the same object in memory.
            //  Therefore, modifying the object through one variable affects the other variable. 
            #endregion

            #region Question 2
            // a) Identify at least three problems with this design from an encapsulation perspective.
            //1) All fields are public, so anyone can access and modify them directly.
            //2) There is no data validation, allowing invalid values such as negative Weight.
            //3) The internal data is not protected, so the object can be modified without control.

            // b) How can private fields and public properties improve this design?
            //  Private fields protect the internal data from direct access, while public properties provide controlled access to the data.
            //  Properties can also implement validation and business rules to ensure valid values.
            #endregion

            //Part 02 : Practical
            //Smart Delivery Management System

            #region Q1
            //1. Create a DeliveryAddress struct with:
            //DeliveryAddress deliveryAddress1 = new DeliveryAddress("New York", "5th Avenue", 123);
            //DeliveryAddress deliveryAddress2 = deliveryAddress1;
            //deliveryAddress2.City = "Los Angeles";
            //deliveryAddress2.Street = "Sunset Boulevard";
            //deliveryAddress2.BuildingNumber = 456;
            //Console.WriteLine($"Delivery Address 1: {deliveryAddress1.GetFullAddress()}");
            //Console.WriteLine($"Delivery Address 2: {deliveryAddress2.GetFullAddress()}");
            #endregion

            #region Q2
            ////2.Ceate a Shipment struct
            //DeliveryAddress deliveryAddress = new DeliveryAddress("New York", "5th Avenue", 123);
            //Shipment shipment = new Shipment("TRK-1001", "Laptop", 3.5, 60M, deliveryAddress);
            //Shipment ship = new Shipment("1002");

            //shipment.PrintShipment();
            //ship.PrintShipment();

            //shipment.UpdateDeliveryFee(70M);
            //Console.WriteLine("\nAfter valid fee update :");
            //shipment.PrintShipment();

            //shipment.UpdateDeliveryFee(-10M);
            //Console.WriteLine("\nAfter invalid fee update :");
            //shipment.PrintShipment(); // ignore invalid update, fee remains unchanged


            #endregion

            //6. In Main, build a Console Application that does the following:
            // a) Create a DeliveryCenter
            DeliveryCenter center = new DeliveryCenter();

            // b) & c) Read data for three shipments, create each Shipment, and add to DeliveryCenter
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\n=== Enter details for Shipment #{i + 1} ===");

                Console.Write("Tracking Code: ");
                string trackingCode = Console.ReadLine() ?? string.Empty;

                Console.Write("Description: ");
                string description = Console.ReadLine() ?? string.Empty;

                Console.Write("Weight (kg): ");
                double weight = double.TryParse(Console.ReadLine(), out double parsedWeight) ? parsedWeight : 1.0;

                Console.Write("Delivery Fee: ");
                decimal deliveryFee = decimal.TryParse(Console.ReadLine(), out decimal parsedFee) ? parsedFee : 50m;

                Console.Write("City: ");
                string city = Console.ReadLine() ?? string.Empty;

                Console.Write("Street: ");
                string street = Console.ReadLine() ?? string.Empty;

                Console.Write("Building Number: ");
                int buildingNumber = int.TryParse(Console.ReadLine(), out int parsedBuilding) ? parsedBuilding : 1;

                DeliveryAddress destination = new DeliveryAddress(city, street, buildingNumber);
                Shipment shipment = new Shipment(trackingCode, description, weight, deliveryFee, destination);

                bool added = center.AddShipment(shipment);
                Console.WriteLine(added ? "Shipment added successfully." : "Failed to add shipment.");
            }

            // d) Print the three shipments using the integer indexer
            Console.WriteLine("\n=== Stored Shipments (by Index) ===");
            for (int i = 0; i < 3; i++)
            {
                center[i].PrintShipment();
            }

            // e), f), & g) Ask for a tracking code, search by string indexer, and print result
            Console.Write("\nEnter a tracking code to search: ");
            string searchCode = Console.ReadLine() ?? string.Empty;

            Shipment foundShipment = center[searchCode];
            if (!string.IsNullOrWhiteSpace(foundShipment.TrackingCode))
            {
                Console.WriteLine("\nShipment found:");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found");
            }

            // h) Demonstrate DeliveryAddress struct copy behavior
            DeliveryAddress deliveryAddress1 = new DeliveryAddress("New York", "5th Avenue", 123);
            DeliveryAddress deliveryAddress2 = deliveryAddress1;
            deliveryAddress2.City = "Los Angeles";
            deliveryAddress2.Street = "Sunset Boulevard";
            deliveryAddress2.BuildingNumber = 456;
            Console.WriteLine($"Delivery Address 1: {deliveryAddress1.GetFullAddress()}");
            Console.WriteLine($"Delivery Address 2: {deliveryAddress2.GetFullAddress()}");
        }
    }
}
