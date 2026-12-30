namespace HttpResponseHandler.Exceptions.ServerErrors
{
    public class GatewayTimeoutException : ServerErrorException
    {
        public GatewayTimeoutException(string requestUrl)
            : base(504, "Gateway Timeout", requestUrl,
                "The upstream server did not respond in time.")
        {
        }
    }
}