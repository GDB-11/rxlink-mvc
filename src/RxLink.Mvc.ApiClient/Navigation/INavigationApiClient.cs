namespace RxLink.Mvc.ApiClient.Navigation;

public interface INavigationApiClient
{
    /// <summary>GET /api/navigation — módulos/ítems filtrados por rol para el usuario autenticado.</summary>
    Task<NavigationResponse> GetNavigationAsync(CancellationToken ct = default);
}
