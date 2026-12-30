namespace HttpResponseHandler.Exceptions.ClientErrors
{
    public class UnauthorizedException : ClientErrorException
    {
        public UnauthorizedException(string requestUrl)
            : base(401, "Unauthorized", requestUrl,
                "Authentication is required or has failed.")
        {
        }
    }
}