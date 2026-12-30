namespace HttpResponseHandler.Exceptions.ClientErrors
{
    public class RequestTimeoutException : ClientErrorException
    {
        public RequestTimeoutException(string requestUrl)
            : base(408, "Request Timeout", requestUrl,
                "The server timed out waiting for the request.")
        {
        }
    }
}