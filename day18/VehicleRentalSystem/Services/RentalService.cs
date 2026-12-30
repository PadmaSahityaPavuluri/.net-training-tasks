
using System;

namespace VehicleRentalSystem.Services
{
    public class RentalService
    {
        // =====================================
        // 1. STATIC METHOD OVERLOADING
        // =====================================

        // CalculateBill overload 1
        public static decimal CalculateBill(decimal price)
        {
            return price;
        }

        // CalculateBill overload 2
        public static decimal CalculateBill(decimal price, int days)
        {
            return price * days;
        }

        // CalculateBill overload 3
        public static decimal CalculateBill(
            decimal price,
            int days,
            decimal discount)
        {
            decimal total = price * days;
            decimal discountAmount = total * discount / 100;

            return total - discountAmount;
        }

        // =====================================
        // 2. NON-STATIC METHOD OVERLOADING
        // =====================================

        // SearchVehicle overload 1
        public void SearchVehicle(int vehicleId)
        {
            Console.WriteLine("Searching vehicle by ID: " + vehicleId);
        }

        // SearchVehicle overload 2
        public void SearchVehicle(string vehicleName)
        {
            Console.WriteLine("Searching vehicle by name: " + vehicleName);
        }

        // SearchVehicle overload 3
        public void SearchVehicle(decimal maximumRentalPrice)
        {
            Console.WriteLine(
                "Searching vehicles below Rs. " + maximumRentalPrice);
        }

        // DisplayBooking overload 1
        public void DisplayBooking(int bookingId, string customerName)
        {
            Console.WriteLine(
                "Booking ID: " + bookingId +
                ", Customer: " + customerName);
        }

        // DisplayBooking overload 2
        public void DisplayBooking(string customerName, int bookingId)
        {
            Console.WriteLine(
                "Customer: " + customerName +
                ", Booking ID: " + bookingId);
        }

        // =====================================
        // 3. OUT PARAMETERS
        // =====================================

        public void CalculateRentalBill(
            decimal price,
            int days,
            out decimal baseAmount,
            out decimal gstAmount,
            out decimal finalAmount)
        {
            baseAmount = price * days;
            gstAmount = baseAmount * 18 / 100;
            finalAmount = baseAmount + gstAmount;
        }

        // =====================================
        // 4. IN PARAMETER
        // =====================================

        public void DisplayRentalPrice(in decimal price)
        {
            Console.WriteLine("Rental Price: Rs. " + price);

            // price = 1000;
            // Not allowed because price is an in parameter.
        }

        // =====================================
        // 5. PARAMS ARRAY
        // =====================================

        public decimal CalculateTotalAdditionalCharges(
            params decimal[] charges)
        {
            decimal total = 0;

            foreach (decimal charge in charges)
            {
                total += charge;
            }

            return total;
        }

        // =====================================
        // 6. OPTIONAL PARAMETERS
        // =====================================

        public void BookVehicle(
            int vehicleId,
            string customerName,
            int rentalDays = 1,
            bool insuranceRequired = false,
            decimal discountPercentage = 0)
        {
            Console.WriteLine("\n--- BOOKING INFORMATION ---");
            Console.WriteLine("Vehicle ID: " + vehicleId);
            Console.WriteLine("Customer: " + customerName);
            Console.WriteLine("Rental Days: " + rentalDays);
            Console.WriteLine("Insurance Required: " + insuranceRequired);
            Console.WriteLine("Discount: " + discountPercentage + "%");
        }
    }
}
