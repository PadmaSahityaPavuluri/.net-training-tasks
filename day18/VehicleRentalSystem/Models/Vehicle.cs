
using System;

namespace VehicleRentalSystem.Models
{
    public class Vehicle
    {
        // =====================================
        // 1. INSTANCE VARIABLES
        // =====================================

        public int vehicleId;
        public string vehicleName = "";
        public string registrationNumber = "";
        public decimal rentalPricePerDay;
        public bool isAvailable;

        // =====================================
        // 2. STATIC VARIABLES
        // =====================================

        public static string companyName;
        public static int totalVehicles;
        public static int totalBookings;
        public static decimal totalRevenue;

        // =====================================
        // 3. CONSTANTS
        // =====================================

        public const decimal GST_RATE = 18;
        public const int MAX_RENTAL_DAYS = 30;

        // =====================================
        // 4. READONLY FIELD
        // =====================================

        public readonly DateTime registrationDate;

        // =====================================
        // 5. STATIC CONSTRUCTOR
        // =====================================

        static Vehicle()
        {
            companyName = "ABC Vehicle Rentals";
            totalVehicles = 0;
            totalBookings = 0;
            totalRevenue = 0;

            Console.WriteLine("Vehicle class initialized!");
        }

        // =====================================
        // 6. CONSTRUCTOR OVERLOADING
        // =====================================

        // Parameterless constructor
        public Vehicle() : this(0, "Unknown Vehicle", 500)
        {
            Console.WriteLine("Parameterless constructor executed.");
        }

        // Two-parameter constructor
        public Vehicle(int vehicleId, string vehicleName)
            : this(vehicleId, vehicleName, 500)
        {
            Console.WriteLine("Two-parameter constructor executed.");
        }

        // Three-parameter constructor
        public Vehicle(
            int vehicleId,
            string vehicleName,
            decimal rentalPricePerDay)
        {
            this.vehicleId = vehicleId;
            this.vehicleName = vehicleName;
            this.VehicleName = vehicleName;

            this.rentalPricePerDay = rentalPricePerDay;

            this.registrationNumber = "Not Assigned";
            this.RegistrationNumber = "Not Assigned";

            this.isAvailable = true;

            this.registrationDate = DateTime.Now;

            totalVehicles++;

            Console.WriteLine("Parameterized constructor executed.");
        }

        // Copy constructor
        public Vehicle(Vehicle existingVehicle)
            : this(
                totalVehicles + 1,
                existingVehicle.vehicleName,
                existingVehicle.rentalPricePerDay)
        {
            this.registrationNumber =
                existingVehicle.registrationNumber;

            this.RegistrationNumber =
                existingVehicle.RegistrationNumber;

            this.VehicleName =
                existingVehicle.VehicleName;

            this.isAvailable = existingVehicle.isAvailable;

            Console.WriteLine("Copy constructor executed.");
        }

        // =====================================
        // 7. PROPERTIES
        // =====================================

        // Read-write property with validation
        public decimal RentalPricePerDay
        {
            get
            {
                return rentalPricePerDay;
            }
            set
            {
                if (value > 0)
                {
                    rentalPricePerDay = value;
                }
                else
                {
                    Console.WriteLine(
                        "Invalid rental price! Price must be greater than zero.");
                }
            }
        }

        // Read-only property
        public int VehicleId
        {
            get
            {
                return vehicleId;
            }
        }

        // Init-only property
        public string RegistrationNumber { get; init; } = "";

        // Auto-properties
        public string VehicleName { get; set; } = "";

        public string VehicleColor { get; set; } = "";

        public int RentalDays { get; set; }

        // Computed properties
        public decimal TotalRentalAmount =>
            RentalPricePerDay * RentalDays;

        public decimal GSTAmount =>
            TotalRentalAmount * GST_RATE / 100;

        // =====================================
        // 8. VIRTUAL METHODS
        // =====================================

        public virtual decimal CalculateRental(int days)
        {
            return RentalPricePerDay * days;
        }

        public virtual void DisplayVehicleDetails()
        {
            Console.WriteLine("\n------------------------------");
            Console.WriteLine("VEHICLE DETAILS");
            Console.WriteLine("------------------------------");

            Console.WriteLine("Vehicle ID: " + VehicleId);
            Console.WriteLine("Vehicle Name: " + VehicleName);
            Console.WriteLine("Registration: " + RegistrationNumber);
            Console.WriteLine("Rental Price: Rs. " + RentalPricePerDay);

            Console.WriteLine(
                "Availability: " +
                (isAvailable ? "Available" : "Rented"));
        }
    }
}
