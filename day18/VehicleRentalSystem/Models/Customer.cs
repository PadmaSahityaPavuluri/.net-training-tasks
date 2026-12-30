
using System;

namespace VehicleRentalSystem.Models
{
    public class Customer
    {
        // =====================================
        // INSTANCE FIELDS
        // =====================================

        public int customerId;
        private string customerPin = "";

        // =====================================
        // AUTO-IMPLEMENTED PROPERTIES
        // =====================================

        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string PhoneNumber { get; set; }

        public int Age { get; set; }
        public string City { get; set; }

        // =====================================
        // WRITE-ONLY PROPERTY
        // =====================================

        public string CustomerPin
        {
            set
            {
                if (value.Length == 4 &&
                    int.TryParse(value, out _))
                {
                    customerPin = value;
                    Console.WriteLine("Customer PIN accepted.");
                }
                else
                {
                    customerPin = "";
                    Console.WriteLine(
                        "Invalid PIN! Enter exactly four digits.");
                }
            }
        }

        // =====================================
        // PARAMETERIZED CONSTRUCTOR
        // =====================================

        public Customer(int customerId, string customerName,
                        string customerEmail, string phoneNumber,
                        int age, string city)
        {
            this.customerId = customerId;
            CustomerName = customerName;
            CustomerEmail = customerEmail;
            PhoneNumber = phoneNumber;
            Age = age;
            City = city;
        }

        // =====================================
        // REGISTER CUSTOMER METHOD
        // =====================================

        public void RegisterCustomer(
            string customerName,
            string email,
            string phoneNumber,
            int age,
            string city)
        {
            CustomerName = customerName;
            CustomerEmail = email;
            PhoneNumber = phoneNumber;
            Age = age;
            City = city;

            Console.WriteLine("\nCustomer registered successfully!");
        }

        // =====================================
        // DISPLAY CUSTOMER DETAILS
        // =====================================

        public void DisplayCustomerDetails()
        {
            Console.WriteLine("\n--- CUSTOMER DETAILS ---");

            Console.WriteLine("Customer ID: " + customerId);
            Console.WriteLine("Customer Name: " + CustomerName);
            Console.WriteLine("Email: " + CustomerEmail);
            Console.WriteLine("Phone: " + PhoneNumber);
            Console.WriteLine("Age: " + Age);
            Console.WriteLine("City: " + City);
        }
    }
}
