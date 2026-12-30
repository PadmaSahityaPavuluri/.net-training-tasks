
using System;
using System.Collections.Generic;

using HttpResponseHandler.Models;
using HttpResponseHandler.Exceptions;
using HttpResponseHandler.Exceptions.Redirection;
using HttpResponseHandler.Exceptions.ClientErrors;
using HttpResponseHandler.Exceptions.ServerErrors;

namespace HttpResponseHandler.Services
{
    public class HttpResponseService
    {
        private int totalRequests = 0;
        private int successfulResponses = 0;
        private int redirectionResponses = 0;
        private int clientSideErrors = 0;
        private int serverSideErrors = 0;

        private List<string> requestHistory = new List<string>();

        // 1. Process Request
        public void ProcessRequest(string url)
        {
            totalRequests++;

            Console.WriteLine("\nProcessing request...");
            Console.WriteLine($"URL: {url}");
            Console.WriteLine($"Request Number: {totalRequests}");
        }

        // 2. Validate Request
        public void ValidateRequest(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                throw new BadRequestException(url ?? "");

            Console.WriteLine("Request validation successful.");
        }

        // 3. Authenticate User
        public void AuthenticateUser(bool isAuthenticated, string url)
        {
            if (!isAuthenticated)
                throw new UnauthorizedException(url);

            Console.WriteLine("User authentication successful.");
        }

        // 4. Authorize User
        public void AuthorizeUser(bool hasPermission, string url)
        {
            if (!hasPermission)
                throw new ForbiddenException(url);

            Console.WriteLine("User authorization successful.");
        }

        // 5. Find Resource
        public void FindResource(bool resourceExists, string url)
        {
            if (!resourceExists)
                throw new NotFoundException(url);

            Console.WriteLine("Requested resource found.");
        }

        // 6. Redirect Request
        public void RedirectRequest(
            int statusCode,
            string requestUrl,
            string redirectUrl,
            string httpMethod)
        {
            Console.WriteLine($"Redirecting {httpMethod} request...");

            switch (statusCode)
            {
                case 301:
                    throw new MovedPermanentlyException(requestUrl, redirectUrl);

                case 302:
                    throw new FoundRedirectException(requestUrl, redirectUrl);

                case 303:
                    throw new SeeOtherException(requestUrl, redirectUrl);

                case 307:
                    throw new TemporaryRedirectException(requestUrl, redirectUrl);

                case 308:
                    throw new PermanentRedirectException(requestUrl, redirectUrl);

                default:
                    throw new ArgumentException("Invalid redirection status code.");
            }
        }

        // 7. Handle HTTP Status Codes
        public ApiResponse HandleResponse(
            int statusCode,
            string url,
            string httpMethod = "GET")
        {
            switch (statusCode)
            {
                // SUCCESS RESPONSES
                case 200:
                    return new ApiResponse(
                        200, "OK",
                        "Request processed successfully.",
                        "Sample response data", DateTime.Now);

                case 201:
                    return new ApiResponse(
                        201, "Created",
                        "Resource created successfully.",
                        "New resource", DateTime.Now);

                case 202:
                    return new ApiResponse(
                        202, "Accepted",
                        "Request accepted for processing.",
                        null, DateTime.Now);

                case 204:
                    return new ApiResponse(
                        204, "No Content",
                        "Request completed successfully with no content.",
                        null, DateTime.Now);

                // REDIRECTION RESPONSES
                case 301:
                case 302:
                case 303:
                case 307:
                case 308:
                    RedirectRequest(
                        statusCode,
                        url,
                        "https://example.com/new-resource",
                        httpMethod);
                    break;

                case 304:
                    return new ApiResponse(
                        304, "Not Modified",
                        "Cached response can be used.",
                        "Cached resource data", DateTime.Now);

                // CLIENT ERRORS
                case 400:
                    throw new BadRequestException(url);

                case 401:
                    throw new UnauthorizedException(url);

                case 403:
                    throw new ForbiddenException(url);

                case 404:
                    throw new NotFoundException(url);

                case 405:
                    throw new MethodNotAllowedException(url);

                case 408:
                    throw new RequestTimeoutException(url);

                case 409:
                    throw new ConflictException(url);

                case 422:
                    throw new UnprocessableContentException(url);

                case 429:
                    throw new TooManyRequestsException(url);

                // SERVER ERRORS
                case 500:
                    throw new InternalServerErrorException(url);

                case 501:
                    throw new HttpResponseHandler.Exceptions.ServerErrors.NotImplementedException(url);

                case 502:
                    throw new BadGatewayException(url);

                case 503:
                    throw new ServiceUnavailableException(url);

                case 504:
                    throw new GatewayTimeoutException(url);

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(statusCode),
                        "Unsupported HTTP status code.");
            }

