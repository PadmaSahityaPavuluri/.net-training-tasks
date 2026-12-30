namespace HttpResponseHandler.Exceptions.ClientErrors
{
    public class ConflictException : ClientErrorException
    {
        public ConflictException(string requestUrl)
            : base(409, "Conflict", requestUrl,
                "The request conflicts with the current state of the resource.")
        {
        }
    }
}