
using System;
using CourierManagement.Exceptions;

namespace CourierManagement.Utilities
{
    public static class InputHelper
    {
        // =====================================
        // 1. READ NON-EMPTY STRING
        // =====================================

        public static string ReadString(string message)
        {
            while (true)
            {
                Console.Write(message);

                string? input = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }

                Console.WriteLine("Input cannot be empty. Try again.");
            }
        }

        // =====================================
        // 2. READ INTEGER
        // =====================================

        public static int ReadInt(string message)
        {
            while (true)
            {
                try
                {
                    Console.Write(message);

                    string? input = Console.ReadLine();

                    return int.Parse(input ?? "");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Please enter a valid integer.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Number is too large or too small.");
                }
                finally
                {
                    Console.WriteLine("Integer input operation completed.");
                }
            }
        }

        // =====================================
        // 3. READ DECIMAL
        // =====================================

        public static decimal ReadDecimal(string message)
        {
            while (true)
            {
                try
                {
                    Console.Write(message);

                    string? input = Console.ReadLine();

                    return decimal.Parse(input ?? "");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Please enter a valid decimal number.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Entered number exceeds the allowed range.");
                }
                finally
                {
                    Console.WriteLine("Decimal input operation completed.");
                }
            }
        }

        // =====================================
        // 4. READ PACKAGE WEIGHT
        // =====================================

        public static double ReadWeight()
        {
            while (true)
            {
                try
                {
                    Console.Write("Enter Package Weight (kg): ");

                    string? input = Console.ReadLine();

                    double weight = double.Parse(input ?? "");

                    if (weight <= 0 || weight > 50)
                    {
                        throw new InvalidWeightException(
                            "Package weight must be greater than 0 and not exceed 50 kg."
                        );
                    }

                    return weight;
                }
                catch (FormatException)
                {
                    Console.WriteLine("Exception: FormatException");
                    Console.WriteLine("Please enter a numeric weight.");
                }
                catch (OverflowException)
                {
                    Console.WriteLine("Exception: OverflowException");
                    Console.WriteLine("Entered weight is too large.");
                }
                catch (InvalidWeightException ex)
                {
                    Console.WriteLine("Exception: InvalidWeightException");
                    Console.WriteLine("Message: " + ex.Message);
                    Console.WriteLine("Please enter a valid package weight.");
                }
                finally
                {
                    Console.WriteLine("Weight validation completed.");
                }
            }
        }

        // =====================================
        // 5. READ VALID DESTINATION
        // =====================================

        public static string ReadDestination(string source)
        {
            while (true)
            {
                string destination = ReadString("Enter Destination: ");

                try
                {
                    if (string.IsNullOrWhiteSpace(destination) ||
                        destination.Equals(
                            source,
                            StringComparison.OrdinalIgnoreCase))
                    {
                        throw new InvalidDestinationException(
                            "Please provide a valid shipment destination."
                        );
                    }

                    return destination;
                }
                catch (InvalidDestinationException ex)
                {
                    Console.WriteLine("Exception: InvalidDestinationException");
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    Console.WriteLine("Destination validation completed.");
                }
            }
        }

        // =====================================
        // 6. READ MENU CHOICE
        // =====================================

        public static int ReadMenuChoice()
        {
            while (true)
            {
                try
                {
                    Console.Write("\nEnter your choice: ");

                    string? input = Console.ReadLine();

                    int choice = int.Parse(input ?? "");

                    if (choice < 1 || choice > 12)
                    {
                        throw new ArgumentOutOfRangeException(
                            nameof(choice),
                            "Please select a number between 1 and 12."
                        );
                    }

                    return choice;
                }
                catch (Exception ex) when (
                    ex is FormatException ||
                    ex is OverflowException ||
                    ex is ArgumentOutOfRangeException)
                {
                    Console.WriteLine("Invalid choice: " + ex.Message);
                }
                finally
                {
                    Console.WriteLine("Menu input operation completed.");
                }
            }
        }
    }
}