            throw new InvalidOperationException(
                "Unexpected response handling flow.");
        }

        // 8. Display HTTP Response
        public void DisplayResponse(ApiResponse response)
        {
            Console.WriteLine("\n========== HTTP RESPONSE ==========");
            Console.WriteLine($"Status Code : {response.StatusCode}");
            Console.WriteLine($"Status Name : {response.StatusName}");
            Console.WriteLine($"Message     : {response.Message}");
            Console.WriteLine($"Data        : {response.Data ?? "No data"}");
            Console.WriteLine($"Timestamp   : {response.Timestamp}");
            Console.WriteLine("===================================");
        }

        // 9. Add Request History
        public void AddToHistory(string details)
        {
            requestHistory.Add(
                $"{DateTime.Now:dd-MM-yyyy HH:mm:ss} - {details}");
        }

        // 10. Display Request History
        public void DisplayHistory()
        {
            Console.WriteLine("\n========== REQUEST HISTORY ==========");

            if (requestHistory.Count == 0)
            {
                Console.WriteLine("No request history available.");
                return;
            }

            foreach (string item in requestHistory)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("=====================================");
        }

        // 11. Update Statistics
        public void UpdateStatistics(string category)
        {
            switch (category.ToLower())
            {
                case "success":
                    successfulResponses++;
                    break;

                case "redirection":
                    redirectionResponses++;
                    break;

                case "client":
                    clientSideErrors++;
                    break;

                case "server":
                    serverSideErrors++;
                    break;
            }
        }

        // 12. Get Statistics Using Named Tuple
        public (
            int TotalRequests,
            int SuccessfulResponses,
            int RedirectionResponses,
            int ClientSideErrors,
            int ServerSideErrors
        ) GetStatistics()
        {
            return (
                totalRequests,
                successfulResponses,
                redirectionResponses,
                clientSideErrors,
                serverSideErrors
            );
        }

        // 13. Display Statistics
        public void DisplayStatistics()
        {
            var stats = GetStatistics();

            Console.WriteLine("\n========== HTTP STATISTICS ==========");
            Console.WriteLine($"Total Requests        : {stats.TotalRequests}");
            Console.WriteLine($"Successful Responses  : {stats.SuccessfulResponses}");
            Console.WriteLine($"Redirection Responses : {stats.RedirectionResponses}");
            Console.WriteLine($"Client-side Errors    : {stats.ClientSideErrors}");
            Console.WriteLine($"Server-side Errors    : {stats.ServerSideErrors}");
            Console.WriteLine("=====================================");
        }

