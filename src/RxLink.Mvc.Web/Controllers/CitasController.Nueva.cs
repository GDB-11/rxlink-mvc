using Microsoft.AspNetCore.Mvc;
using RxLink.Mvc.ApiClient;
using RxLink.Mvc.ApiClient.Appointments;
using RxLink.Mvc.Web.ViewModels.Citas;

namespace RxLink.Mvc.Web.Controllers;

public sealed partial class CitasController
{
    [HttpGet("nueva")]
    public IActionResult Nueva() => View(new BookAppointmentViewModel());

    /// <summary>Buscador de pacientes del paso 1 — devuelve solo la lista de resultados.</summary>
    [HttpGet("nueva/patient-search")]
    public async Task<IActionResult> PatientSearch(string? q)
    {
        var results = string.IsNullOrWhiteSpace(q)
            ? []
            : (await _patientApiClient.GetPageAsync(1, SearchPageSize, q.Trim())).Items;
        ViewData["Query"] = q;
        return PartialView("_PatientSearchResults", results);
    }

    [HttpGet("nueva/select-patient")]
    public IActionResult SelectPatient(Guid patientCode, string patientDisplayName)
    {
        var model = new BookAppointmentViewModel { Step = 2, PatientCode = patientCode, PatientDisplayName = patientDisplayName };
        return PartialView("_WizardBody", model);
    }

    [HttpGet("nueva/deselect-patient")]
    public IActionResult DeselectPatient() => PartialView("_WizardBody", new BookAppointmentViewModel());

    /// <summary>Buscador de médicos del paso 2 — solo rol Doctor.</summary>
    [HttpGet("nueva/doctor-search")]
    public async Task<IActionResult> DoctorSearch(Guid patientCode, string patientDisplayName, string? q)
    {
        var results = string.IsNullOrWhiteSpace(q)
            ? []
            : (await _userApiClient.GetPageAsync(1, SearchPageSize, q.Trim(), role: "Doctor", specialtyCode: null)).Items;
        ViewData["PatientCode"] = patientCode;
        ViewData["PatientDisplayName"] = patientDisplayName;
        ViewData["Query"] = q;
        return PartialView("_DoctorSearchResults", results);
    }

    [HttpGet("nueva/select-doctor")]
    public async Task<IActionResult> SelectDoctor(
        Guid patientCode, string patientDisplayName, Guid doctorCode, string doctorDisplayName, Guid? doctorSpecialtyCode, string? month)
    {
        var model = new BookAppointmentViewModel
        {
            Step = 2,
            PatientCode = patientCode,
            PatientDisplayName = patientDisplayName,
            DoctorCode = doctorCode,
            DoctorDisplayName = doctorDisplayName,
            DoctorSpecialtyCode = doctorSpecialtyCode,
            CurrentMonth = string.IsNullOrWhiteSpace(month) ? ThisMonth() : month,
        };
        await LoadSlotsAsync(model);
        return PartialView("_WizardBody", model);
    }

    [HttpGet("nueva/deselect-doctor")]
    public IActionResult DeselectDoctor(Guid patientCode, string patientDisplayName)
    {
        var model = new BookAppointmentViewModel { Step = 2, PatientCode = patientCode, PatientDisplayName = patientDisplayName };
        return PartialView("_WizardBody", model);
    }

    [HttpGet("nueva/month")]
    public async Task<IActionResult> ChangeMonth(
        Guid patientCode, string patientDisplayName, Guid doctorCode, string doctorDisplayName, Guid? doctorSpecialtyCode, string month)
    {
        var model = new BookAppointmentViewModel
        {
            Step = 2,
            PatientCode = patientCode,
            PatientDisplayName = patientDisplayName,
            DoctorCode = doctorCode,
            DoctorDisplayName = doctorDisplayName,
            DoctorSpecialtyCode = doctorSpecialtyCode,
            CurrentMonth = month,
        };
        await LoadSlotsAsync(model);
        return PartialView("_WizardBody", model);
    }

    [HttpGet("nueva/select-slot")]
    public async Task<IActionResult> SelectSlot(
        Guid patientCode, string patientDisplayName,
        Guid doctorCode, string doctorDisplayName, Guid? doctorSpecialtyCode, string month,
        Guid availabilityCode, string slotDate, string slotStartTime)
    {
        var model = new BookAppointmentViewModel
        {
            Step = 3,
            PatientCode = patientCode,
            PatientDisplayName = patientDisplayName,
            DoctorCode = doctorCode,
            DoctorDisplayName = doctorDisplayName,
            DoctorSpecialtyCode = doctorSpecialtyCode,
            CurrentMonth = month,
            AvailabilityCode = availabilityCode,
            SlotDate = DateOnly.TryParse(slotDate, out var d) ? d : null,
            SlotStartTime = slotStartTime,
        };
        await LoadPaymentContextAsync(model);
        return PartialView("_WizardBody", model);
    }

