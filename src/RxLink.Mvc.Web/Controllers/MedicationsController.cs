using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RxLink.Mvc.ApiClient;
using RxLink.Mvc.ApiClient.Lookups;
using RxLink.Mvc.ApiClient.Medications;
using RxLink.Mvc.Web.ViewModels.Medications;

namespace RxLink.Mvc.Web.Controllers;

[Authorize(Roles = "Administrador")]
[Route("configuracion/medicamentos")]
public sealed class MedicationsController : Controller
{
    private readonly IMedicationApiClient _medicationApiClient;
    private readonly ILookupsApiClient _lookupsApiClient;
    private const int PageSize = 20;

    public MedicationsController(IMedicationApiClient medicationApiClient, ILookupsApiClient lookupsApiClient)
    {
        _medicationApiClient = medicationApiClient;
        _lookupsApiClient = lookupsApiClient;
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
    public async Task<IActionResult> Form(
        string? code = null,
        string? genericName = null,
        string? commercialName = null,
        string? concentration = null,
        int pharmaceuticalFormId = 0,
        int administrationRouteId = 0,
        int page = 1,
        string? search = null)
    {
        var form = new MedicationFormViewModel
        {
            MedicationCode = code,
            GenericName = genericName ?? string.Empty,
            CommercialName = commercialName,
            Concentration = concentration ?? string.Empty,
            PharmaceuticalFormId = pharmaceuticalFormId,
            AdministrationRouteId = administrationRouteId,
        };
        return PartialView("_FormModal", await BuildFormModalViewModelAsync(form, page, search));
    }

    // El parámetro se llama "form" (no "model") porque los campos de la vista se envían
    // como "Form.GenericName", etc. — ver la nota equivalente en SpecialtiesController.
    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Create(MedicationFormViewModel form, int page, string? search) =>
        SaveAsync(form, page, search, () => _medicationApiClient.CreateAsync(ToRequestBody(form)));

    [HttpPut("{code}")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Update(string code, MedicationFormViewModel form, int page, string? search)
    {
        form.MedicationCode = code;
        return SaveAsync(form, page, search, () => _medicationApiClient.UpdateAsync(code, ToRequestBody(form)));
    }

    [HttpGet("{code}/deactivate-confirm")]
    public IActionResult DeactivateConfirm(string code, string genericName, int page = 1, string? search = null) =>
        PartialView("_DeactivateConfirmModal", new MedicationConfirmModalViewModel(new MedicationConfirmViewModel(code, genericName), page, search));

    [HttpGet("{code}/activate-confirm")]
    public IActionResult ActivateConfirm(string code, string genericName, int page = 1, string? search = null) =>
        PartialView("_ActivateConfirmModal", new MedicationConfirmModalViewModel(new MedicationConfirmViewModel(code, genericName), page, search));

    [HttpPatch("{code}/deactivate")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Deactivate(string code, string genericName, int page, string? search) =>
        ToggleStatusAsync(code, genericName, page, search, "_DeactivateConfirmModal", "Error al desactivar medicamento.",
            () => _medicationApiClient.DeactivateAsync(code));

    [HttpPatch("{code}/activate")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Activate(string code, string genericName, int page, string? search) =>
        ToggleStatusAsync(code, genericName, page, search, "_ActivateConfirmModal", "Error al activar medicamento.",
            () => _medicationApiClient.ActivateAsync(code));

    private async Task<MedicationListViewModel> BuildListViewModelAsync(int page, string? search)
    {
        var result = await _medicationApiClient.GetPageAsync(page, PageSize, search);
        return new MedicationListViewModel(result.Items, result.Page, result.PageSize, result.TotalCount, result.TotalPages, search);
    }

    private async Task<MedicationFormModalViewModel> BuildFormModalViewModelAsync(MedicationFormViewModel form, int page, string? search)
    {
        var lookups = await _lookupsApiClient.GetMedicationLookupsAsync();
        return new MedicationFormModalViewModel(form, lookups.PharmaceuticalForms, lookups.AdministrationRoutes, page, search);
    }

    private static MedicationRequestBody ToRequestBody(MedicationFormViewModel form) => new(
        form.PharmaceuticalFormId,
        form.AdministrationRouteId,
        form.GenericName.Trim(),
        string.IsNullOrWhiteSpace(form.CommercialName) ? null : form.CommercialName.Trim(),
        form.Concentration.Trim());

    private async Task<IActionResult> SaveAsync(
        MedicationFormViewModel model,
        int page,
        string? search,
        Func<Task> save)
    {
        if (!ModelState.IsValid)
        {
            Response.Headers.Append("HX-Retarget", "#modal");
            Response.Headers.Append("HX-Reswap", "innerHTML");
            return PartialView("_FormModal", await BuildFormModalViewModelAsync(model, page, search));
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
            return PartialView("_FormModal", await BuildFormModalViewModelAsync(model, page, search));
        }

        Response.Headers.Append("HX-Trigger", "modal:close");
        var listModel = await BuildListViewModelAsync(page, search);
        return PartialView("_Table", listModel);
    }

    private async Task<IActionResult> ToggleStatusAsync(
        string code,
        string genericName,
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
            var confirmModel = new MedicationConfirmViewModel(code, genericName, ex.Message);
            return PartialView(confirmPartialName, new MedicationConfirmModalViewModel(confirmModel, page, search));
        }
        catch (HttpRequestException)
        {
            Response.Headers.Append("HX-Retarget", "#modal");
            Response.Headers.Append("HX-Reswap", "innerHTML");
            var confirmModel = new MedicationConfirmViewModel(code, genericName, errorMessage);
            return PartialView(confirmPartialName, new MedicationConfirmModalViewModel(confirmModel, page, search));
        }

        Response.Headers.Append("HX-Trigger", "modal:close");
        var listModel = await BuildListViewModelAsync(page, search);
        return PartialView("_Table", listModel);
    }
}
