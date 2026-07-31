using System.Text.Json;

namespace RxLink.Mvc.ApiClient;

/// <summary>
/// Opciones JSON compartidas para todos los clientes tipados: camelCase + coincidencia
/// sin distinción de mayúsculas, de modo que los requests/responses coincidan con las
/// convenciones por defecto de ASP.NET Core (Web) de rxlink-api sin importar cómo estén
/// nombradas las propiedades C# de un DTO.
/// </summary>
internal static class RxLinkJsonOptions
{
    public static readonly JsonSerializerOptions Default = new(JsonSerializerDefaults.Web);
}
