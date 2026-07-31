using System.Net.Http.Json;

namespace RxLink.Mvc.ApiClient;

internal static class HttpResponseMessageExtensions
{
    /// <summary>
    /// Lanza ApiClientException con el mensaje de error de la API si la respuesta falló.
    /// </summary>
    public static async Task EnsureApiSuccessAsync(this HttpResponseMessage response, CancellationToken ct = default)
    {
        if (response.IsSuccessStatusCode) return;

        string message = response.ReasonPhrase ?? "Request failed";
        try
        {
            var body = await response.Content.ReadFromJsonAsync<ApiErrorBody>(cancellationToken: ct);
            if (!string.IsNullOrWhiteSpace(body?.Message)) message = body!.Message!;
        }
        catch
        {
            // El cuerpo no era JSON o estaba vacío.
        }

        throw new ApiClientException((int)response.StatusCode, message);
    }

    private sealed class ApiErrorBody
    {
        public string? Message { get; init; }
    }
}
