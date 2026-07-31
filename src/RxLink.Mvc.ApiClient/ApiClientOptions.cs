namespace RxLink.Mvc.ApiClient;

public sealed class ApiClientOptions
{
    public const string SectionName = "Api";

    public required string BaseUrl { get; set; }
}
