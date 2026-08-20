using Microsoft.AspNetCore.Mvc;
using RxLink.Mvc.ApiClient;
using RxLink.Mvc.ApiClient.Appointments;
using RxLink.Mvc.ApiClient.Diagnostics;
using RxLink.Mvc.ApiClient.Prescriptions;
using RxLink.Mvc.Web.Services;
using RxLink.Mvc.Web.ViewModels.Consultas;
using RxLink.Mvc.Web.ViewModels.Patients;

namespace RxLink.Mvc.Web.Controllers;

public sealed partial class ConsultasController
{
    [HttpGet("{code:guid}")]
    public async Task<IActionResult> Room(Guid code) => View(await BuildRoomViewModelAsync(code));

    // ---------------------------------------------------------------------
    // Diagnóstico — crear (sin diagnóstico previo) o editar (inline, sin modal)
    // ---------------------------------------------------------------------

    [HttpGet("{code:guid}/diagnostic/edit")]
    public async Task<IActionResult> DiagnosticEdit(Guid code)
    {
        var model = await BuildRoomViewModelAsync(code, diagnosticEditMode: true);
        return PartialView("_DiagnosticSection", model.DiagnosticSection);
    }

    [HttpGet("{code:guid}/diagnostic/cancel-edit")]
    public async Task<IActionResult> DiagnosticCancelEdit(Guid code)
    {
        var model = await BuildRoomViewModelAsync(code, diagnosticEditMode: false);
        return PartialView("_DiagnosticSection", model.DiagnosticSection);
    }

