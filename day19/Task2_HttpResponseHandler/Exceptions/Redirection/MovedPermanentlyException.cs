
namespace HttpResponseHandler.Exceptions.Redirection
{
    public class MovedPermanentlyException : RedirectionException
    {
        public MovedPermanentlyException(string requestUrl, string redirectUrl)
            : base(
                301,
                "Moved Permanently",
                requestUrl,
                redirectUrl,
                "The requested resource has moved permanently."
            )
        {
        }
    }
}
