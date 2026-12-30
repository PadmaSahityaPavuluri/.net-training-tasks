namespace VehicleRentalSystem.Models
{
    public class RentalConfiguration
    {
        public decimal GSTRate { get; private set; }
        public int MaximumRentalDays { get; private set; }
        public decimal InsuranceCharge { get; private set; }

        // Private constructor
        private RentalConfiguration()
        {
            GSTRate = 18;
            MaximumRentalDays = 30;
            InsuranceCharge = 500;
        }

        // Static factory method
        public static RentalConfiguration CreateConfiguration()
        {
            return new RentalConfiguration();
        }

        public void DisplayConfiguration()
        {
            System.Console.WriteLine("\n--- RENTAL CONFIGURATION ---");
            System.Console.WriteLine("GST Rate: " + GSTRate + "%");
            System.Console.WriteLine("Maximum Rental Days: " + MaximumRentalDays);
            System.Console.WriteLine("Insurance Charge: Rs. " + InsuranceCharge);
        }
    }
}