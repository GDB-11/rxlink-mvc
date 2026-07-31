using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RxLink.Mvc.ApiClient;
using RxLink.Mvc.ApiClient.Specialties;
using RxLink.Mvc.Web.ViewModels.Specialties;

namespace RxLink.Mvc.Web.Controllers;

[Authorize]
[Route("configuracion/especialidades")]
public sealed class SpecialtiesController : Controller
{
    private readonly ISpecialtyApiClient _specialtyApiClient;
    private const int PageSize = 20;

    public SpecialtiesController(ISpecialtyApiClient specialtyApiClient)
    {
        _specialtyApiClient = specialtyApiClient;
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

    [HttpGet("form")]
    public IActionResult Form(string? code = null, string? name = null, int page = 1, string? search = null)
    {
        var form = new SpecialtyFormViewModel { SpecialtyCode = code, Name = name ?? string.Empty };
        return PartialView("_FormModal", new SpecialtyFormModalViewModel(form, page, search));
    }

    // El parámetro se llama "form" (no "model") porque los campos de la vista se envían
    // como "Form.Name", etc. (asp-for="Form.Name" sobre un SpecialtyFormModalViewModel) —
    // el binder de tipos complejos de MVC hace coincidir por el nombre del parámetro como
    // prefijo, así que deben coincidir.
    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Create(SpecialtyFormViewModel form, int page, string? search) =>
        SaveAsync(form, page, search, () => _specialtyApiClient.CreateAsync(new SpecialtyRequestBody(form.Name.Trim())));

    [HttpPut("{code}")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Update(string code, SpecialtyFormViewModel form, int page, string? search)
    {
        form.SpecialtyCode = code;
        return SaveAsync(form, page, search, () => _specialtyApiClient.UpdateAsync(code, new SpecialtyRequestBody(form.Name.Trim())));
    }

    [HttpGet("{code}/deactivate-confirm")]
    public IActionResult DeactivateConfirm(string code, string name, int page = 1, string? search = null) =>
        PartialView("_DeactivateConfirmModal", new SpecialtyConfirmModalViewModel(new SpecialtyConfirmViewModel(code, name), page, search));

    [HttpGet("{code}/activate-confirm")]
    public IActionResult ActivateConfirm(string code, string name, int page = 1, string? search = null) =>
        PartialView("_ActivateConfirmModal", new SpecialtyConfirmModalViewModel(new SpecialtyConfirmViewModel(code, name), page, search));

    [HttpPatch("{code}/deactivate")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Deactivate(string code, string name, int page, string? search) =>
        ToggleStatusAsync(code, name, page, search, "_DeactivateConfirmModal", "Error al desactivar especialidad.",
            () => _specialtyApiClient.DeactivateAsync(code));

    [HttpPatch("{code}/activate")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Activate(string code, string name, int page, string? search) =>
        ToggleStatusAsync(code, name, page, search, "_ActivateConfirmModal", "Error al activar especialidad.",
            () => _specialtyApiClient.ActivateAsync(code));

    private async Task<SpecialtyListViewModel> BuildListViewModelAsync(int page, string? search)
    {
        var result = await _specialtyApiClient.GetPageAsync(page, PageSize, search);
        return new SpecialtyListViewModel(result.Items, result.Page, result.PageSize, result.TotalCount, result.TotalPages, search);
    }

    private async Task<IActionResult> SaveAsync(
        SpecialtyFormViewModel model,
        int page,
        string? search,
        Func<Task> save)
    {
        if (!ModelState.IsValid)
        {
            Response.Headers.Append("HX-Retarget", "#modal");
            Response.Headers.Append("HX-Reswap", "innerHTML");
            return PartialView("_FormModal", new SpecialtyFormModalViewModel(model, page, search));
        }

        try
        {
            await save();
        }
        catch (ApiClientException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            Response.Headers.Append("HX-Retarget", "#modal");
            Response.Headers.Append("HX-Reswap", "innerHTML");
            return PartialView("_FormModal", new SpecialtyFormModalViewModel(model, page, search));
        }

        Response.Headers.Append("HX-Trigger", "modal:close");
        var listModel = await BuildListViewModelAsync(page, search);
        return PartialView("_Table", listModel);
    }

    private async Task<IActionResult> ToggleStatusAsync(
        string code,
        string name,
        int page,
        string? search,
        string confirmPartialName,
        string errorMessage,
        Func<Task> toggle)
    {
        try
        {
            await toggle();
        }
        catch (ApiClientException ex)
        {
            Response.Headers.Append("HX-Retarget", "#modal");
            Response.Headers.Append("HX-Reswap", "innerHTML");
            var confirmModel = new SpecialtyConfirmViewModel(code, name, ex.Message);
            return PartialView(confirmPartialName, new SpecialtyConfirmModalViewModel(confirmModel, page, search));
        }
        catch (HttpRequestException)
        {
            Response.Headers.Append("HX-Retarget", "#modal");
            Response.Headers.Append("HX-Reswap", "innerHTML");
            var confirmModel = new SpecialtyConfirmViewModel(code, name, errorMessage);
            return PartialView(confirmPartialName, new SpecialtyConfirmModalViewModel(confirmModel, page, search));
        }

        Response.Headers.Append("HX-Trigger", "modal:close");
        var listModel = await BuildListViewModelAsync(page, search);
        return PartialView("_Table", listModel);
    }
}
