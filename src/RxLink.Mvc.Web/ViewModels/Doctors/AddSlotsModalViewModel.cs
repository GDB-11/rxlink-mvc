namespace RxLink.Mvc.Web.ViewModels.Doctors;

/// <summary>
/// El formulario renderiza siempre <see cref="Slots"/>.Count filas (ver AddSlotsController —
/// tope fijo, sin agregar/quitar filas por round-trip al servidor), pero solo las primeras
/// <see cref="VisibleRowCount"/> se muestran; el resto quedan ocultas vía JS (site.js,
/// addSlotRows) hasta que el usuario pulse "+ Agregar otro".
/// </summary>
public sealed record AddSlotsModalViewModel(
    Guid DoctorUserCode,
    string Month,
    List<SlotEntryFormViewModel> Slots,
    int VisibleRowCount,
    string? Error);