    [HttpGet("nueva/consultation-type")]
    public async Task<IActionResult> SetConsultationType(
        Guid patientCode, string patientDisplayName,
        Guid doctorCode, string doctorDisplayName, Guid? doctorSpecialtyCode, string month,
        Guid availabilityCode, string slotDate, string slotStartTime,
        Guid consultationTypeCode, string paymentMode, Guid? insuranceCode)
    {
        var model = new BookAppointmentViewModel
        {
            Step = 3,
            PatientCode = patientCode,
            PatientDisplayName = patientDisplayName,
            DoctorCode = doctorCode,
            DoctorDisplayName = doctorDisplayName,
            DoctorSpecialtyCode = doctorSpecialtyCode,
            CurrentMonth = month,
            AvailabilityCode = availabilityCode,
            SlotDate = DateOnly.TryParse(slotDate, out var d) ? d : null,
            SlotStartTime = slotStartTime,
            ConsultationTypeCode = consultationTypeCode,
            PaymentMode = paymentMode,
            InsuranceCode = insuranceCode,
        };
        await LoadPaymentContextAsync(model);
        return PartialView("_WizardBody", model);
    }

    /// <summary>Destino htmx de los botones Seguro/Particular/Pagar después (ver PaymentMethodPicker.svelte selectMode).</summary>
    [HttpGet("nueva/payment-mode")]
    public async Task<IActionResult> SetPaymentMode(
        Guid patientCode, string patientDisplayName,
        Guid doctorCode, string doctorDisplayName, Guid? doctorSpecialtyCode, string month,
        Guid availabilityCode, string slotDate, string slotStartTime,
        Guid consultationTypeCode, string paymentMode, Guid? insuranceCode)
    {
        var model = new BookAppointmentViewModel
        {
            Step = 3,
            PatientCode = patientCode,
            PatientDisplayName = patientDisplayName,
            DoctorCode = doctorCode,
            DoctorDisplayName = doctorDisplayName,
            DoctorSpecialtyCode = doctorSpecialtyCode,
            CurrentMonth = month,
            AvailabilityCode = availabilityCode,
            SlotDate = DateOnly.TryParse(slotDate, out var d) ? d : null,
            SlotStartTime = slotStartTime,
            ConsultationTypeCode = consultationTypeCode,
            PaymentMode = paymentMode,
            InsuranceCode = paymentMode == "insurance" ? insuranceCode : null,
        };
        await LoadPaymentContextAsync(model);
        return PartialView("_WizardBody", model);
    }

    /// <summary>Destino htmx del selector de seguro (ver PaymentMethodPicker.svelte's SearchSelect onchange).</summary>
    [HttpGet("nueva/insurance")]
    public async Task<IActionResult> SetInsurance(
        Guid patientCode, string patientDisplayName,
        Guid doctorCode, string doctorDisplayName, Guid? doctorSpecialtyCode, string month,
        Guid availabilityCode, string slotDate, string slotStartTime,
        Guid consultationTypeCode, Guid? insuranceCode)
    {
        var model = new BookAppointmentViewModel
        {
            Step = 3,
            PatientCode = patientCode,
            PatientDisplayName = patientDisplayName,
            DoctorCode = doctorCode,
            DoctorDisplayName = doctorDisplayName,
            DoctorSpecialtyCode = doctorSpecialtyCode,
            CurrentMonth = month,
            AvailabilityCode = availabilityCode,
            SlotDate = DateOnly.TryParse(slotDate, out var d) ? d : null,
            SlotStartTime = slotStartTime,
            ConsultationTypeCode = consultationTypeCode,
            PaymentMode = "insurance",
            InsuranceCode = insuranceCode,
        };
        await LoadPaymentContextAsync(model);
        return PartialView("_WizardBody", model);
    }

