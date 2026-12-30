
using System;

namespace VehicleRentalSystem.Models
{
    public class Car : Vehicle
    {
        // Car-specific properties

        public int NumberOfSeats { get; set; }
        public string FuelType { get; set; }
        public bool IsACAvailable { get; set; }

        // Constructor using base keyword

        public Car(int vehicleId, string vehicleName,
                   decimal rentalPricePerDay,
                   string registrationNumber,
                   int numberOfSeats,
                   string fuelType,
                   bool isACAvailable)
            : base(vehicleId, vehicleName, rentalPricePerDay)
        {
            RegistrationNumber = registrationNumber;
            NumberOfSeats = numberOfSeats;
            FuelType = fuelType;
            IsACAvailable = isACAvailable;
        }

        // =====================================
        // METHOD OVERRIDING
        // =====================================

        public override decimal CalculateRental(int days)
        {
            decimal baseAmount = base.CalculateRental(days);

            return baseAmount + 500;
        }

        public override void DisplayVehicleDetails()
        {
            base.DisplayVehicleDetails();

            Console.WriteLine("Vehicle Type: Car");
            Console.WriteLine("Number of Seats: " + NumberOfSeats);
            Console.WriteLine("Fuel Type: " + FuelType);
            Console.WriteLine("AC Available: " + IsACAvailable);
            Console.WriteLine("Insurance Charge: Rs. 500");
        }

    }
}
