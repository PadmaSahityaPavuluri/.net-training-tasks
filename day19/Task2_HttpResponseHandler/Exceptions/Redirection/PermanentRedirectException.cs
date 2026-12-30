
namespace HttpResponseHandler.Exceptions.Redirection
{
    public class PermanentRedirectException : RedirectionException
    {
        public PermanentRedirectException(string requestUrl, string redirectUrl)
            : base(
                308,
                "Permanent Redirect",
                requestUrl,
                redirectUrl,
                "The resource has permanently moved. The HTTP method must be preserved."
            )
        {
        }
    }
}
