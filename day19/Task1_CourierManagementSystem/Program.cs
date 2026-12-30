
using System;
using CourierManagement.Models;
using CourierManagement.Interfaces;
using CourierManagement.Services;
using CourierManagement.Utilities;
using CourierManagement.Exceptions;

namespace CourierManagementSystem
{
    internal class Program
    {
        private static Customer?[] customers = new Customer?[100];
        private static Shipment?[] shipments = new Shipment?[100];
        private static TrackingDetails?[] trackingRecords = new TrackingDetails?[100];
        private static PackageDimensions?[] packageDimensions = new PackageDimensions?[100];

        private static int customerCount = 0;
        private static int shipmentCount = 0;
        private static int bookingsToday = 0;
        private static int nextShipmentNumber = 1001;

        private static readonly ShipmentService shipmentService = new ShipmentService();
        private static readonly DeliveryService deliveryService = new DeliveryService();

        static void Main(string[] args)
        {
            Console.Title = "Courier and Logistics Management System";

            Console.WriteLine("==============================================");
            Console.WriteLine("   COURIER AND LOGISTICS MANAGEMENT SYSTEM");
            Console.WriteLine("==============================================");

            RunConceptDemonstrations();

            bool running = true;

            while (running)
            {
                DisplayMenu();

                try
                {
                    int choice = InputHelper.ReadMenuChoice();

                    switch (choice)
                    {
                        case 1:
                            RegisterCustomer();
                            break;

                        case 2:
                            BookDomesticShipment();
                            break;

                        case 3:
                            BookInternationalShipment();
                            break;

                        case 4:
                            BookExpressShipment();
                            break;

                        case 5:
                            DisplayAllShipments();
                            break;

                        case 6:
                            TrackShipment();
                            break;

                        case 7:
                            CalculateDeliveryCharges();
                            break;

                        case 8:
                            CalculatePackageDimensions();
                            break;

                        case 9:
                            UpdateDeliveryStatus();
                            break;

                        case 10:
                            CancelShipment();
                            break;

                        case 11:
                            DisplayShipmentStatistics();
                            break;

                        case 12:
                            running = false;
                            Console.WriteLine("\nThank you for using our Courier Management System!");
                            break;
                    }
                }
                catch (DeliveryLimitExceededException ex)
                {
                    Console.WriteLine("\nBooking Limit Error: " + ex.Message);
                }
                catch (ShipmentNotFoundException ex)
                {
                    Console.WriteLine("\nShipment Error: " + ex.Message);
                }
                catch (InvalidWeightException ex)
                {
                    Console.WriteLine("\nWeight Error: " + ex.Message);
                }
                catch (InvalidDestinationException ex)
                {
                    Console.WriteLine("\nDestination Error: " + ex.Message);
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine("\nInput Error: " + ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("\nUnexpected Error: " + ex.Message);
                }

                if (running)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }

        // MAIN MENU

        private static void DisplayMenu()
        {
            Console.WriteLine("\n============== MAIN MENU ==============");
            Console.WriteLine("1. Register Customer");
            Console.WriteLine("2. Book Domestic Shipment");
            Console.WriteLine("3. Book International Shipment");
            Console.WriteLine("4. Book Express Shipment");
            Console.WriteLine("5. Display All Shipments");
            Console.WriteLine("6. Track Shipment");
            Console.WriteLine("7. Calculate Delivery Charges");
            Console.WriteLine("8. Calculate Package Dimensions");
            Console.WriteLine("9. Update Delivery Status");
            Console.WriteLine("10. Cancel Shipment");
            Console.WriteLine("11. Display Shipment Statistics");
            Console.WriteLine("12. Exit");
            Console.WriteLine("=======================================");
        }

        // 1. REGISTER CUSTOMER

        private static void RegisterCustomer()
        {
            if (customerCount >= customers.Length)
            {
                Console.WriteLine("Customer storage is full.");
                return;
            }

            Console.WriteLine("\n========== REGISTER CUSTOMER ==========");

            string name = InputHelper.ReadString("Enter customer name: ");
            string email = InputHelper.ReadString("Enter email: ");
            string phone = InputHelper.ReadString("Enter phone number: ");
            string address = InputHelper.ReadString("Enter address: ");

            Customer customer = new Customer(
                customerCount + 1,
                name,
                email,
                phone,
                address
            );

            customers[customerCount] = customer;
            customerCount++;

            Console.WriteLine("\nCustomer registered successfully!");
            Console.WriteLine(customer);
        }

        // COMMON SHIPMENT INPUT

        private static (string Id, string Sender, string Receiver,
            string Source, string Destination, double Weight) ReadShipmentDetails()
        {
            if (shipmentCount >= shipments.Length)
            {
                throw new InvalidOperationException("Shipment storage is full.");
            }

            deliveryService.ValidateBookingLimit(bookingsToday);

            string id = "SH" + nextShipmentNumber++;

            Console.WriteLine("\nEnter Shipment Details");

            string sender = InputHelper.ReadString("Enter sender name: ");
            string receiver = InputHelper.ReadString("Enter receiver name: ");
            string source = InputHelper.ReadString("Enter source location: ");
            string destination = InputHelper.ReadDestination(source);
            double weight = InputHelper.ReadWeight();

            return (id, sender, receiver, source, destination, weight);
        }

        // SAVE SHIPMENT

        private static void SaveShipment(Shipment shipment)
        {
            shipments[shipmentCount] = shipment;

            trackingRecords[shipmentCount] = new TrackingDetails(
                shipment.ShipmentId,
                shipment.Source,
                shipment.DeliveryStatus,
                DateTime.Now
            );

            shipmentCount++;
            bookingsToday++;

            Console.WriteLine("\nShipment booked successfully!");
            Console.WriteLine("Tracking ID: " + shipment.ShipmentId);
            Console.WriteLine("Delivery Charge: Rs. " + shipment.CalculateDeliveryCharge());
        }

        // 2. BOOK DOMESTIC SHIPMENT

        private static void BookDomesticShipment()
        {
            Console.WriteLine("\n========== DOMESTIC SHIPMENT ==========");

            var details = ReadShipmentDetails();

            double distance = (double)InputHelper.ReadDecimal(
                "Enter delivery distance in km: ");

            string state = InputHelper.ReadString("Enter destination state: ");

            DomesticShipment shipment = new DomesticShipment(
                details.Id,
                details.Sender,
                details.Receiver,
                details.Source,
                details.Destination,
                details.Weight,
                distance,
                state
            );

            SaveShipment(shipment);

            // Demonstrating method overloading
            decimal charge = shipmentService.CalculateCharge(
                details.Weight,
                distance
            );

            Console.WriteLine("Calculated using overloaded method: Rs. " + charge);
        }

        // 3. BOOK INTERNATIONAL SHIPMENT

        private static void BookInternationalShipment()
        {
            Console.WriteLine("\n========== INTERNATIONAL SHIPMENT ==========");

            var details = ReadShipmentDetails();

            string country = InputHelper.ReadString("Enter destination country: ");

            decimal customsCharge = ReadNonNegativeAmount("Enter customs charge: ");
            decimal internationalCharge = ReadNonNegativeAmount(
                "Enter additional international shipping charge: ");

            InternationalShipment shipment = new InternationalShipment(
                details.Id,
                details.Sender,
                details.Receiver,
                details.Source,
                details.Destination,
                details.Weight,
                country,
                customsCharge,
                internationalCharge
            );

            SaveShipment(shipment);

            // Demonstrating interface-based insurance calculation
            decimal insurance = deliveryService.GetInsuranceCharge(shipment);

            Console.WriteLine("Insurance Charge: Rs. " + insurance);
        }

        // 4. BOOK EXPRESS SHIPMENT

        private static void BookExpressShipment()
        {
            Console.WriteLine("\n========== EXPRESS SHIPMENT ==========");

            var details = ReadShipmentDetails();

            double distance = (double)InputHelper.ReadDecimal(
                "Enter delivery distance in km: ");

            string state = InputHelper.ReadString("Enter destination state: ");
            string priority = InputHelper.ReadString("Enter priority level: ");
            int hours = InputHelper.ReadInt("Enter expected delivery hours: ");

            ExpressShipment shipment = new ExpressShipment(
                details.Id,
                details.Sender,
                details.Receiver,
                details.Source,
                details.Destination,
                details.Weight,
                distance,
                state,
                priority,
                hours
            );

            SaveShipment(shipment);
        }

        // 5. DISPLAY ALL SHIPMENTS

        private static void DisplayAllShipments()
        {
            Console.WriteLine("\n========== ALL SHIPMENTS ==========");

            if (shipmentCount == 0)
            {
                Console.WriteLine("No shipments found.");
                return;
            }

            for (int i = 0; i < shipmentCount; i++)
            {
                Console.WriteLine("\n-----------------------------------");

                // Base-class reference demonstrates runtime polymorphism
                Shipment shipment = shipments[i]!;

                shipment.DisplayShipmentDetails();
            }
        }

        // 6. TRACK SHIPMENT

        private static void TrackShipment()
        {
            Console.WriteLine("\n========== TRACK SHIPMENT ==========");

            string id = InputHelper.ReadString("Enter tracking ID: ");

            int index = FindShipmentIndex(id);
            Shipment shipment = shipments[index]!;

            Console.WriteLine("\nTracking Information");

            if (trackingRecords[index] is TrackingDetails tracking)
            {
                Console.WriteLine(tracking);

                // Demonstrating record copy using with expression
                TrackingDetails updatedTracking = tracking with
                {
                    UpdatedDate = DateTime.Now
                };

                Console.WriteLine("Latest tracking record:");
                Console.WriteLine(updatedTracking);
            }

            if (shipment is ITrackable trackable)
            {
                shipmentService.TrackUsingInterface(trackable);
            }
            else
            {
                Console.WriteLine("Current Location: " + shipment.Source);
                Console.WriteLine("Status: " + shipment.DeliveryStatus);
            }

            // Demonstrating dynamic binding with different data types
            shipmentService.DisplayTrackingInformation(shipment.ShipmentId);
            shipmentService.DisplayTrackingInformation(shipment.DeliveryStatus);
        }

        // 7. CALCULATE DELIVERY CHARGES

        private static void CalculateDeliveryCharges()
        {
            Console.WriteLine("\n========== DELIVERY BILL ==========");

            string id = InputHelper.ReadString("Enter shipment ID: ");

            int index = FindShipmentIndex(id);
            Shipment shipment = shipments[index]!;

            decimal deliveryCharge = shipment.CalculateDeliveryCharge();
            decimal insuranceCharge = 0;
            decimal customsCharge = 0;

            if (shipment is IInsurable insurable)
            {
                insuranceCharge = deliveryService.GetInsuranceCharge(insurable);
                insurable.DisplayInsuranceDetails();
            }

            if (shipment is InternationalShipment international)
            {
                customsCharge = international.CustomsCharge
                    + international.InternationalShippingCharge;

                // Customs is already included in the international
                // CalculateDeliveryCharge() method.
                deliveryCharge += international.InternationalShippingCharge;
                customsCharge = 0;
            }

            shipmentService.DisplayBill(
                deliveryCharge,
                insuranceCharge,
                customsCharge
            );
        }

        // 8. CALCULATE PACKAGE DIMENSIONS

        private static void CalculatePackageDimensions()
        {
            Console.WriteLine("\n========== PACKAGE DIMENSIONS ==========");

            string id = InputHelper.ReadString("Enter shipment ID: ");

            int index = FindShipmentIndex(id);

            double length = (double)InputHelper.ReadDecimal("Enter length in cm: ");
            double width = (double)InputHelper.ReadDecimal("Enter width in cm: ");
            double height = (double)InputHelper.ReadDecimal("Enter height in cm: ");

            if (length <= 0 || width <= 0 || height <= 0)
            {
                throw new ArgumentException("All dimensions must be greater than zero.");
            }

            PackageDimensions dimensions = new PackageDimensions(
                length,
                width,
                height
            );

            packageDimensions[index] = dimensions;

            dimensions.DisplayDimensions();
        }

        // 9. UPDATE DELIVERY STATUS

        private static void UpdateDeliveryStatus()
        {
            Console.WriteLine("\n========== UPDATE DELIVERY STATUS ==========");

            string id = InputHelper.ReadString("Enter shipment ID: ");

            int index = FindShipmentIndex(id);
            Shipment shipment = shipments[index]!;

            Console.WriteLine("\nAvailable Statuses:");
            Console.WriteLine("1. Booked");
            Console.WriteLine("2. In Transit");
            Console.WriteLine("3. Out for Delivery");
            Console.WriteLine("4. Delivered");

            int choice = InputHelper.ReadInt("Select new status: ");

            string status = choice switch
            {
                1 => "Booked",
                2 => "In Transit",
                3 => "Out for Delivery",
                4 => "Delivered",
                _ => throw new ArgumentException("Invalid status selection.")
            };

            deliveryService.UpdateShipmentStatus(shipment, status);

            UpdateTrackingRecord(index, shipment);

            Console.WriteLine("Shipment status updated successfully!");
        }

        // 10. CANCEL SHIPMENT

        private static void CancelShipment()
        {
            Console.WriteLine("\n========== CANCEL SHIPMENT ==========");

            string id = InputHelper.ReadString("Enter shipment ID: ");

            int index = FindShipmentIndex(id);
            Shipment shipment = shipments[index]!;

            if (shipment.DeliveryStatus == "Delivered")
            {
                Console.WriteLine("Delivered shipments cannot be cancelled.");
                return;
            }

            deliveryService.UpdateShipmentStatus(shipment, "Cancelled");

            UpdateTrackingRecord(index, shipment);

            Console.WriteLine("Shipment cancelled successfully!");
        }

        // 11. DISPLAY SHIPMENT STATISTICS

        private static void DisplayShipmentStatistics()
        {
            Console.WriteLine("\n========== SHIPMENT STATISTICS ==========");

            var statistics = shipmentService.GetShipmentStatistics(shipments);

            Console.WriteLine("Total Shipments     : " + statistics.TotalShipments);
            Console.WriteLine("Delivered Shipments : " + statistics.DeliveredShipments);
            Console.WriteLine("Pending Shipments   : " + statistics.PendingShipments);
            Console.WriteLine("Cancelled Shipments : " + statistics.CancelledShipments);
            Console.WriteLine("Bookings Today      : " + bookingsToday);
            Console.WriteLine("Daily Booking Limit : 20");
        }

        // FIND SHIPMENT

        private static int FindShipmentIndex(string id)
        {
            for (int i = 0; i < shipmentCount; i++)
            {
                if (shipments[i] != null &&
                    shipments[i]!.ShipmentId.Equals(
                        id,
                        StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }

            throw new ShipmentNotFoundException(
                "Shipment with ID " + id + " was not found."
            );
        }

        // UPDATE TRACKING RECORD

        private static void UpdateTrackingRecord(int index, Shipment shipment)
        {
            trackingRecords[index] = new TrackingDetails(
                shipment.ShipmentId,
                shipment.Destination,
                shipment.DeliveryStatus,
                DateTime.Now
            );
        }

        // VALIDATE MONEY INPUT

        private static decimal ReadNonNegativeAmount(string prompt)
        {
            decimal amount = InputHelper.ReadDecimal(prompt);

            if (amount < 0)
            {
                throw new ArgumentException("Amount cannot be negative.");
            }

            return amount;
        }

        // CONCEPT DEMONSTRATIONS

        private static void RunConceptDemonstrations()
        {
            Console.WriteLine("\n========== C# CONCEPT DEMONSTRATIONS ==========");

            // RECORD: Value equality and with expression
            Customer customer1 = new Customer(
                1, "Ravi", "ravi@gmail.com", "9876543210", "Vijayawada"
            );

            Customer customer2 = new Customer(
                1, "Ravi", "ravi@gmail.com", "9876543210", "Vijayawada"
            );

            Console.WriteLine("\nRecord Equality: " + customer1.Equals(customer2));

            Customer updatedCustomer = customer1 with
            {
                Address = "Hyderabad"
            };

            Console.WriteLine("Original Customer: " + customer1);
            Console.WriteLine("Updated Customer: " + updatedCustomer);

            // STRUCT: Value-type copying
            PackageDimensions original = new PackageDimensions(50, 40, 30);
            PackageDimensions copied = original;

            copied.Length = 100;

            Console.WriteLine("\nOriginal Struct:");
            original.DisplayDimensions();

            Console.WriteLine("Copied Struct:");
            copied.DisplayDimensions();

            // METHOD OVERLOADING: Early binding
            Console.WriteLine("\nMethod Overloading:");

            Console.WriteLine(
                "Charge 1: " + shipmentService.CalculateCharge(2)
            );

            Console.WriteLine(
                "Charge 2: " + shipmentService.CalculateCharge(2, 100)
            );

            Console.WriteLine(
                "Charge 3: " + shipmentService.CalculateCharge(2, 100, 50)
            );

            // TUPLE
            var bill = shipmentService.CalculateShipmentBill(500, 100, 50);

            Console.WriteLine("\nTuple Billing:");
            Console.WriteLine("Subtotal: " + bill.Subtotal);
            Console.WriteLine("GST: " + bill.GSTAmount);
            Console.WriteLine("Final Amount: " + bill.FinalAmount);

            // DYNAMIC BINDING
            Console.WriteLine("\nDynamic Binding:");

            shipmentService.DisplayTrackingInformation(1001);
            shipmentService.DisplayTrackingInformation("SH1001");
            shipmentService.DisplayTrackingInformation(
                new TrackingDetails("SH1001", "Vijayawada", "Booked", DateTime.Now)
            );
            shipmentService.DisplayTrackingInformation(true);

            shipmentService.DemonstrateDynamicBindingError();

            // BUILT-IN AND CUSTOM EXCEPTION DEMONSTRATIONS
            ExceptionDemo.RunAllDemonstrations();

            Console.WriteLine("\n========== DEMONSTRATIONS COMPLETED ==========");
        }
    }
}
