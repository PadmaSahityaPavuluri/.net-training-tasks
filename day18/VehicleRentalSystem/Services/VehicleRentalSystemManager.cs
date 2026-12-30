
using System;
using System.Collections.Generic;
using System.Linq;
using VehicleRentalSystem.Models;

namespace VehicleRentalSystem.Services
{
    public class VehicleRentalSystemManager
    {
        // =====================================
        // 1. COLLECTIONS
        // =====================================

        public List<Vehicle> Vehicles { get; private set; }

        public List<Customer> Customers { get; private set; }

        public List<Rental> Rentals { get; private set; }

        // =====================================
        // 2. CONSTRUCTOR AND SAMPLE DATA
        // =====================================

        public VehicleRentalSystemManager()
        {
            Vehicles = new List<Vehicle>();
            Customers = new List<Customer>();
            Rentals = new List<Rental>();

            // Sample Cars
            Vehicles.Add(new Car(
                101, "Honda City", 2000,
                "AP16AB1234", 5, "Petrol", true));

            Vehicles.Add(new Car(
                102, "Hyundai Creta", 2500,
                "AP16CD5678", 5, "Diesel", true));

            // Sample Bikes
            Vehicles.Add(new Bike(
                103, "Royal Enfield", 1000,
                "AP16EF9012", 350, true, 35));

            Vehicles.Add(new Bike(
                104, "Honda Activa", 500,
                "AP16GH3456", 110, true, 45));

            // Sample Truck
            Vehicles.Add(new Truck(
                105, "Tata Truck", 5000,
                "AP16IJ7890", 10, 6, 10000));

            // Sample Customers
            Customers.Add(new Customer(
                1, "Ravi Kumar", "ravi@gmail.com",
                "9876543210", 25, "Vijayawada"));

            Customers.Add(new Customer(
                2, "Arun Kumar", "arun@gmail.com",
                "9123456780", 23, "Hyderabad"));

            Console.WriteLine("Vehicle Rental System initialized!");
            Console.WriteLine("Sample vehicles and customers loaded!");
        }

        // =====================================
        // 3. ADD VEHICLES, CUSTOMERS AND RENTALS
        // =====================================

        public void AddVehicle(Vehicle vehicle)
        {
            if (GetVehicleById(vehicle.VehicleId) != null)
            {
                Console.WriteLine("Vehicle ID already exists!");
                return;
            }

            Vehicles.Add(vehicle);
            Console.WriteLine("Vehicle added successfully!");
        }

        public void AddCustomer(Customer customer)
        {
            if (GetCustomerById(customer.customerId) != null)
            {
                Console.WriteLine("Customer ID already exists!");
                return;
            }

            Customers.Add(customer);
            Console.WriteLine("Customer added successfully!");
        }

        public void AddRental(Rental rental)
        {
            Rentals.Add(rental);
            Console.WriteLine("Rental booking added successfully!");
        }

        // =====================================
        // 4. GET RECORDS BY ID
        // =====================================

        public Vehicle? GetVehicleById(int vehicleId)
        {
            return Vehicles.FirstOrDefault(
                v => v.VehicleId == vehicleId);
        }

        public Customer? GetCustomerById(int customerId)
        {
            return Customers.FirstOrDefault(
                c => c.customerId == customerId);
        }

        public Rental? GetRentalById(int rentalId)
        {
            return Rentals.FirstOrDefault(
                r => r.RentalId == rentalId);
        }

        // =====================================
        // 5. DISPLAY VEHICLES
        // =====================================

        public void DisplayAllVehicles()
        {
            Console.WriteLine("\n========== ALL VEHICLES ==========");

            if (Vehicles.Count == 0)
            {
                Console.WriteLine("No vehicles found.");
                return;
            }

            foreach (Vehicle vehicle in Vehicles)
            {
                vehicle.DisplayVehicleDetails();
            }
        }

        public void DisplayAvailableVehicles()
        {
            Console.WriteLine("\n========== AVAILABLE VEHICLES ==========");

            var availableVehicles =
                Vehicles.Where(v => v.isAvailable).ToList();

            if (availableVehicles.Count == 0)
            {
                Console.WriteLine("No available vehicles.");
                return;
            }

            foreach (Vehicle vehicle in availableVehicles)
            {
                vehicle.DisplayVehicleDetails();
            }
        }

        // =====================================
        // 6. SEARCH VEHICLES
        // =====================================

        public void SearchVehicle(int vehicleId)
        {
            Vehicle? vehicle = GetVehicleById(vehicleId);

            if (vehicle == null)
            {
                Console.WriteLine("Vehicle not found!");
                return;
            }

            vehicle.DisplayVehicleDetails();
        }

        public void SearchVehicle(string vehicleName)
        {
            var results = Vehicles.Where(v =>
                v.VehicleName.Contains(
                    vehicleName,
                    StringComparison.OrdinalIgnoreCase)).ToList();

            if (results.Count == 0)
            {
                Console.WriteLine("No matching vehicles found!");
                return;
            }

            foreach (Vehicle vehicle in results)
            {
                vehicle.DisplayVehicleDetails();
            }
        }

