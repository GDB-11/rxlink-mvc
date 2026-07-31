using RxLink.Mvc.ApiClient.Navigation;

namespace RxLink.Mvc.Web.ViewModels.Navigation;

/// <summary>
/// Transporta todos los módulos (no solo el activo): cambiar la pestaña de módulo visible
/// es una interacción puramente del lado del cliente (sin refetch), así que la lista de
/// ítems de cada módulo se renderiza de antemano y se alterna con unas pocas líneas de JS
/// vanilla — ver site.js.
/// </summary>
public sealed record SidebarViewModel(
    NavigationModule[] Modules,
    string? ActiveModuleCode,
    string CurrentPath,
    string FullName,
    string Username,
    string Initials);
