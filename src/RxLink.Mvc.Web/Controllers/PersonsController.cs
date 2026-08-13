using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RxLink.Mvc.ApiClient;
using RxLink.Mvc.ApiClient.Lookups;
using RxLink.Mvc.ApiClient.Persons;
using RxLink.Mvc.Web.ViewModels.Persons;

namespace RxLink.Mvc.Web.Controllers;

[Authorize(Roles = "Administrador")]
[Route("usuarios/personas")]
public sealed class PersonsController : Controller
{
    private const int PageSize = 20;

    private readonly IPersonApiClient _personApiClient;
    private readonly ILookupsApiClient _lookupsApiClient;

    public PersonsController(IPersonApiClient personApiClient, ILookupsApiClient lookupsApiClient)
    {
        _personApiClient = personApiClient;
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
        Guid? code = null,
        string? names = null,
        string? surnames = null,
        DateOnly? birthDate = null,
        Guid? sexCode = null,
        string? phone = null,
        string? alternativePhone = null,
        string? email = null,
        string? address = null,
        string? emergencyContactName = null,
        string? emergencyContactPhone = null,
        Guid? documentTypeCode = null,
        string? documentNumber = null,
        int page = 1,
        string? search = null)
    {
        var form = new PersonFormViewModel
        {
            PersonCode = code,
            Names = names ?? string.Empty,
            Surnames = surnames ?? string.Empty,
            BirthDate = birthDate,
            SexCode = sexCode,
            Phone = phone ?? string.Empty,
            AlternativePhone = alternativePhone,
            Email = email ?? string.Empty,
            Address = address,
            EmergencyContactName = emergencyContactName,
            EmergencyContactPhone = emergencyContactPhone,
            DocumentTypeCode = documentTypeCode,
            DocumentNumber = documentNumber ?? string.Empty,
        };
        return PartialView("_FormModal", await BuildFormModalViewModelAsync(form, page, search));
    }

    // El parámetro se llama "form" (no "model") porque los campos de la vista se envían
    // como "Form.Names", etc. — ver la nota equivalente en SpecialtiesController.
    [HttpPost("")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Create(PersonFormViewModel form, int page, string? search) =>
        SaveAsync(form, page, search, () => _personApiClient.CreateAsync(ToRequestBody(form)));

    [HttpPut("{code:guid}")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> Update(Guid code, PersonFormViewModel form, int page, string? search)
    {
        form.PersonCode = code;
        return SaveAsync(form, page, search, () => _personApiClient.UpdateAsync(code, ToRequestBody(form)));
    }

    private async Task<PersonListViewModel> BuildListViewModelAsync(int page, string? search)
    {
        var result = await _personApiClient.GetPageAsync(page, PageSize, search);
        return new PersonListViewModel(result.Items, result.Page, result.PageSize, result.TotalCount, result.TotalPages, search);
    }

    private async Task<PersonFormModalViewModel> BuildFormModalViewModelAsync(PersonFormViewModel form, int page, string? search)
    {
        var lookups = await _lookupsApiClient.GetUserLookupsAsync();
        return new PersonFormModalViewModel(form, lookups.Sexes, lookups.DocumentTypes, page, search);
    }

    private static PersonRequestBody ToRequestBody(PersonFormViewModel form) => new(
        form.Names.Trim(),
        form.Surnames.Trim(),
        form.BirthDate!.Value,
        form.SexCode!.Value,
        form.Phone.Trim(),
        string.IsNullOrWhiteSpace(form.AlternativePhone) ? null : form.AlternativePhone.Trim(),
        form.Email.Trim(),
        string.IsNullOrWhiteSpace(form.Address) ? null : form.Address.Trim(),
        string.IsNullOrWhiteSpace(form.EmergencyContactName) ? null : form.EmergencyContactName.Trim(),
        string.IsNullOrWhiteSpace(form.EmergencyContactPhone) ? null : form.EmergencyContactPhone.Trim(),
        form.DocumentTypeCode!.Value,
        form.DocumentNumber.Trim());

    private async Task<IActionResult> SaveAsync(
        PersonFormViewModel model,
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
}
