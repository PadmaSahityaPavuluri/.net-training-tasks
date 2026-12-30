namespace HttpResponseHandler.Exceptions.ServerErrors
{
    public class ServiceUnavailableException : ServerErrorException
    {
        public ServiceUnavailableException(string requestUrl)
            : base(503, "Service Unavailable", requestUrl,
                "The server is temporarily unavailable.")
        {
        }
    }
}