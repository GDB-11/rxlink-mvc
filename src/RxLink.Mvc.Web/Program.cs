using Microsoft.AspNetCore.Http;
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

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Sesión de la API expirada (401 sin poder refrescar) → redirigir a /login en vez de 500.
app.UseMiddleware<SessionExpiredMiddleware>();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