        // 14. Handle Request with Custom Exceptions
        public void HandleRequest(
            int statusCode,
            string url,
            string httpMethod = "GET")
        {
            ProcessRequest(url);

            try
            {
                ValidateRequest(url);

                ApiResponse response = HandleResponse(
                    statusCode, url, httpMethod);

                DisplayResponse(response);

                if (statusCode >= 200 && statusCode <= 299)
                {
                    UpdateStatistics("success");
                }
                else if (statusCode == 304)
                {
                    UpdateStatistics("redirection");
                }

                AddToHistory(
                    $"{statusCode} - {response.StatusName} - Success");
            }

            // SPECIFIC REDIRECTION EXCEPTIONS
            catch (MovedPermanentlyException ex)
            {
                UpdateStatistics("redirection");
                AddToHistory($"{ex.StatusCode} - {ex.StatusName}");
                Console.WriteLine($"Redirect URL: {ex.RedirectUrl}");
            }
            catch (FoundRedirectException ex)
            {
                UpdateStatistics("redirection");
                AddToHistory($"{ex.StatusCode} - {ex.StatusName}");
                Console.WriteLine($"Redirect URL: {ex.RedirectUrl}");
            }
            catch (SeeOtherException ex)
            {
                UpdateStatistics("redirection");
                AddToHistory($"{ex.StatusCode} - {ex.StatusName}");
                Console.WriteLine($"Redirect URL: {ex.RedirectUrl}");
            }
            catch (TemporaryRedirectException ex)
            {
                UpdateStatistics("redirection");
                AddToHistory($"{ex.StatusCode} - {ex.StatusName}");
                Console.WriteLine($"Redirect URL: {ex.RedirectUrl}");
            }
            catch (PermanentRedirectException ex)
            {
                UpdateStatistics("redirection");
                AddToHistory($"{ex.StatusCode} - {ex.StatusName}");
                Console.WriteLine($"Redirect URL: {ex.RedirectUrl}");
            }

            // PARENT REDIRECTION EXCEPTION
            catch (RedirectionException ex)
            {
                UpdateStatistics("redirection");
                AddToHistory($"{ex.StatusCode} - {ex.StatusName}");
                Console.WriteLine(ex.Message);
            }

            // CLIENT EXCEPTIONS WITH FILTERS
            catch (ClientErrorException ex) when (ex.StatusCode == 401)
            {
                UpdateStatistics("client");
                AddToHistory($"{ex.StatusCode} - Unauthorized");
                Console.WriteLine($"Authentication error: {ex.Message}");
            }
            catch (ClientErrorException ex) when (ex.StatusCode == 403)
            {
                UpdateStatistics("client");
                AddToHistory($"{ex.StatusCode} - Forbidden");
                Console.WriteLine($"Authorization error: {ex.Message}");
            }
            catch (ClientErrorException ex)
            {
                UpdateStatistics("client");
                AddToHistory($"{ex.StatusCode} - {ex.StatusName}");
                Console.WriteLine($"Client error: {ex.Message}");
            }

            // SERVER EXCEPTIONS
            catch (ServerErrorException ex)
            {
                UpdateStatistics("server");
                AddToHistory($"{ex.StatusCode} - {ex.StatusName}");
                Console.WriteLine($"Server error: {ex.Message}");
            }

            // BASE HTTP EXCEPTION
            catch (HttpResponseException ex)
            {
                AddToHistory($"{ex.StatusCode} - {ex.StatusName}");
                Console.WriteLine($"HTTP error: {ex.Message}");
            }

            // INVALID STATUS CODE
            catch (ArgumentOutOfRangeException ex)
            {
                AddToHistory($"Invalid status code - {statusCode}");
                Console.WriteLine($"Invalid input: {ex.Message}");
            }

            // GENERAL EXCEPTION
            catch (Exception ex)
            {
                AddToHistory($"Unexpected error - {ex.Message}");
                Console.WriteLine($"Unexpected error: {ex.Message}");
            }

            // FINALLY BLOCK
            finally
            {
                Console.WriteLine("\n========== REQUEST COMPLETED ==========");
                Console.WriteLine($"Timestamp      : {DateTime.Now}");
                Console.WriteLine($"Total Requests : {GetTotalRequests()}");
                Console.WriteLine("========================================");
            }
        }

        // 15. Get Total Requests
        public int GetTotalRequests()
        {
            return totalRequests;
        }
    }
}
