
using System;
using System.IO;
using CourierManagement.Models;

namespace CourierManagement.Utilities
{
    public static class ExceptionDemo
    {
        public static void RunAllDemonstrations()
        {
            Console.WriteLine("\n========================================");
            Console.WriteLine("       EXCEPTION HANDLING DEMOS");
            Console.WriteLine("========================================");

            // 1. DivideByZeroException
            try
            {
                int charge = 1000;
                int deliveryDays = 0;

                int result = charge / deliveryDays;
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine(
                    "DivideByZeroException handled successfully."
                );
            }

            // 2. NullReferenceException
            try
            {
                Shipment? shipment = null;

                Console.WriteLine(shipment!.ShipmentId);
            }
            catch (NullReferenceException)
            {
                Console.WriteLine(
                    "NullReferenceException handled successfully."
                );
            }

            // 3. IndexOutOfRangeException
            try
            {
                string[] shipmentIds = { "SH1001", "SH1002" };

                Console.WriteLine(shipmentIds[5]);
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine(
                    "IndexOutOfRangeException handled successfully."
                );
            }

            // 4. FileNotFoundException
            try
            {
                File.ReadAllText("MissingShipmentReport.txt");
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine(
                    "FileNotFoundException handled successfully."
                );
            }

            // 5. ArgumentException
            try
            {
                SetShipmentDestination("");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(
                    "ArgumentException handled: " + ex.Message
                );
            }

            Console.WriteLine("\nAll exception demonstrations completed.");
        }

        // Method for ArgumentException demonstration
        private static void SetShipmentDestination(string destination)
        {
            if (string.IsNullOrWhiteSpace(destination))
            {
                throw new ArgumentException(
                    "Destination cannot be empty."
                );
            }
        }
    }
}
