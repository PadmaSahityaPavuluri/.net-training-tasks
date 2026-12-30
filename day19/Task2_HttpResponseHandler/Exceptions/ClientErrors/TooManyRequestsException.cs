namespace HttpResponseHandler.Exceptions.ClientErrors
{
    public class TooManyRequestsException : ClientErrorException
    {
        public TooManyRequestsException(string requestUrl)
            : base(429, "Too Many Requests", requestUrl,
                "Too many requests have been sent in a given amount of time.")
        {
        }
    }
}
