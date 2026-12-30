using System;

namespace VehicleRentalSystem.Models
{
    public class Rental
    {
        public int RentalId { get; set; }
        public int VehicleId { get; set; }
        public string CustomerName { get; set; }
        public int RentalDays { get; set; }
        public decimal BaseAmount { get; set; }
        public decimal GSTAmount { get; set; }
        public decimal FinalAmount { get; set; }
        public bool IsReturned { get; set; }

        public Rental(
            int rentalId,
            int vehicleId,
            string customerName,
            int rentalDays,
            decimal baseAmount,
            decimal gstAmount,
            decimal finalAmount)
        {
            RentalId = rentalId;
            VehicleId = vehicleId;
            CustomerName = customerName;
            RentalDays = rentalDays;
            BaseAmount = baseAmount;
            GSTAmount = gstAmount;
            FinalAmount = finalAmount;
            IsReturned = false;
        }

        public void DisplayRentalDetails()
        {
            Console.WriteLine("\n--- RENTAL DETAILS ---");
            Console.WriteLine("Rental ID: " + RentalId);
            Console.WriteLine("Vehicle ID: " + VehicleId);
            Console.WriteLine("Customer Name: " + CustomerName);
            Console.WriteLine("Rental Days: " + RentalDays);
            Console.WriteLine("Base Amount: Rs. " + BaseAmount);
            Console.WriteLine("GST Amount: Rs. " + GSTAmount);
            Console.WriteLine("Final Amount: Rs. " + FinalAmount);
            Console.WriteLine("Status: " + (IsReturned ? "Returned" : "Active"));
        }
    }
}