        public void SearchVehicle(decimal maximumPrice)
        {
            var results = Vehicles.Where(
                v => v.RentalPricePerDay <= maximumPrice).ToList();

            if (results.Count == 0)
            {
                Console.WriteLine("No vehicles found in this price range!");
                return;
            }

            foreach (Vehicle vehicle in results)
            {
                vehicle.DisplayVehicleDetails();
            }
        }

        // =====================================
        // 7. REGISTER CUSTOMER
        // =====================================

        public void RegisterCustomer(
            string name,
            string email,
            string phone,
            int age,
            string city)
        {
            if (age < 18)
            {
                Console.WriteLine("Customer must be at least 18 years old!");
                return;
            }

            int newId = Customers.Count == 0
                ? 1
                : Customers.Max(c => c.customerId) + 1;

            Customer customer = new Customer(
                newId, name, email, phone, age, city);

            Customers.Add(customer);

            Console.WriteLine(
                "Customer registered successfully! Customer ID: " + newId);
        }

        // =====================================
        // 8. BOOK VEHICLE
        // =====================================

        public void BookVehicle(
            int vehicleId,
            int customerId,
            int rentalDays,
            bool insuranceRequired,
            decimal discountPercentage)
        {
            Vehicle? vehicle = GetVehicleById(vehicleId);
            Customer? customer = GetCustomerById(customerId);

            if (vehicle == null)
            {
                Console.WriteLine("Vehicle not found!");
                return;
            }

            if (customer == null)
            {
                Console.WriteLine("Customer not found!");
                return;
            }

            if (!vehicle.isAvailable)
            {
                Console.WriteLine("Vehicle is already rented!");
                return;
            }

            if (rentalDays <= 0 ||
                rentalDays > Vehicle.MAX_RENTAL_DAYS)
            {
                Console.WriteLine("Invalid rental days!");
                return;
            }

            if (discountPercentage < 0 ||
                discountPercentage > 100)
            {
                Console.WriteLine("Invalid discount percentage!");
                return;
            }

            decimal baseAmount =
                vehicle.CalculateRental(rentalDays);

            decimal insuranceCharge =
                insuranceRequired ? 500 : 0;

            decimal amountBeforeDiscount =
                baseAmount + insuranceCharge;

            decimal discount =
                amountBeforeDiscount * discountPercentage / 100;

            decimal taxableAmount =
                amountBeforeDiscount - discount;

            decimal gst =
                taxableAmount * Vehicle.GST_RATE / 100;

            decimal finalAmount =
                taxableAmount + gst;

            int rentalId = Rentals.Count == 0
                ? 1
                : Rentals.Max(r => r.RentalId) + 1;

            Rental rental = new Rental(
                rentalId,
                vehicleId,
                customer.CustomerName,
                rentalDays,
                taxableAmount,
                gst,
                finalAmount);

            Rentals.Add(rental);

            vehicle.isAvailable = false;

            Vehicle.totalBookings++;
            Vehicle.totalRevenue += finalAmount;

            Console.WriteLine("\n========== BOOKING SUCCESSFUL ==========");
            Console.WriteLine("Rental ID: " + rentalId);
            Console.WriteLine("Vehicle: " + vehicle.VehicleName);
            Console.WriteLine("Customer: " + customer.CustomerName);
            Console.WriteLine("Rental Days: " + rentalDays);
            Console.WriteLine("Base Amount: Rs. " + baseAmount);
            Console.WriteLine("Insurance: Rs. " + insuranceCharge);
            Console.WriteLine("Discount: Rs. " + discount);
            Console.WriteLine("GST: Rs. " + gst);
            Console.WriteLine("Final Amount: Rs. " + finalAmount);
        }

        // =====================================
        // 9. RETURN VEHICLE
        // =====================================

        public void ReturnVehicle(int rentalId)
        {
            Rental? rental = GetRentalById(rentalId);

            if (rental == null)
            {
                Console.WriteLine("Rental booking not found!");
                return;
            }

            if (rental.IsReturned)
            {
                Console.WriteLine("Vehicle has already been returned!");
                return;
            }

            Vehicle? vehicle = GetVehicleById(rental.VehicleId);

            if (vehicle == null)
            {
                Console.WriteLine("Associated vehicle not found!");
                return;
            }

            vehicle.isAvailable = true;
            rental.IsReturned = true;

            Console.WriteLine(
                vehicle.VehicleName + " returned successfully!");
        }

        // =====================================
        // 10. CALCULATE RENTAL BILL
        // =====================================

        public void CalculateRentalBill(int rentalId)
        {
            Rental? rental = GetRentalById(rentalId);

            if (rental == null)
            {
                Console.WriteLine("Rental booking not found!");
                return;
            }

            rental.DisplayRentalDetails();
        }

        // =====================================
        // 11. DISPLAY BOOKING HISTORY
        // =====================================

        public void DisplayBookingHistory()
        {
            Console.WriteLine("\n========== BOOKING HISTORY ==========");

            if (Rentals.Count == 0)
            {
                Console.WriteLine("No bookings found.");
                return;
            }

            foreach (Rental rental in Rentals)
            {
                rental.DisplayRentalDetails();
            }
        }
    }
}