    [HttpPost("{code:guid}/diagnostic")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DiagnosticCreate(Guid code, DiagnosticFormViewModel form)
    {
        if (!ModelState.IsValid)
        {
            return await DiagnosticSectionErrorAsync(code, form);
        }

        try
        {
            await _diagnosticApiClient.CreateAsync(new CreateDiagnosticRequestBody(
                code, form.Description.Trim(), form.DiagnosedAt!.Value, string.IsNullOrWhiteSpace(form.Notes) ? null : form.Notes.Trim()));
        }
        catch (ApiClientException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return await DiagnosticSectionErrorAsync(code, form);
        }

        return PartialView("_ConsultationBody", await BuildRoomViewModelAsync(code));
    }

    [HttpPut("{code:guid}/diagnostic/{diagnosticCode:guid}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DiagnosticUpdate(Guid code, Guid diagnosticCode, DiagnosticFormViewModel form)
    {
        form.DiagnosticCode = diagnosticCode;
        if (!ModelState.IsValid)
        {
            return await DiagnosticSectionErrorAsync(code, form);
        }

        try
        {
            await _diagnosticApiClient.UpdateAsync(diagnosticCode, new UpdateDiagnosticRequestBody(
                form.Description.Trim(), form.DiagnosedAt!.Value, string.IsNullOrWhiteSpace(form.Notes) ? null : form.Notes.Trim()));
        }
        catch (ApiClientException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return await DiagnosticSectionErrorAsync(code, form);
        }

        return PartialView("_ConsultationBody", await BuildRoomViewModelAsync(code));
    }

    private async Task<IActionResult> DiagnosticSectionErrorAsync(Guid appointmentCode, DiagnosticFormViewModel form)
    {
        Response.Headers.Append("HX-Retarget", "#diagnostic-section");
        Response.Headers.Append("HX-Reswap", "innerHTML");
        var (_, diagnostic, isReadOnly) = await LoadContextAsync(appointmentCode);
        return PartialView("_DiagnosticSection", new DiagnosticSectionViewModel(appointmentCode, diagnostic, isReadOnly, EditMode: true, form));
    }

    // ---------------------------------------------------------------------
    // Receta — crear/editar (modal), firmar/suspender/reactivar/cancelar
    // ---------------------------------------------------------------------

    [HttpGet("{code:guid}/prescription-form")]
    public async Task<IActionResult> PrescriptionForm(Guid code, Guid? prescriptionCode = null)
    {
        var (appointment, diagnostic, _) = await LoadContextAsync(code);
        if (diagnostic is null) return NotFound();

        PrescriptionResponse? existing = prescriptionCode is Guid pc
            ? await _prescriptionApiClient.GetByCodeAsync(pc)
            : null;

        var form = existing is not null
            ? new PrescriptionFormViewModel
            {
                PrescriptionCode = existing.PrescriptionCode,
                DiagnosticCode = diagnostic.DiagnosticCode,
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
            : new PrescriptionFormViewModel { DiagnosticCode = diagnostic.DiagnosticCode };

        return PartialView("_PrescriptionFormModal", await BuildPrescriptionFormModalViewModelAsync(form, code));
    }

    private async Task<ConsultationPrescriptionFormViewModel> BuildPrescriptionFormModalViewModelAsync(PrescriptionFormViewModel form, Guid appointmentCode)
    {
        var lookups = await _lookupsApiClient.GetPrescriptionLookupsAsync();
        int visibleCount = Math.Max(1, form.Lines.Count);
        var lines = new List<PrescriptionDetailLineViewModel>(form.Lines);
        while (lines.Count < MaxPrescriptionLines) lines.Add(new PrescriptionDetailLineViewModel());
        form.Lines = lines;
        return new ConsultationPrescriptionFormViewModel(form, visibleCount, lookups.Medications, lookups.AdministrationRoutes, lookups.Frequencies, appointmentCode);
    }

    [HttpPost("{code:guid}/prescription")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PrescriptionCreate(Guid code, PrescriptionFormViewModel form)
    {
        var (_, diagnostic, _) = await LoadContextAsync(code);
        if (diagnostic is null) return NotFound();
        form.DiagnosticCode = diagnostic.DiagnosticCode;

        return await SavePrescriptionAsync(code, form, () => _prescriptionApiClient.CreateAsync(ToCreateRequestBody(form)));
    }

    [HttpPut("{code:guid}/prescriptions/{prescriptionCode:guid}")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> PrescriptionUpdate(Guid code, Guid prescriptionCode, PrescriptionFormViewModel form)
    {
        form.PrescriptionCode = prescriptionCode;
        return SavePrescriptionAsync(code, form, () => _prescriptionApiClient.UpdateAsync(prescriptionCode, ToUpdateRequestBody(form)));
    }

    private async Task<IActionResult> SavePrescriptionAsync(Guid appointmentCode, PrescriptionFormViewModel form, Func<Task> save)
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
            return PartialView("_PrescriptionFormModal", await BuildPrescriptionFormModalViewModelAsync(form, appointmentCode));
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
            return PartialView("_PrescriptionFormModal", await BuildPrescriptionFormModalViewModelAsync(form, appointmentCode));
        }

        Response.Headers.Append("HX-Trigger", "modal:close");
        return PartialView("_ConsultationBody", await BuildRoomViewModelAsync(appointmentCode));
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

    [HttpPatch("{code:guid}/prescriptions/{prescriptionCode:guid}/sign")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> PrescriptionSign(Guid code, Guid prescriptionCode) =>
        TogglePrescriptionAsync(code, () => _prescriptionApiClient.SignAsync(prescriptionCode));

    [HttpPatch("{code:guid}/prescriptions/{prescriptionCode:guid}/suspend")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> PrescriptionSuspend(Guid code, Guid prescriptionCode) =>
        TogglePrescriptionAsync(code, () => _prescriptionApiClient.SuspendAsync(prescriptionCode));

    [HttpPatch("{code:guid}/prescriptions/{prescriptionCode:guid}/reactivate")]
    [ValidateAntiForgeryToken]
    public Task<IActionResult> PrescriptionReactivate(Guid code, Guid prescriptionCode) =>
        TogglePrescriptionAsync(code, () => _prescriptionApiClient.ReactivateAsync(prescriptionCode));

    private async Task<IActionResult> TogglePrescriptionAsync(Guid appointmentCode, Func<Task> action)
    {
        try
        {
            await action();
        }
        catch (ApiClientException ex)
        {
            return await PrescriptionSectionErrorAsync(appointmentCode, ex.Message);
        }
        catch (HttpRequestException)
        {
            return await PrescriptionSectionErrorAsync(appointmentCode, "Error al procesar la receta.");
        }

        return PartialView("_ConsultationBody", await BuildRoomViewModelAsync(appointmentCode));
    }

    private async Task<IActionResult> PrescriptionSectionErrorAsync(Guid appointmentCode, string error)
    {
        Response.Headers.Append("HX-Retarget", "#prescription-section");
        Response.Headers.Append("HX-Reswap", "innerHTML");
        var (_, diagnostic, isReadOnly) = await LoadContextAsync(appointmentCode);
        return PartialView("_PrescriptionSection", new PrescriptionSectionViewModel(appointmentCode, diagnostic!, isReadOnly, error));
    }

    [HttpGet("{code:guid}/prescriptions/{prescriptionCode:guid}/cancel-confirm")]
    public IActionResult PrescriptionCancelConfirm(Guid code, Guid prescriptionCode) =>
        PartialView("_PrescriptionCancelConfirmModal", new ConsultationPrescriptionConfirmViewModel(code, prescriptionCode));

    [HttpPatch("{code:guid}/prescriptions/{prescriptionCode:guid}/cancel")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> PrescriptionCancel(Guid code, Guid prescriptionCode)
    {
        try
        {
            await _prescriptionApiClient.CancelAsync(prescriptionCode);
        }
        catch (ApiClientException ex)
        {
            Response.Headers.Append("HX-Retarget", "#modal");
            Response.Headers.Append("HX-Reswap", "innerHTML");
            return PartialView("_PrescriptionCancelConfirmModal", new ConsultationPrescriptionConfirmViewModel(code, prescriptionCode, ex.Message));
        }

        Response.Headers.Append("HX-Trigger", "modal:close");
        return PartialView("_ConsultationBody", await BuildRoomViewModelAsync(code));
    }

    [HttpGet("{code:guid}/prescriptions/{prescriptionCode:guid}/detail")]
    public async Task<IActionResult> PrescriptionDetailPanel(Guid code, Guid prescriptionCode)
    {
        var prescription = await _prescriptionApiClient.GetByCodeAsync(prescriptionCode);
        return PartialView("~/Views/Patients/_PrescriptionDetailPanel.cshtml", prescription);
    }

    // ---------------------------------------------------------------------
    // Completar consulta — confirmación inline (sin modal), como en Svelte
    // ---------------------------------------------------------------------

    [HttpGet("{code:guid}/complete-confirm")]
    public async Task<IActionResult> CompleteConfirm(Guid code)
    {
        var model = await BuildRoomViewModelAsync(code, completeConfirming: true);
        return PartialView("_CompleteSection", model.CompleteSection);
    }

    [HttpGet("{code:guid}/complete-cancel")]
    public async Task<IActionResult> CompleteCancel(Guid code)
    {
        var model = await BuildRoomViewModelAsync(code, completeConfirming: false);
        return PartialView("_CompleteSection", model.CompleteSection);
    }

    [HttpPatch("{code:guid}/complete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Complete(Guid code)
    {
        try
        {
            await _appointmentApiClient.CompleteAsync(code);
        }
        catch (ApiClientException ex)
        {
            Response.Headers.Append("HX-Retarget", "#complete-section");
            Response.Headers.Append("HX-Reswap", "innerHTML");
            var model = await BuildRoomViewModelAsync(code, completeConfirming: true);
            return PartialView("_CompleteSection", model.CompleteSection! with { Error = ex.Message });
        }

        return PartialView("_ConsultationBody", await BuildRoomViewModelAsync(code));
    }

    // ---------------------------------------------------------------------
    // Helpers compartidos
    // ---------------------------------------------------------------------

    private async Task<(AppointmentResponse Appointment, DiagnosticResponse? Diagnostic, bool IsReadOnly)> LoadContextAsync(Guid appointmentCode)
    {
        var appointment = await _appointmentApiClient.GetByCodeAsync(appointmentCode);
        var diagnostic = await FindDiagnosticAsync(appointment.PatientCode, appointmentCode);
        return (appointment, diagnostic, appointment.StatusName != "Confirmado");
    }

    private async Task<DiagnosticResponse?> FindDiagnosticAsync(Guid patientCode, Guid appointmentCode)
    {
        var page = await _diagnosticApiClient.GetPageAsync(patientCode, 1, 100);
        return page.Items.FirstOrDefault(d => d.AppointmentCode == appointmentCode);
    }

    private static DiagnosticFormViewModel BuildDiagnosticForm(DiagnosticResponse? d) => new()
    {
        DiagnosticCode = d?.DiagnosticCode,
        Description = d?.Description ?? string.Empty,
        DiagnosedAt = d?.DiagnosedAt ?? ClinicClock.Today(),
        Notes = d?.Notes,
    };

    private async Task<ConsultationRoomViewModel> BuildRoomViewModelAsync(Guid appointmentCode, bool diagnosticEditMode = false, bool completeConfirming = false)
    {
        try
        {
            var (appointment, diagnostic, isReadOnly) = await LoadContextAsync(appointmentCode);

            var diagnosticSection = new DiagnosticSectionViewModel(appointmentCode, diagnostic, isReadOnly, diagnosticEditMode, BuildDiagnosticForm(diagnostic));
            var prescriptionSection = diagnostic is not null
                ? new PrescriptionSectionViewModel(appointmentCode, diagnostic, isReadOnly)
                : null;
            var completeSection = new CompleteSectionViewModel(
                appointmentCode, appointment.StatusName == "Confirmado" && diagnostic is not null, completeConfirming);

            return new ConsultationRoomViewModel(appointment, diagnosticSection, prescriptionSection, completeSection);
        }
        catch (ApiClientException ex)
        {
            return new ConsultationRoomViewModel(null, null, null, null, ex.Message);
        }
        catch (HttpRequestException)
        {
            return new ConsultationRoomViewModel(null, null, null, null, "Error al cargar la consulta.");
        }
    }
}
