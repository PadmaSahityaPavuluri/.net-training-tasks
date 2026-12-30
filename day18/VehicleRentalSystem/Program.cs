
using System;
using VehicleRentalSystem.Models;
using VehicleRentalSystem.Services;

VehicleRentalSystemManager manager =
    new VehicleRentalSystemManager();

bool running = true;

while (running)
{
    Console.WriteLine("\n========================================");
    Console.WriteLine("       VEHICLE RENTAL MANAGEMENT SYSTEM");
    Console.WriteLine("========================================");

    Console.WriteLine("1. Add Vehicle");
    Console.WriteLine("2. Display All Vehicles");
    Console.WriteLine("3. Display Available Vehicles");
    Console.WriteLine("4. Register Customer");
    Console.WriteLine("5. Search Vehicle");
    Console.WriteLine("6. Book Vehicle");
    Console.WriteLine("7. Return Vehicle");
    Console.WriteLine("8. Calculate Rental Bill");
    Console.WriteLine("9. Booking History");
    Console.WriteLine("10. Company Statistics");
    Console.WriteLine("11. Exit");

    Console.Write("\nEnter your choice: ");

    if (!int.TryParse(Console.ReadLine(), out int choice))
    {
        Console.WriteLine("Invalid input! Enter a number.");
        continue;
    }

    switch (choice)
    {
        // =================================
        // 1. ADD VEHICLE
        // =================================

        case 1:
            Console.WriteLine("\n1. Car");
            Console.WriteLine("2. Bike");
            Console.WriteLine("3. Truck");

            Console.Write("Choose vehicle type: ");

            if (!int.TryParse(Console.ReadLine(), out int type))
            {
                Console.WriteLine("Invalid vehicle type!");
                break;
            }

            Console.Write("Enter Vehicle ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid vehicle ID!");
                break;
            }

            if (manager.GetVehicleById(id) != null)
            {
                Console.WriteLine("Vehicle ID already exists!");
                break;
            }

            Console.Write("Enter Vehicle Name: ");
            string name = Console.ReadLine() ?? "";

            Console.Write("Enter Rental Price Per Day: ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal price)
                || price <= 0)
            {
                Console.WriteLine("Invalid rental price!");
                break;
            }

            Console.Write("Enter Registration Number: ");
            string registration = Console.ReadLine() ?? "";

            Vehicle? newVehicle = null;

            if (type == 1)
            {
                Console.Write("Enter Number of Seats: ");
                if (!int.TryParse(Console.ReadLine(), out int seats)
                    || seats <= 0)
                {
                    Console.WriteLine("Invalid number of seats!");
                    break;
                }

                Console.Write("Enter Fuel Type: ");
                string fuel = Console.ReadLine() ?? "";

                Console.Write("Is AC Available? (true/false): ");
                if (!bool.TryParse(Console.ReadLine(), out bool ac))
                {
                    Console.WriteLine("Enter true or false!");
                    break;
                }

                newVehicle = new Car(
                    id, name, price, registration,
                    seats, fuel, ac);
            }
            else if (type == 2)
            {
                Console.Write("Enter Engine Capacity: ");
                if (!int.TryParse(Console.ReadLine(), out int engine)
                    || engine <= 0)
                {
                    Console.WriteLine("Invalid engine capacity!");
                    break;
                }

                Console.Write("Is Helmet Available? (true/false): ");
                if (!bool.TryParse(Console.ReadLine(), out bool helmet))
                {
                    Console.WriteLine("Enter true or false!");
                    break;
                }

                Console.Write("Enter Mileage: ");
                if (!int.TryParse(Console.ReadLine(), out int mileage)
                    || mileage <= 0)
                {
                    Console.WriteLine("Invalid mileage!");
                    break;
                }

                newVehicle = new Bike(
                    id, name, price, registration,
                    engine, helmet, mileage);
            }
            else if (type == 3)
            {
                Console.Write("Enter Loading Capacity: ");
                if (!int.TryParse(Console.ReadLine(), out int capacity)
                    || capacity <= 0)
                {
                    Console.WriteLine("Invalid loading capacity!");
                    break;
                }

                Console.Write("Enter Number of Wheels: ");
                if (!int.TryParse(Console.ReadLine(), out int wheels)
                    || wheels <= 0)
                {
                    Console.WriteLine("Invalid number of wheels!");
                    break;
                }

                Console.Write("Enter Maximum Load: ");
                if (!int.TryParse(Console.ReadLine(), out int load)
                    || load <= 0)
                {
                    Console.WriteLine("Invalid maximum load!");
                    break;
                }

                newVehicle = new Truck(
                    id, name, price, registration,
                    capacity, wheels, load);
            }
            else
            {
                Console.WriteLine("Invalid vehicle type!");
                break;
            }

            if (newVehicle != null)
            {
                manager.AddVehicle(newVehicle);
            }

            break;

        // =================================
        // 2. DISPLAY ALL VEHICLES
        // =================================

        case 2:
            manager.DisplayAllVehicles();
            break;

        // =================================
        // 3. DISPLAY AVAILABLE VEHICLES
        // =================================

        case 3:
            manager.DisplayAvailableVehicles();
            break;

        // =================================
        // 4. REGISTER CUSTOMER
        // =================================

        case 4:
            Console.Write("Enter Customer Name: ");
            string customerName = Console.ReadLine() ?? "";

            Console.Write("Enter Email: ");
            string email = Console.ReadLine() ?? "";

            Console.Write("Enter Phone Number: ");
            string phone = Console.ReadLine() ?? "";

            Console.Write("Enter Age: ");
            if (!int.TryParse(Console.ReadLine(), out int age)
                || age < 18)
            {
                Console.WriteLine("Invalid age! Customer must be 18 or older.");
                break;
            }

            Console.Write("Enter City: ");
            string city = Console.ReadLine() ?? "";

            manager.RegisterCustomer(
                customerName, email, phone, age, city);

            break;

        // =================================
        // 5. SEARCH VEHICLE
        // =================================

        case 5:
            Console.WriteLine("\n1. Search by Vehicle ID");
            Console.WriteLine("2. Search by Vehicle Name");
            Console.WriteLine("3. Search by Maximum Rental Price");

            Console.Write("Choose search type: ");

            if (!int.TryParse(Console.ReadLine(), out int searchType))
            {
                Console.WriteLine("Invalid search option!");
                break;
            }

            if (searchType == 1)
            {
                Console.Write("Enter Vehicle ID: ");

                if (int.TryParse(Console.ReadLine(), out int searchId))
                {
                    manager.SearchVehicle(searchId);
                }
                else
                {
                    Console.WriteLine("Invalid vehicle ID!");
                }
            }
            else if (searchType == 2)
            {
                Console.Write("Enter Vehicle Name: ");
                string searchName = Console.ReadLine() ?? "";

                manager.SearchVehicle(searchName);
            }
            else if (searchType == 3)
            {
                Console.Write("Enter Maximum Rental Price: ");

                if (decimal.TryParse(
                    Console.ReadLine(), out decimal maxPrice)
                    && maxPrice >= 0)
                {
                    manager.SearchVehicle(maxPrice);
                }
                else
                {
                    Console.WriteLine("Invalid price!");
                }
            }
            else
            {
                Console.WriteLine("Invalid search option!");
            }

            break;

        // =================================
        // 6. BOOK VEHICLE
        // =================================

        case 6:
            Console.Write("Enter Vehicle ID: ");

            if (!int.TryParse(Console.ReadLine(), out int bookVehicleId))
            {
                Console.WriteLine("Invalid vehicle ID!");
                break;
            }

            Console.Write("Enter Customer ID: ");

            if (!int.TryParse(Console.ReadLine(), out int bookCustomerId))
            {
                Console.WriteLine("Invalid customer ID!");
                break;
            }

            Console.Write("Enter Rental Days: ");

            if (!int.TryParse(Console.ReadLine(), out int days)
                || days <= 0)
            {
                Console.WriteLine("Invalid rental days!");
                break;
            }

            Console.Write("Insurance Required? (true/false): ");

            if (!bool.TryParse(
                Console.ReadLine(), out bool insurance))
            {
                Console.WriteLine("Enter true or false!");
                break;
            }

            Console.Write("Enter Discount Percentage: ");

            if (!decimal.TryParse(
                Console.ReadLine(), out decimal discount))
            {
                Console.WriteLine("Invalid discount!");
                break;
            }

            manager.BookVehicle(
                bookVehicleId,
                bookCustomerId,
                days,
                insurance,
                discount);

            break;

        // =================================
        // 7. RETURN VEHICLE
        // =================================

        case 7:
            Console.Write("Enter Rental ID: ");

            if (int.TryParse(Console.ReadLine(), out int returnId))
            {
                manager.ReturnVehicle(returnId);
            }
            else
            {
                Console.WriteLine("Invalid rental ID!");
            }

            break;

        // =================================
        // 8. CALCULATE RENTAL BILL
        // =================================

        case 8:
            Console.Write("Enter Rental ID: ");

            if (int.TryParse(Console.ReadLine(), out int billId))
            {
                manager.CalculateRentalBill(billId);
            }
            else
            {
                Console.WriteLine("Invalid rental ID!");
            }

            break;

        // =================================
        // 9. BOOKING HISTORY
        // =================================

        case 9:
            manager.DisplayBookingHistory();
            break;

        // =================================
        // 10. COMPANY STATISTICS
        // =================================

        case 10:
            VehicleRentalManager.DisplayCompanyDetails();
            VehicleRentalManager.DisplayStatistics();
            break;

        // =================================
        // 11. EXIT
        // =================================

        case 11:
            Console.WriteLine("\nThank you for using ABC Vehicle Rentals!");
            running = false;
            break;

        default:
            Console.WriteLine("Invalid choice! Select 1 to 11.");
            break;
    }
}
