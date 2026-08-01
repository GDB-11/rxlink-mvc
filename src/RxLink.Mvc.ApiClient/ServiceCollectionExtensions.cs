using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using RxLink.Mvc.ApiClient.Appointments;
using RxLink.Mvc.ApiClient.Auth;
using RxLink.Mvc.ApiClient.Navigation;
using RxLink.Mvc.ApiClient.Patients;
using RxLink.Mvc.ApiClient.Prescriptions;
using RxLink.Mvc.ApiClient.Specialties;

namespace RxLink.Mvc.ApiClient;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registra cada cliente tipado de rxlink-api vía IHttpClientFactory. Se llama una
    /// única vez desde Program.cs. Al agregar el cliente de API de una nueva feature,
    /// registrarlo aquí de la misma forma que SpecialtyApiClient — BaseAddress desde
    /// Api:BaseUrl, más AddHttpMessageHandler&lt;AuthTokenHandler&gt;() salvo que el
    /// endpoint sea anónimo como el propio auth.
    /// </summary>
    public static void AddRxLinkApiClients(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpContextAccessor();
        services.Configure<ApiClientOptions>(configuration.GetSection(ApiClientOptions.SectionName));

        string baseUrl = configuration[$"{ApiClientOptions.SectionName}:BaseUrl"]
                         ?? throw new InvalidOperationException(
                             $"Missing required configuration '{ApiClientOptions.SectionName}:BaseUrl' (rxlink-api's base URL).");

        services.AddTransient<AuthTokenHandler>();

        // Anónimo — sin AuthTokenHandler, este cliente emite/refresca los tokens por sí mismo.
        services.AddHttpClient<IAuthApiClient, AuthApiClient>(client => client.BaseAddress = new Uri(baseUrl));

        // Clientes autenticados — adjuntan el Bearer y refrescan en 401 vía AuthTokenHandler.
        services.AddHttpClient<INavigationApiClient, NavigationApiClient>(client => client.BaseAddress = new Uri(baseUrl))
            .AddHttpMessageHandler<AuthTokenHandler>();

        services.AddHttpClient<ISpecialtyApiClient, SpecialtyApiClient>(client => client.BaseAddress = new Uri(baseUrl))
            .AddHttpMessageHandler<AuthTokenHandler>();

        services.AddHttpClient<IAppointmentApiClient, AppointmentApiClient>(client => client.BaseAddress = new Uri(baseUrl))
            .AddHttpMessageHandler<AuthTokenHandler>();

        services.AddHttpClient<IPrescriptionApiClient, PrescriptionApiClient>(client => client.BaseAddress = new Uri(baseUrl))
            .AddHttpMessageHandler<AuthTokenHandler>();

        services.AddHttpClient<IPatientApiClient, PatientApiClient>(client => client.BaseAddress = new Uri(baseUrl))
            .AddHttpMessageHandler<AuthTokenHandler>();
    }
}
