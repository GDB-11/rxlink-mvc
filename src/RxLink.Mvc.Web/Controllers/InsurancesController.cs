using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RxLink.Mvc.ApiClient;
using RxLink.Mvc.ApiClient.Insurances;
using RxLink.Mvc.Web.ViewModels.Insurances;

namespace RxLink.Mvc.Web.Controllers;

[Authorize]
[Route("configuracion/seguros")]
public sealed class InsurancesController : Controller
{
    private readonly IInsuranceApiClient _insuranceApiClient;
    private const int PageSize = 20;

    public InsurancesController(IInsuranceApiClient insuranceApiClient)
    {
        _insuranceApiClient = insuranceApiClient;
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
    public IActionResult Form(Guid? code = null, string? name = null, decimal? coveragePercentage = null, int page = 1, string? search = null)
    {
        var form = new InsuranceFormViewModel
        {
            InsuranceCode = code,
            Name = name ?? string.Empty,
            CoveragePercentage = coveragePercentage ?? 0
        };
        return PartialView("_FormModal", new InsuranceFormModalViewModel(form, page, search));
    }

    // El parámetro se llama "form" (no "model") porque los campos de la vista se envían
    // como "Form.Name", etc. (asp-for="Form.Name" sobre un InsuranceFormModalViewModel) —
    // el binder de tipos complejos de MVC hace coincidir por el nombre del parámetro como
    // prefijo, así que deben coincidir.
    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Create(InsuranceFormViewModel form, int page, string? search) =>
        SaveAsync(form, page, search, () => _insuranceApiClient.CreateAsync(new InsuranceRequestBody(form.Name.Trim(), form.CoveragePercentage)));

    [HttpPut("{code:guid}")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Update(Guid code, InsuranceFormViewModel form, int page, string? search)
    {
        form.InsuranceCode = code;
        return SaveAsync(form, page, search, () => _insuranceApiClient.UpdateAsync(code, new InsuranceRequestBody(form.Name.Trim(), form.CoveragePercentage)));
    }

    [HttpGet("{code:guid}/deactivate-confirm")]
    public IActionResult DeactivateConfirm(Guid code, string name, int page = 1, string? search = null) =>
        PartialView("_DeactivateConfirmModal", new InsuranceConfirmModalViewModel(new InsuranceConfirmViewModel(code, name), page, search));

    [HttpGet("{code:guid}/activate-confirm")]
    public IActionResult ActivateConfirm(Guid code, string name, int page = 1, string? search = null) =>
        PartialView("_ActivateConfirmModal", new InsuranceConfirmModalViewModel(new InsuranceConfirmViewModel(code, name), page, search));

    [HttpPatch("{code:guid}/deactivate")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Deactivate(Guid code, string name, int page, string? search) =>
        ToggleStatusAsync(code, name, page, search, "_DeactivateConfirmModal", "Error al desactivar seguro.",
            () => _insuranceApiClient.DeactivateAsync(code));

    [HttpPatch("{code:guid}/activate")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Activate(Guid code, string name, int page, string? search) =>
        ToggleStatusAsync(code, name, page, search, "_ActivateConfirmModal", "Error al activar seguro.",
            () => _insuranceApiClient.ActivateAsync(code));

    private async Task<InsuranceListViewModel> BuildListViewModelAsync(int page, string? search)
    {
        var result = await _insuranceApiClient.GetPageAsync(page, PageSize, search);
        return new InsuranceListViewModel(result.Items, result.Page, result.PageSize, result.TotalCount, result.TotalPages, search);
    }

    private async Task<IActionResult> SaveAsync(
        InsuranceFormViewModel model,
        int page,
        string? search,
        Func<Task> save)
    {
        if (!ModelState.IsValid)
        {
            Response.Headers.Append("HX-Retarget", "#modal");
            Response.Headers.Append("HX-Reswap", "innerHTML");
            return PartialView("_FormModal", new InsuranceFormModalViewModel(model, page, search));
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
            return PartialView("_FormModal", new InsuranceFormModalViewModel(model, page, search));
        }

        Response.Headers.Append("HX-Trigger", "modal:close");
        var listModel = await BuildListViewModelAsync(page, search);
        return PartialView("_Table", listModel);
    }

    private async Task<IActionResult> ToggleStatusAsync(
        Guid code,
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
            var confirmModel = new InsuranceConfirmViewModel(code, name, ex.Message);
            return PartialView(confirmPartialName, new InsuranceConfirmModalViewModel(confirmModel, page, search));
        }
        catch (HttpRequestException)
        {
            Response.Headers.Append("HX-Retarget", "#modal");
            Response.Headers.Append("HX-Reswap", "innerHTML");
            var confirmModel = new InsuranceConfirmViewModel(code, name, errorMessage);
            return PartialView(confirmPartialName, new InsuranceConfirmModalViewModel(confirmModel, page, search));
        }

        Response.Headers.Append("HX-Trigger", "modal:close");
        var listModel = await BuildListViewModelAsync(page, search);
        return PartialView("_Table", listModel);
    }
}
