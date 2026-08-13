using RxLink.Mvc.Web.ViewModels.Persons;

namespace RxLink.Mvc.Web.ViewModels.Patients;

/// <summary>Envuelve PersonFormModalViewModel (reutilizado de Persons) con el PatientCode dueño de esta persona.</summary>
public sealed record PatientPersonEditViewModel(PersonFormModalViewModel PersonModal, Guid PatientCode);
