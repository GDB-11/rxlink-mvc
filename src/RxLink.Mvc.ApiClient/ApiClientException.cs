namespace RxLink.Mvc.ApiClient;

public sealed class ApiClientException : Exception
{
    public int StatusCode { get; }

    public ApiClientException(int statusCode, string message) : base(message)
    {
        StatusCode = statusCode;
    }
}
