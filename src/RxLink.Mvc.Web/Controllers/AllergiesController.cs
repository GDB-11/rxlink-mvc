using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RxLink.Mvc.ApiClient;
using RxLink.Mvc.ApiClient.Allergies;
using RxLink.Mvc.Web.ViewModels.Allergies;

namespace RxLink.Mvc.Web.Controllers;

[Authorize(Roles = "Administrador,Doctor")]
[Route("configuracion/alergias")]
public sealed class AllergiesController : Controller
{
    private readonly IAllergyApiClient _allergyApiClient;
    private const int PageSize = 20;

    public AllergiesController(IAllergyApiClient allergyApiClient)
    {
        _allergyApiClient = allergyApiClient;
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
    public IActionResult Form(string? code = null, string? name = null, string? description = null, int page = 1, string? search = null)
    {
        var form = new AllergyFormViewModel { AllergyCode = code, Name = name ?? string.Empty, Description = description };
        return PartialView("_FormModal", new AllergyFormModalViewModel(form, page, search));
    }

    // El parámetro se llama "form" (no "model") porque los campos de la vista se envían
    // como "Form.Name", etc. (asp-for="Form.Name" sobre un AllergyFormModalViewModel) —
    // ver la nota equivalente en SpecialtiesController.
    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Create(AllergyFormViewModel form, int page, string? search) =>
        SaveAsync(form, page, search, () => _allergyApiClient.CreateAsync(new AllergyRequestBody(form.Name.Trim(), NormalizeDescription(form.Description))));

    [HttpPut("{code}")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Update(string code, AllergyFormViewModel form, int page, string? search)
    {
        form.AllergyCode = code;
        return SaveAsync(form, page, search, () => _allergyApiClient.UpdateAsync(code, new AllergyRequestBody(form.Name.Trim(), NormalizeDescription(form.Description))));
    }

    [HttpGet("{code}/deactivate-confirm")]
    public IActionResult DeactivateConfirm(string code, string name, int page = 1, string? search = null) =>
        PartialView("_DeactivateConfirmModal", new AllergyConfirmModalViewModel(new AllergyConfirmViewModel(code, name), page, search));

    [HttpGet("{code}/activate-confirm")]
    public IActionResult ActivateConfirm(string code, string name, int page = 1, string? search = null) =>
        PartialView("_ActivateConfirmModal", new AllergyConfirmModalViewModel(new AllergyConfirmViewModel(code, name), page, search));

    [HttpPatch("{code}/deactivate")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Deactivate(string code, string name, int page, string? search) =>
        ToggleStatusAsync(code, name, page, search, "_DeactivateConfirmModal", "Error al desactivar alergia.",
            () => _allergyApiClient.DeactivateAsync(code));

    [HttpPatch("{code}/activate")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Activate(string code, string name, int page, string? search) =>
        ToggleStatusAsync(code, name, page, search, "_ActivateConfirmModal", "Error al activar alergia.",
            () => _allergyApiClient.ActivateAsync(code));

    private async Task<AllergyListViewModel> BuildListViewModelAsync(int page, string? search)
    {
        var result = await _allergyApiClient.GetPageAsync(page, PageSize, search);
        return new AllergyListViewModel(result.Items, result.Page, result.PageSize, result.TotalCount, result.TotalPages, search);
    }

    private static string? NormalizeDescription(string? description) =>
        string.IsNullOrWhiteSpace(description) ? null : description.Trim();

    private async Task<IActionResult> SaveAsync(
        AllergyFormViewModel model,
        int page,
        string? search,
        Func<Task> save)
    {
        if (!ModelState.IsValid)
        {
            Response.Headers.Append("HX-Retarget", "#modal");
            Response.Headers.Append("HX-Reswap", "innerHTML");
            return PartialView("_FormModal", new AllergyFormModalViewModel(model, page, search));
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
            return PartialView("_FormModal", new AllergyFormModalViewModel(model, page, search));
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
            var confirmModel = new AllergyConfirmViewModel(code, name, ex.Message);
            return PartialView(confirmPartialName, new AllergyConfirmModalViewModel(confirmModel, page, search));
        }
        catch (HttpRequestException)
        {
            Response.Headers.Append("HX-Retarget", "#modal");
            Response.Headers.Append("HX-Reswap", "innerHTML");
            var confirmModel = new AllergyConfirmViewModel(code, name, errorMessage);
            return PartialView(confirmPartialName, new AllergyConfirmModalViewModel(confirmModel, page, search));
        }

        Response.Headers.Append("HX-Trigger", "modal:close");
        var listModel = await BuildListViewModelAsync(page, search);
        return PartialView("_Table", listModel);
    }
}
