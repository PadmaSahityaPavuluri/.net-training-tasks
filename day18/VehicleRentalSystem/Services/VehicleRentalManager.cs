
using System;
using VehicleRentalSystem.Models;

namespace VehicleRentalSystem.Services
{
    public class VehicleRentalManager
    {
        // Static method 1
        public static void DisplayCompanyDetails()
        {
            Console.WriteLine("\n--- COMPANY DETAILS ---");
            Console.WriteLine("Company Name: " + Vehicle.companyName);
            Console.WriteLine("GST Rate: " + Vehicle.GST_RATE + "%");
            Console.WriteLine("Maximum Rental Days: " + Vehicle.MAX_RENTAL_DAYS);
        }

        // Static method 2
        public static void DisplayStatistics()
        {
            Console.WriteLine("\n--- COMPANY STATISTICS ---");
            Console.WriteLine("Total Vehicles: " + Vehicle.totalVehicles);
            Console.WriteLine("Total Bookings: " + Vehicle.totalBookings);
            Console.WriteLine("Total Revenue: Rs. " + Vehicle.totalRevenue);
        }

        // Static method 3
        public static decimal CalculateGST(decimal amount)
        {
            return amount * Vehicle.GST_RATE / 100;
        }

        // Static method 4
        public static bool ValidateRentalDays(int days)
        {
            return days > 0 && days <= Vehicle.MAX_RENTAL_DAYS;
        }

        // Non-static method 1
        public void DisplayVehicleDetails(Vehicle vehicle)
        {
            vehicle.DisplayVehicleDetails();
        }

        // Non-static method 2
        public void RentVehicle(Vehicle vehicle)
        {
            if (vehicle.isAvailable)
            {
                vehicle.isAvailable = false;
                Vehicle.totalBookings++;

                Console.WriteLine(
                    vehicle.vehicleName + " rented successfully!");
            }
            else
            {
                Console.WriteLine("Vehicle is already rented!");
            }
        }

        // Non-static method 3
        public void ReturnVehicle(Vehicle vehicle)
        {
            if (!vehicle.isAvailable)
            {
                vehicle.isAvailable = true;

                Console.WriteLine(
                    vehicle.vehicleName + " returned successfully!");
            }
            else
            {
                Console.WriteLine("Vehicle is already available!");
            }
        }

        // Non-static method 4
        public decimal CalculateRental(Vehicle vehicle, int days)
        {
            if (!ValidateRentalDays(days))
            {
                Console.WriteLine("Invalid rental days!");
                return 0;
            }

            return vehicle.CalculateRental(days);
        }

        // Non-static method 5
        public void UpdateRentalPrice(Vehicle vehicle, decimal price)
        {
            if (price > 0)
            {
                vehicle.RentalPricePerDay = price;
                Console.WriteLine("Rental price updated successfully!");
            }
            else
            {
                Console.WriteLine("Invalid rental price!");
            }
        }
    }
}
