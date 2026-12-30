namespace HttpResponseHandler.Exceptions.ClientErrors
{
    public class MethodNotAllowedException : ClientErrorException
    {
        public MethodNotAllowedException(string requestUrl)
            : base(405, "Method Not Allowed", requestUrl,
                "The HTTP method is not supported for this resource.")
        {
        }
    }
}