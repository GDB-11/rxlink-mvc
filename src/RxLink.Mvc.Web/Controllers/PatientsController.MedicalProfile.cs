using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RxLink.Mvc.ApiClient;
using RxLink.Mvc.ApiClient.Diagnostics;
using RxLink.Mvc.ApiClient.Patients;
using RxLink.Mvc.ApiClient.Persons;
using RxLink.Mvc.ApiClient.Prescriptions;
using RxLink.Mvc.Web.ViewModels.Patients;
using RxLink.Mvc.Web.ViewModels.Persons;

namespace RxLink.Mvc.Web.Controllers;

public sealed partial class PatientsController
{
    // ---------------------------------------------------------------------
    // Página principal del perfil médico
    // ---------------------------------------------------------------------

    [HttpGet("{code:guid}/perfil")]
    public async Task<IActionResult> Perfil(Guid code)
    {
        var model = await BuildProfileViewModelAsync(code);
        return View(model);
    }

    [HttpGet("{code:guid}/perfil/diagnostics")]
    public async Task<IActionResult> DiagnosticsTable(Guid code, int page = 1)
    {
        var model = await BuildDiagnosticListViewModelAsync(code, page);
        return PartialView("_DiagnosticsSection", model);
    }

    private async Task<PatientProfileViewModel> BuildProfileViewModelAsync(Guid code)
    {
        bool isDoctor = User.IsInRole("Doctor");
        bool isNurse = User.IsInRole("Enfermero");

        PatientResponse? patient = null;
        DiagnosticListViewModel? diagnostics = null;
        string? error = null;
        try
        {
            patient = await _patientApiClient.GetByCodeAsync(code);
            diagnostics = await BuildDiagnosticListViewModelAsync(code, 1);
        }
        catch (ApiClientException ex)
        {
            error = ex.Message;
        }
        catch (HttpRequestException)
        {
            error = "Error al cargar el perfil médico.";
        }

        return new PatientProfileViewModel(patient, diagnostics, isDoctor, isNurse, error);
    }

    private async Task<DiagnosticListViewModel> BuildDiagnosticListViewModelAsync(Guid patientCode, int page)
    {
        bool isDoctor = User.IsInRole("Doctor");
        bool isNurse = User.IsInRole("Enfermero");
        try
        {
            var result = await _diagnosticApiClient.GetPageAsync(patientCode, page, DiagnosticsPageSize);
            return new DiagnosticListViewModel(result.Items, result.Page, result.TotalPages, result.TotalCount, patientCode, isDoctor, isNurse);
        }
        catch (ApiClientException ex)
        {
            return new DiagnosticListViewModel([], page, 0, 0, patientCode, isDoctor, isNurse, ex.Message);
        }
    }

    // ---------------------------------------------------------------------
    // Editar persona (encabezado del perfil) — solo Doctor
    // ---------------------------------------------------------------------

    [Authorize(Roles = "Doctor")]
    [HttpGet("{code:guid}/perfil/person-edit")]
    public async Task<IActionResult> PersonEditForm(Guid code)
    {
        var patient = await _patientApiClient.GetByCodeAsync(code);
        var person = await _personApiClient.GetByCodeAsync(patient.PersonCode);
        var lookups = await _lookupsApiClient.GetUserLookupsAsync();

        var form = new PersonFormViewModel
        {
            PersonCode = person.PersonCode,
            Names = person.Names,
            Surnames = person.Surnames,
            BirthDate = person.BirthDate,
            SexCode = person.SexCode,
            Phone = person.Phone,
            AlternativePhone = person.AlternativePhone,
            Email = person.Email,
            Address = person.Address,
            EmergencyContactName = person.EmergencyContactName,
            EmergencyContactPhone = person.EmergencyContactPhone,
            DocumentTypeCode = person.DocumentTypeCode,
            DocumentNumber = person.DocumentNumber ?? string.Empty,
        };
        var modal = new PersonFormModalViewModel(form, lookups.Sexes, lookups.DocumentTypes, Page: 0, Search: null);
        return PartialView("_PersonEditModal", new PatientPersonEditViewModel(modal, code));
    }

