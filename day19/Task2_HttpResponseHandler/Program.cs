
using System;
using HttpResponseHandler.Services;

namespace HttpResponseHandler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            HttpResponseService service = new HttpResponseService();

            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n========================================");
                Console.WriteLine("       HTTP RESPONSE HANDLER");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Process Custom HTTP Status Code");
                Console.WriteLine("2. Test Success Responses (2xx)");
                Console.WriteLine("3. Test Redirection Responses (3xx)");
                Console.WriteLine("4. Test Client Error Responses (4xx)");
                Console.WriteLine("5. Test Server Error Responses (5xx)");
                Console.WriteLine("6. View Request History");
                Console.WriteLine("7. View HTTP Statistics");
                Console.WriteLine("8. Exit");
                Console.WriteLine("========================================");

                Console.Write("Enter your choice: ");
                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        ProcessCustomRequest(service);
                        break;

                    case "2":
                        ProcessCategory(service, new int[]
                        {
                            200, 201, 202, 204
                        }, "SUCCESS");
                        break;

                    case "3":
                        ProcessCategory(service, new int[]
                        {
                            301, 302, 303, 304, 307, 308
                        }, "REDIRECTION");
                        break;

                    case "4":
                        ProcessCategory(service, new int[]
                        {
                            400, 401, 403, 404, 405,
                            408, 409, 422, 429
                        }, "CLIENT ERROR");
                        break;

                    case "5":
                        ProcessCategory(service, new int[]
                        {
                            500, 501, 502, 503, 504
                        }, "SERVER ERROR");
                        break;

                    case "6":
                        service.DisplayHistory();
                        break;

                    case "7":
                        service.DisplayStatistics();
                        break;

                    case "8":
                        exit = true;
                        Console.WriteLine("\nThank you for using HTTP Response Handler!");
                        break;

                    default:
                        Console.WriteLine("\nInvalid menu choice. Try again.");
                        break;
                }
            }
        }

        // Process Custom Status Code
        static void ProcessCustomRequest(HttpResponseService service)
        {
            Console.Write("\nEnter HTTP Status Code: ");

            if (!int.TryParse(Console.ReadLine(), out int statusCode))
            {
                Console.WriteLine("Invalid input. Please enter a number.");
                return;
            }

            RunRequest(service, statusCode);
        }

        // Process Status Code Category
        static void ProcessCategory(
            HttpResponseService service,
            int[] statusCodes,
            string category)
        {
            Console.WriteLine($"\n========== {category} STATUS CODES ==========");

            foreach (int code in statusCodes)
            {
                Console.WriteLine(code);
            }

            Console.Write("\nSelect a status code: ");

            if (!int.TryParse(Console.ReadLine(), out int statusCode))
            {
                Console.WriteLine("Invalid input. Please enter a number.");
                return;
            }

            bool validCode = Array.Exists(
                statusCodes,
                code => code == statusCode);

            if (!validCode)
            {
                Console.WriteLine("Invalid status code for this category.");
                return;
            }

            RunRequest(service, statusCode);
        }

        // Run HTTP Request
        static void RunRequest(
            HttpResponseService service,
            int statusCode)
        {
            Console.Write("\nEnter request URL (press Enter for default): ");
            string url = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(url))
            {
                url = "https://example.com/api/resource";
            }

            Console.Write("Enter HTTP method (GET/POST/PUT/DELETE): ");
            string method = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(method))
            {
                method = "GET";
            }

            service.HandleRequest(statusCode, url, method);
        }
    }
}
