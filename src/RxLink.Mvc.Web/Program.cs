using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.HttpOverrides;
using RxLink.Mvc.ApiClient;
using RxLink.Mvc.ApiClient.Auth;
using RxLink.Mvc.Web.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddRxLinkApiClients(builder.Configuration);
builder.Services.AddScoped<NavigationRequestCache>();

builder.Services.AddAuthentication(RxLinkAuthConstants.CookieScheme)
    .AddCookie(RxLinkAuthConstants.CookieScheme, options =>
    {
        options.LoginPath = "/login";
        options.AccessDeniedPath = "/login";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Configura el pipeline de solicitudes HTTP.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // El valor de HSTS por defecto es 30 días. Puede que quiera cambiarlo para producción, ver https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// La app corre detrás del ingress de Azure Container Apps, que termina TLS y
// reenvía HTTP en texto plano. Sin esto, Request.Scheme siempre sería "http"
// y UseHttpsRedirection() generaría un loop de redirects. Los KnownNetworks/
// KnownProxies se limpian porque el proxy inmediato no es loopback (es el
// borde de Container Apps), que es la única capa que puede setear estos
// headers en nuestro caso.
var forwardedHeaderOptions = new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
};
forwardedHeaderOptions.KnownIPNetworks.Clear();
forwardedHeaderOptions.KnownProxies.Clear();
app.UseForwardedHeaders(forwardedHeaderOptions);

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