    [Authorize(Roles = "Doctor")]
    [HttpPut("{code:guid}/perfil/person")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PersonEditSave(Guid code, PersonFormViewModel form)
    {
        if (!ModelState.IsValid)
        {
            Response.Headers.Append("HX-Retarget", "#modal");
            Response.Headers.Append("HX-Reswap", "innerHTML");
            return PartialView("_PersonEditModal", await BuildPersonEditViewModelAsync(form, code));
        }

        try
        {
            await _personApiClient.UpdateAsync(form.PersonCode!.Value, ToPersonRequestBody(form));
        }
        catch (ApiClientException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            Response.Headers.Append("HX-Retarget", "#modal");
            Response.Headers.Append("HX-Reswap", "innerHTML");
            return PartialView("_PersonEditModal", await BuildPersonEditViewModelAsync(form, code));
        }

        Response.Headers.Append("HX-Trigger", "modal:close");
        return PartialView("_ProfileHeader", await BuildProfileViewModelAsync(code));
    }

    private async Task<PatientPersonEditViewModel> BuildPersonEditViewModelAsync(PersonFormViewModel form, Guid patientCode)
    {
        var lookups = await _lookupsApiClient.GetUserLookupsAsync();
        var modal = new PersonFormModalViewModel(form, lookups.Sexes, lookups.DocumentTypes, Page: 0, Search: null);
        return new PatientPersonEditViewModel(modal, patientCode);
    }

    private static PersonRequestBody ToPersonRequestBody(PersonFormViewModel form) => new(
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

    // ---------------------------------------------------------------------
    // Alergias — solo Doctor puede agregar/editar/eliminar (la API restringe igual)
    // ---------------------------------------------------------------------

    [Authorize(Roles = "Doctor")]
    [HttpGet("{code:guid}/perfil/allergy-form")]
    public async Task<IActionResult> AllergyForm(
        Guid code,
        Guid? patientAllergyCode = null,
        Guid? allergyCode = null,
        string? allergyName = null,
        Guid? severityCode = null,
        string? notes = null)
    {
        var lookups = await _lookupsApiClient.GetPatientLookupsAsync();
        var form = new PatientAllergyFormViewModel
        {
            PatientAllergyCode = patientAllergyCode,
            AllergyCode = allergyCode,
            AllergyName = allergyName,
            SeverityCode = severityCode ?? lookups.AllergySeverities.FirstOrDefault()?.Code,
            Notes = notes,
        };
        var picker = BuildAllergyPickerFromForm(form, code);
        return PartialView("_AllergyFormModal", new PatientAllergyFormModalViewModel(form, picker, lookups.AllergySeverities, code));
    }

    [Authorize(Roles = "Doctor")]
    [HttpGet("{code:guid}/perfil/allergy-search")]
    public async Task<IActionResult> AllergySearch(Guid code, string? q)
    {
        if (string.IsNullOrWhiteSpace(q))
        {
            return PartialView("_AllergyPickerResults", new AllergyPickerViewModel(code, null, null, q, [], false));
        }

        var page = await _allergyApiClient.GetPageAsync(1, AllergyPickerPageSize, q.Trim());
        var results = page.Items
            .Where(a => a.IsActive)
            .Select(a => new AllergyPickerResultViewModel(Guid.Parse(a.AllergyCode), a.Name))
            .ToArray();
        return PartialView("_AllergyPickerResults", new AllergyPickerViewModel(code, null, null, q, results, results.Length == 0));
    }

    [Authorize(Roles = "Doctor")]
    [HttpGet("{code:guid}/perfil/allergy-select")]
    public IActionResult AllergySelect(Guid code, Guid allergyCode, string allergyName) =>
        PartialView("_AllergyPicker", new AllergyPickerViewModel(code, allergyCode, allergyName, null, [], false));

    [Authorize(Roles = "Doctor")]
    [HttpGet("{code:guid}/perfil/allergy-clear")]
    public IActionResult AllergyClear(Guid code) =>
        PartialView("_AllergyPicker", new AllergyPickerViewModel(code, null, null, null, [], false));

    private static AllergyPickerViewModel BuildAllergyPickerFromForm(PatientAllergyFormViewModel form, Guid patientCode) =>
        form.AllergyCode is Guid code
            ? new AllergyPickerViewModel(patientCode, code, form.AllergyName, null, [], false)
            : new AllergyPickerViewModel(patientCode, null, null, null, [], false);

    [Authorize(Roles = "Doctor")]
    [HttpPost("{code:guid}/perfil/allergies")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> AllergyCreate(Guid code, PatientAllergyFormViewModel form) =>
        SaveAllergyAsync(code, form, () => _patientApiClient.AddAllergyAsync(code, ToAllergyRequestBody(form)));

    [Authorize(Roles = "Doctor")]
    [HttpPut("{code:guid}/perfil/allergies/{patientAllergyCode:guid}")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> AllergyUpdate(Guid code, Guid patientAllergyCode, PatientAllergyFormViewModel form)
    {
        form.PatientAllergyCode = patientAllergyCode;
        return SaveAllergyAsync(code, form, () => _patientApiClient.UpdateAllergyAsync(code, patientAllergyCode, ToAllergyRequestBody(form)));
    }

    private async Task<IActionResult> SaveAllergyAsync(Guid patientCode, PatientAllergyFormViewModel form, Func<Task> save)
    {
        if (form.AllergyCode is null)
        {
            ModelState.AddModelError(string.Empty, "Seleccione una alergia.");
        }

        if (!ModelState.IsValid)
        {
            Response.Headers.Append("HX-Retarget", "#modal");
            Response.Headers.Append("HX-Reswap", "innerHTML");
            var lookups = await _lookupsApiClient.GetPatientLookupsAsync();
            var picker = BuildAllergyPickerFromForm(form, patientCode);
            return PartialView("_AllergyFormModal", new PatientAllergyFormModalViewModel(form, picker, lookups.AllergySeverities, patientCode));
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
            var lookups = await _lookupsApiClient.GetPatientLookupsAsync();
            var picker = BuildAllergyPickerFromForm(form, patientCode);
            return PartialView("_AllergyFormModal", new PatientAllergyFormModalViewModel(form, picker, lookups.AllergySeverities, patientCode));
        }

        Response.Headers.Append("HX-Trigger", "modal:close");
        return PartialView("_AllergiesSection", await BuildAllergiesSectionViewModelAsync(patientCode));
    }

    [Authorize(Roles = "Doctor")]
    [HttpGet("{code:guid}/perfil/allergies/{patientAllergyCode:guid}/delete-confirm")]
    public IActionResult AllergyDeleteConfirm(Guid code, Guid patientAllergyCode, string allergyName) =>
        PartialView("_AllergyDeleteConfirmModal", new PatientAllergyConfirmViewModel(code, patientAllergyCode, allergyName));

    [Authorize(Roles = "Doctor")]
    [HttpDelete("{code:guid}/perfil/allergies/{patientAllergyCode:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AllergyDelete(Guid code, Guid patientAllergyCode, string allergyName)
    {
        try
        {
            await _patientApiClient.RemoveAllergyAsync(code, patientAllergyCode);
        }
        catch (ApiClientException ex)
        {
            Response.Headers.Append("HX-Retarget", "#modal");
            Response.Headers.Append("HX-Reswap", "innerHTML");
            return PartialView("_AllergyDeleteConfirmModal", new PatientAllergyConfirmViewModel(code, patientAllergyCode, allergyName, ex.Message));
        }

        Response.Headers.Append("HX-Trigger", "modal:close");
        return PartialView("_AllergiesSection", await BuildAllergiesSectionViewModelAsync(code));
    }

    private async Task<AllergiesSectionViewModel> BuildAllergiesSectionViewModelAsync(Guid patientCode)
    {
        var patient = await _patientApiClient.GetByCodeAsync(patientCode);
        return new AllergiesSectionViewModel(patient.Allergies, patientCode, User.IsInRole("Doctor"));
    }

    private static PatientAllergyRequestBody ToAllergyRequestBody(PatientAllergyFormViewModel form) => new(
        form.AllergyCode!.Value, form.SeverityCode!.Value, string.IsNullOrWhiteSpace(form.Notes) ? null : form.Notes.Trim());

    // ---------------------------------------------------------------------
    // Diagnósticos — editar/activar/desactivar (crear pertenece a Consultas, no migrado)
    // ---------------------------------------------------------------------

    [Authorize(Roles = "Doctor")]
    [HttpGet("{code:guid}/perfil/diagnostics/{diagnosticCode:guid}/edit")]
    public IActionResult DiagnosticEditForm(Guid code, Guid diagnosticCode, string description, string diagnosedAt, string? notes, int page = 1)
    {
        var form = new DiagnosticFormViewModel
        {
            DiagnosticCode = diagnosticCode,
            Description = description,
            DiagnosedAt = DateOnly.TryParse(diagnosedAt, out var d) ? d : null,
            Notes = notes,
        };
        return PartialView("_DiagnosticFormModal", new DiagnosticFormModalViewModel(form, code, page));
    }

    [Authorize(Roles = "Doctor")]
    [HttpPut("{code:guid}/perfil/diagnostics/{diagnosticCode:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DiagnosticUpdate(Guid code, Guid diagnosticCode, DiagnosticFormViewModel form, int page)
    {
        form.DiagnosticCode = diagnosticCode;
        if (!ModelState.IsValid)
        {
            Response.Headers.Append("HX-Retarget", "#modal");
            Response.Headers.Append("HX-Reswap", "innerHTML");
            return PartialView("_DiagnosticFormModal", new DiagnosticFormModalViewModel(form, code, page));
        }

        try
        {
            await _diagnosticApiClient.UpdateAsync(diagnosticCode, new UpdateDiagnosticRequestBody(
                form.Description.Trim(), form.DiagnosedAt!.Value, string.IsNullOrWhiteSpace(form.Notes) ? null : form.Notes.Trim()));
        }
        catch (ApiClientException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            Response.Headers.Append("HX-Retarget", "#modal");
            Response.Headers.Append("HX-Reswap", "innerHTML");
            return PartialView("_DiagnosticFormModal", new DiagnosticFormModalViewModel(form, code, page));
        }

        Response.Headers.Append("HX-Trigger", "modal:close");
        return PartialView("_DiagnosticsSection", await BuildDiagnosticListViewModelAsync(code, page));
    }

    [Authorize(Roles = "Doctor")]
    [HttpGet("{code:guid}/perfil/diagnostics/{diagnosticCode:guid}/toggle-confirm")]
    public IActionResult DiagnosticToggleConfirm(Guid code, Guid diagnosticCode, bool isActive, int page = 1) =>
        PartialView("_DiagnosticToggleConfirmModal", new DiagnosticConfirmViewModel(code, diagnosticCode, isActive, page));

    [Authorize(Roles = "Doctor")]
    [HttpPatch("{code:guid}/perfil/diagnostics/{diagnosticCode:guid}/toggle")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DiagnosticToggle(Guid code, Guid diagnosticCode, bool isActive, int page)
    {
        try
        {
            if (isActive) await _diagnosticApiClient.DeactivateAsync(diagnosticCode);
            else await _diagnosticApiClient.ActivateAsync(diagnosticCode);
        }
        catch (ApiClientException ex)
        {
            Response.Headers.Append("HX-Retarget", "#modal");
            Response.Headers.Append("HX-Reswap", "innerHTML");
            return PartialView("_DiagnosticToggleConfirmModal", new DiagnosticConfirmViewModel(code, diagnosticCode, isActive, page, ex.Message));
        }

        Response.Headers.Append("HX-Trigger", "modal:close");
        return PartialView("_DiagnosticsSection", await BuildDiagnosticListViewModelAsync(code, page));
    }

    // ---------------------------------------------------------------------
    // Recetas — crear/editar solo Doctor; dispensar solo Enfermero
    // ---------------------------------------------------------------------

    [Authorize(Roles = "Doctor")]
    [HttpGet("{code:guid}/perfil/diagnostics/{diagnosticCode:guid}/prescription-form")]
    public async Task<IActionResult> PrescriptionForm(Guid code, Guid diagnosticCode, Guid? prescriptionCode = null, int page = 1)
    {
        PrescriptionResponse? existing = prescriptionCode is Guid pc
            ? await _prescriptionApiClient.GetByCodeAsync(pc)
            : null;

        var form = existing is not null
            ? new PrescriptionFormViewModel
            {
                PrescriptionCode = existing.PrescriptionCode,
                DiagnosticCode = diagnosticCode,
                Notes = existing.Notes,
                ValidUntil = existing.ValidUntil,
                Lines = existing.Details.Select(d => new PrescriptionDetailLineViewModel
                {
                    MedicationCode = d.MedicationCode,
                    Dose = d.Dose,
                    AdministrationRouteCode = d.AdministrationRouteCode,
                    FrequencyCode = d.FrequencyCode,
                    DurationDays = d.DurationDays,
                    Instructions = d.Instructions,
                }).ToList(),
            }
            : new PrescriptionFormViewModel { DiagnosticCode = diagnosticCode };

        return PartialView("_PrescriptionFormModal", await BuildPrescriptionFormModalViewModelAsync(form, code, page));
    }

    private async Task<PrescriptionFormModalViewModel> BuildPrescriptionFormModalViewModelAsync(PrescriptionFormViewModel form, Guid patientCode, int page)
    {
        var lookups = await _lookupsApiClient.GetPrescriptionLookupsAsync();
        int visibleCount = Math.Max(1, form.Lines.Count);
        var lines = new List<PrescriptionDetailLineViewModel>(form.Lines);
        while (lines.Count < MaxPrescriptionLines) lines.Add(new PrescriptionDetailLineViewModel());
        form.Lines = lines;
        return new PrescriptionFormModalViewModel(form, visibleCount, lookups.Medications, lookups.AdministrationRoutes, lookups.Frequencies, patientCode, page);
    }

    [Authorize(Roles = "Doctor")]
    [HttpPost("{code:guid}/perfil/diagnostics/{diagnosticCode:guid}/prescription")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> PrescriptionCreate(Guid code, Guid diagnosticCode, PrescriptionFormViewModel form, int page)
    {
        form.DiagnosticCode = diagnosticCode;
        return SavePrescriptionAsync(code, page, form, () => _prescriptionApiClient.CreateAsync(ToCreateRequestBody(form)));
    }

    [Authorize(Roles = "Doctor")]
    [HttpPut("{code:guid}/perfil/prescriptions/{prescriptionCode:guid}")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> PrescriptionUpdate(Guid code, Guid prescriptionCode, PrescriptionFormViewModel form, int page)
    {
        form.PrescriptionCode = prescriptionCode;
        return SavePrescriptionAsync(code, page, form, () => _prescriptionApiClient.UpdateAsync(prescriptionCode, ToUpdateRequestBody(form)));
    }

    private async Task<IActionResult> SavePrescriptionAsync(Guid patientCode, int page, PrescriptionFormViewModel form, Func<Task> save)
    {
        bool anyIncomplete = form.Lines.Any(l => l.HasAnyValue && !l.IsComplete);
        bool noneComplete = form.Lines.All(l => !l.IsComplete);
        if (anyIncomplete || noneComplete)
        {
            ModelState.AddModelError(string.Empty, "Complete todas las líneas o elimine las incompletas. Mínimo 1 medicamento.");
        }

        if (!ModelState.IsValid)
        {
            Response.Headers.Append("HX-Retarget", "#modal");
            Response.Headers.Append("HX-Reswap", "innerHTML");
            return PartialView("_PrescriptionFormModal", await BuildPrescriptionFormModalViewModelAsync(form, patientCode, page));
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
            return PartialView("_PrescriptionFormModal", await BuildPrescriptionFormModalViewModelAsync(form, patientCode, page));
        }

        Response.Headers.Append("HX-Trigger", "modal:close");
        return PartialView("_DiagnosticsSection", await BuildDiagnosticListViewModelAsync(patientCode, page));
    }

    private static CreatePrescriptionRequestBody ToCreateRequestBody(PrescriptionFormViewModel form) => new(
        form.DiagnosticCode,
        string.IsNullOrWhiteSpace(form.Notes) ? null : form.Notes.Trim(),
        form.ValidUntil!.Value,
        form.Lines.Where(l => l.IsComplete).Select(ToDetailRequestBody).ToList());

    private static UpdatePrescriptionRequestBody ToUpdateRequestBody(PrescriptionFormViewModel form) => new(
        string.IsNullOrWhiteSpace(form.Notes) ? null : form.Notes.Trim(),
        form.ValidUntil!.Value,
        form.Lines.Where(l => l.IsComplete).Select(ToDetailRequestBody).ToList());

    private static PrescriptionDetailRequestBody ToDetailRequestBody(PrescriptionDetailLineViewModel l) => new(
        l.MedicationCode!.Value,
        l.AdministrationRouteCode!.Value,
        l.FrequencyCode!.Value,
        l.Dose!.Trim(),
        l.DurationDays!.Value,
        string.IsNullOrWhiteSpace(l.Instructions) ? null : l.Instructions.Trim());

    [Authorize(Roles = "Doctor")]
    [HttpPatch("{code:guid}/perfil/prescriptions/{prescriptionCode:guid}/sign")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> PrescriptionSign(Guid code, Guid prescriptionCode, int page) =>
        TogglePrescriptionAsync(code, page, () => _prescriptionApiClient.SignAsync(prescriptionCode));

    [Authorize(Roles = "Doctor")]
    [HttpPatch("{code:guid}/perfil/prescriptions/{prescriptionCode:guid}/suspend")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> PrescriptionSuspend(Guid code, Guid prescriptionCode, int page) =>
        TogglePrescriptionAsync(code, page, () => _prescriptionApiClient.SuspendAsync(prescriptionCode));

    [Authorize(Roles = "Doctor")]
    [HttpPatch("{code:guid}/perfil/prescriptions/{prescriptionCode:guid}/reactivate")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> PrescriptionReactivate(Guid code, Guid prescriptionCode, int page) =>
        TogglePrescriptionAsync(code, page, () => _prescriptionApiClient.ReactivateAsync(prescriptionCode));

    private async Task<IActionResult> TogglePrescriptionAsync(Guid patientCode, int page, Func<Task> action)
    {
        string? error = null;
        try
        {
            await action();
        }
        catch (ApiClientException ex)
        {
            error = ex.Message;
        }
        catch (HttpRequestException)
        {
            error = "Error al procesar la receta.";
        }

        var model = await BuildDiagnosticListViewModelAsync(patientCode, page);
        if (error is not null) model = model with { Error = error };
        return PartialView("_DiagnosticsSection", model);
    }

    [Authorize(Roles = "Doctor")]
    [HttpGet("{code:guid}/perfil/prescriptions/{prescriptionCode:guid}/cancel-confirm")]
    public IActionResult PrescriptionCancelConfirm(Guid code, Guid prescriptionCode, Guid diagnosticCode, int page = 1) =>
        PartialView("_PrescriptionCancelConfirmModal", new PrescriptionConfirmViewModel(code, diagnosticCode, prescriptionCode, page));

    [Authorize(Roles = "Doctor")]
    [HttpPatch("{code:guid}/perfil/prescriptions/{prescriptionCode:guid}/cancel")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PrescriptionCancel(Guid code, Guid prescriptionCode, Guid diagnosticCode, int page)
    {
        try
        {
            await _prescriptionApiClient.CancelAsync(prescriptionCode);
        }
        catch (ApiClientException ex)
        {
            Response.Headers.Append("HX-Retarget", "#modal");
            Response.Headers.Append("HX-Reswap", "innerHTML");
            return PartialView("_PrescriptionCancelConfirmModal", new PrescriptionConfirmViewModel(code, diagnosticCode, prescriptionCode, page, ex.Message));
        }

        Response.Headers.Append("HX-Trigger", "modal:close");
        return PartialView("_DiagnosticsSection", await BuildDiagnosticListViewModelAsync(code, page));
    }

    [Authorize(Roles = "Enfermero")]
    [HttpGet("{code:guid}/perfil/prescriptions/{prescriptionCode:guid}/dispense-confirm")]
    public IActionResult PrescriptionDispenseConfirm(Guid code, Guid prescriptionCode, Guid diagnosticCode, int page = 1) =>
        PartialView("_PrescriptionDispenseConfirmModal", new PrescriptionConfirmViewModel(code, diagnosticCode, prescriptionCode, page));

    [Authorize(Roles = "Enfermero")]
    [HttpPatch("{code:guid}/perfil/prescriptions/{prescriptionCode:guid}/dispense")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PrescriptionDispense(Guid code, Guid prescriptionCode, Guid diagnosticCode, int page)
    {
        try
        {
            await _prescriptionApiClient.DispenseAsync(prescriptionCode);
        }
        catch (ApiClientException ex)
        {
            Response.Headers.Append("HX-Retarget", "#modal");
            Response.Headers.Append("HX-Reswap", "innerHTML");
            return PartialView("_PrescriptionDispenseConfirmModal", new PrescriptionConfirmViewModel(code, diagnosticCode, prescriptionCode, page, ex.Message));
        }

        Response.Headers.Append("HX-Trigger", "modal:close");
        return PartialView("_DiagnosticsSection", await BuildDiagnosticListViewModelAsync(code, page));
    }

    [HttpGet("{code:guid}/perfil/prescriptions/{prescriptionCode:guid}/detail")]
    public async Task<IActionResult> PrescriptionDetailPanel(Guid code, Guid prescriptionCode)
    {
        var prescription = await _prescriptionApiClient.GetByCodeAsync(prescriptionCode);
        return PartialView("_PrescriptionDetailPanel", prescription);
    }
}
