using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RxLink.Mvc.ApiClient.Users;
using RxLink.Mvc.Web.ViewModels.Users;

namespace RxLink.Mvc.Web.Controllers;

[Authorize(Roles = "Administrador")]
[Route("usuarios")]
public sealed class UsersController : Controller
{
    private readonly IUserApiClient _userApiClient;
    private const int PageSize = 20;

    public UsersController(IUserApiClient userApiClient)
    {
        _userApiClient = userApiClient;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(int page = 1, string? search = null)
    {
        var model = await BuildListViewModelAsync(page, search);
        return View(model);
    }

    /// <summary>Destino htmx para el buscador y los controles de paginación.</summary>
    [HttpGet("table")]
    public async Task<IActionResult> Table(int page = 1, string? search = null)
    {
        var model = await BuildListViewModelAsync(page, search);
        return PartialView("_Table", model);
    }

    private async Task<UserListViewModel> BuildListViewModelAsync(int page, string? search)
    {
        var result = await _userApiClient.GetPageAsync(page, PageSize, search, role: null, specialtyCode: null);
        return new UserListViewModel(result.Items, result.Page, result.PageSize, result.TotalCount, result.TotalPages, search);
    }
}
