namespace HttpResponseHandler.Exceptions.ClientErrors
{
    public class UnprocessableContentException : ClientErrorException
    {
        public UnprocessableContentException(string requestUrl)
            : base(422, "Unprocessable Content", requestUrl,
                "The request is valid but contains instructions that cannot be processed.")
        {
        }
    }
}