    /// <summary>Replica bookAppointment.svelte.ts's goBack(): 3→2 conserva todo; 2→1 limpia solo el paciente.</summary>
    [HttpGet("nueva/back")]
    public async Task<IActionResult> Back(
        int step,
        Guid? patientCode, string? patientDisplayName,
        Guid? doctorCode, string? doctorDisplayName, Guid? doctorSpecialtyCode, string? month,
        Guid? availabilityCode, string? slotDate, string? slotStartTime,
        Guid? consultationTypeCode, string paymentMode, Guid? insuranceCode)
    {
        var model = new BookAppointmentViewModel
        {
            Step = step,
            PatientCode = patientCode,
            PatientDisplayName = patientDisplayName,
            DoctorCode = doctorCode,
            DoctorDisplayName = doctorDisplayName,
            DoctorSpecialtyCode = doctorSpecialtyCode,
            CurrentMonth = string.IsNullOrWhiteSpace(month) ? ThisMonth() : month,
            AvailabilityCode = availabilityCode,
            SlotDate = DateOnly.TryParse(slotDate, out var d) ? d : null,
            SlotStartTime = slotStartTime,
            ConsultationTypeCode = consultationTypeCode,
            PaymentMode = paymentMode,
            InsuranceCode = insuranceCode,
        };

        if (step == 3)
        {
            model.Step = 2;
            await LoadSlotsAsync(model);
        }
        else if (step == 2)
        {
            model.Step = 1;
            model.PatientCode = null;
            model.PatientDisplayName = null;
        }

        return PartialView("_WizardBody", model);
    }

    [HttpPost("nueva")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Submit(BookAppointmentViewModel form)
    {
        if (form.PatientCode is null) ModelState.AddModelError(string.Empty, "Seleccione un paciente.");
        if (form.AvailabilityCode is null) ModelState.AddModelError(string.Empty, "Seleccione un horario.");
        if (form.ConsultationTypeCode is null) ModelState.AddModelError(string.Empty, "Seleccione un tipo de consulta.");

        if (!ModelState.IsValid)
        {
            // No asumir que se llegó legítimamente al paso 3 — un POST directo (o cualquier
            // ruta que salte pasos) podría llegar sin AvailabilityCode/SlotDate; retroceder
            // al primer paso que aún falta por completar evita reventar la vista del paso 3
            // con datos de horario ausentes.
            if (form.PatientCode is null)
            {
                form.Step = 1;
            }
            else if (form.AvailabilityCode is null)
            {
                form.Step = 2;
                await LoadSlotsAsync(form);
            }
            else
            {
                form.Step = 3;
            }

            await LoadPaymentContextAsync(form);
            return View("Nueva", form);
        }

        try
        {
            await _appointmentApiClient.AdminCreateAsync(new AdminCreateAppointmentRequestBody(
                form.PatientCode!.Value,
                form.AvailabilityCode!.Value,
                form.ConsultationTypeCode!.Value,
                PayNow: form.PaymentMode != "later",
                InsuranceCode: form.PaymentMode == "insurance" ? form.InsuranceCode : null));
        }
        catch (ApiClientException ex)
        {
            form.Step = 3;
            form.Error = ex.Message;
            await LoadPaymentContextAsync(form);
            return View("Nueva", form);
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadSlotsAsync(BookAppointmentViewModel model)
    {
        if (model.DoctorCode is null) return;

        try
        {
            var all = await _availabilityApiClient.GetAvailabilityAsync(model.DoctorCode.Value, model.CurrentMonth);
            model.SlotGroups = all
                .Where(s => !s.IsBooked && IsFutureSlot(s.Date, s.StartTime))
                .GroupBy(s => s.Date)
                .OrderBy(g => g.Key)
                .Select(g => new AvailabilityDateGroupViewModel(g.Key, g.OrderBy(s => s.StartTime).ToList()))
                .ToList();
        }
        catch (ApiClientException ex)
        {
            model.SlotsError = ex.Message;
        }
        catch (HttpRequestException)
        {
            model.SlotsError = "Error al cargar los horarios.";
        }
    }

    private async Task LoadPaymentContextAsync(BookAppointmentViewModel model)
    {
        var lookups = await _lookupsApiClient.GetAppointmentLookupsAsync();
        model.ConsultationTypes = lookups.ConsultationTypes;
        model.ConsultationTypeCode ??= lookups.ConsultationTypes.FirstOrDefault()?.Code;
        model.Insurances = lookups.Insurances;
        model.SpecialtyPricing = lookups.Specialties;
    }

    private static bool IsFutureSlot(DateOnly date, string startTime)
    {
        if (!TimeOnly.TryParse(startTime, out var time)) return true;
        return date.ToDateTime(time) > DateTimeOffset.UtcNow.DateTime;
    }

    private static string ThisMonth() => DateOnly.FromDateTime(DateTimeOffset.UtcNow.DateTime).ToString("yyyy-MM");
}
