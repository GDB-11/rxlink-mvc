# Referencia de API — entidades y rutas (RxLink.Mvc.ApiClient)

Fuente centralizada de los **DTOs (atributos de cada entidad)** y las **rutas HTTP**
que expone `rxlink-api`, tal como están tipados en este proyecto. Complementa a
`RxLink.Mvc.Web/GUIA-DESARROLLO.md` (que explica el **patrón** para crear vistas) y a
`MIGRATION.md` (qué módulos faltan por migrar): aquí está el **qué** (datos y URLs) que
necesita `RxLink.Mvc.Web` para construir esas vistas.

> Regla de oro: las vistas NO llaman a la API directamente. El controller usa estos
> clientes tipados (`I<X>ApiClient`), envuelve los DTOs en ViewModels y los pasa a la
> vista. Los DTOs **nunca** se usan como modelo de formulario.
>
> Todos los DTOs son `sealed record` en su namespace `RxLink.Mvc.ApiClient.<Feature>`.
> El Bearer token se adjunta automáticamente vía `AuthTokenHandler` (salvo `Auth`, que
> es anónimo). Errores: los clientes lanzan `ApiClientException` con el `message` de la
> API.

---

## 1. Roles

Los roles que devuelve la API (`LoginResponse.User.RoleName`) y se usan en los
`[Authorize(Roles = ...)]` de los controllers:

| Rol | Uso típico |
|---|---|
| `Administrador` | Catálogos (Especialidades, Medicamentos), directorio Doctores, Citas admin, Usuarios |
| `Doctor` | Disponibilidad propia, citas del doctor, consultas, prescripciones, perfil |
| `Enfermero` | Dispensación, búsqueda de pacientes |

---

## 2. Catálogos (patrón CRUD)

Los tres siguen el patrón de página paginada + crear/editar + activar/desactivar
(borrado lógico con `PATCH`, nunca `DELETE`). Especialidades/Alergias/Medicamentos ya
tienen vistas; el mismo esqueleto sirve para catálogos futuros.

### 2.1 Especialidades — `Specialties`

DTOs (`SpecialtyDtos.cs`):

| DTO | Campos |
|---|---|
| `SpecialtyResponse` | `string SpecialtyCode` · `string Name` · `bool IsActive` |
| `SpecialtyPageResponse` | `SpecialtyResponse[] Items` · `int TotalCount` · `int Page` · `int PageSize` · `int TotalPages` |
| `SpecialtyRequestBody` | `string Name` |

Rutas:

| Método | Ruta | Cuerpo / query | Respuesta |
|---|---|---|---|
| GET | `/api/specialty` | `page`, `pageSize`, `search?` | `SpecialtyPageResponse` |
| POST | `/api/specialty` | `SpecialtyRequestBody` | `SpecialtyResponse` |
| PUT | `/api/specialty/{code}` | `SpecialtyRequestBody` | `SpecialtyResponse` |
| PATCH | `/api/specialty/{code}/deactivate` | — | — |
| PATCH | `/api/specialty/{code}/activate` | — | — |

Cliente: `ISpecialtyApiClient` — ya usado por `SpecialtiesController`.

### 2.2 Alergias — `Allergies`

DTOs (`AllergyDtos.cs`):

| DTO | Campos |
|---|---|
| `AllergyResponse` | `string AllergyCode` · `string Name` · `string? Description` · `bool IsActive` |
| `AllergyPageResponse` | `AllergyResponse[] Items` · `int TotalCount` · `int Page` · `int PageSize` · `int TotalPages` |
| `AllergyRequestBody` | `string Name` · `string? Description` |

Rutas:

| Método | Ruta | Cuerpo / query | Respuesta |
|---|---|---|---|
| GET | `/api/allergy` | `page`, `pageSize`, `search?` | `AllergyPageResponse` |
| POST | `/api/allergy` | `AllergyRequestBody` | `AllergyResponse` |
| PUT | `/api/allergy/{code}` | `AllergyRequestBody` | `AllergyResponse` |
| PATCH | `/api/allergy/{code}/deactivate` | — | — |
| PATCH | `/api/allergy/{code}/activate` | — | — |

Cliente: `IAllergyApiClient` — ya usado por `AllergiesController` (roles `Administrador,Doctor`).

### 2.3 Medicamentos — `Medications` (con catálogos)

DTOs (`MedicationDtos.cs`):

| DTO | Campos |
|---|---|
| `MedicationResponse` | `string MedicationCode` · `int PharmaceuticalFormId` · `string PharmaceuticalFormName` · `int AdministrationRouteId` · `string AdministrationRouteName` · `string GenericName` · `string? CommercialName` · `string Concentration` · `bool IsActive` |
| `MedicationPageResponse` | `MedicationResponse[] Items` · `int TotalCount` · `int Page` · `int PageSize` · `int TotalPages` |
| `MedicationRequestBody` | `int PharmaceuticalFormId` · `int AdministrationRouteId` · `string GenericName` · `string? CommercialName` · `string Concentration` |

Rutas:

| Método | Ruta | Cuerpo / query | Respuesta |
|---|---|---|---|
| GET | `/api/medication` | `page`, `pageSize`, `search?` | `MedicationPageResponse` |
| POST | `/api/medication` | `MedicationRequestBody` | `MedicationResponse` |
| PUT | `/api/medication/{code}` | `MedicationRequestBody` | `MedicationResponse` |
| PATCH | `/api/medication/{code}/deactivate` | — | — |
| PATCH | `/api/medication/{code}/activate` | — | — |

Cliente: `IMedicationApiClient` — ya usado por `MedicationsController` (rol `Administrador`).

#### Lookups de medicamentos — `Lookups`

DTOs (`LookupsDtos.cs`):

| DTO | Campos |
|---|---|
| `LookupItemResponse` | `int Id` · `string Name` |
| `MedicationLookupsResponse` | `LookupItemResponse[] PharmaceuticalForms` · `LookupItemResponse[] AdministrationRoutes` |

Rutas:

| Método | Ruta | Respuesta |
|---|---|---|
| GET | `/api/lookups/medications` | `MedicationLookupsResponse` |

Cliente: `ILookupsApiClient` — ya usado por `MedicationsController` para poblar los
`select` del formulario. Este es el patrón a replicar para cualquier otro formulario
con selects de catálogos.

---

## 3. Usuarios — `Users` (módulo pendiente: Usuarios)

DTOs (`UserDtos.cs`):

| DTO | Campos |
|---|---|
| `UserResponse` | `Guid UserCode` · `string Names` · `string Surnames` · `string? SpecialtyName` · `string? LicenseNumber` · `bool IsActive` |
| `UserPageResponse` | `UserResponse[] Items` · `int TotalCount` · `int Page` · `int PageSize` · `int TotalPages` |

> Solo se modelan los campos que consume el directorio de doctores y el encabezado de
> disponibilidad. El módulo Usuarios completo (CRUD) requerirá extender este cliente
> (create/update/deactivate/activate) — ver `MIGRATION.md`.

Rutas:

| Método | Ruta | Cuerpo / query | Respuesta |
|---|---|---|---|
| GET | `/api/user` | `page`, `pageSize`, `search?`, `role?`, `specialtyCode?` | `UserPageResponse` |
| GET | `/api/user/{code}` | `Guid code` | `UserResponse` |

Cliente: `IUserApiClient` — ya usado por `DoctorsController` (directorio de doctores).

---

## 4. Pacientes — `Patients` (módulo pendiente: Pacientes / Enfermero→Pacientes)

DTOs (`PatientDtos.cs`):

| DTO | Campos |
|---|---|
| `PatientResponse` | `Guid PatientCode` · `string MedicalRecordNumber` · `bool IsActive` · `string Names` · `string Surnames` · `string Phone` |
| `PatientPageResponse` | `PatientResponse[] Items` · `int TotalCount` · `int Page` · `int PageSize` · `int TotalPages` |

> Solo se modelan los campos del buscador de pacientes del panel de enfermería. El
> módulo Pacientes completo requerirá extender este cliente (perfil, historial).

Rutas:

| Método | Ruta | Cuerpo / query | Respuesta |
|---|---|---|---|
| GET | `/api/patient` | `page`, `pageSize`, `search?` | `PatientPageResponse` |

Cliente: `IPatientApiClient` — ya usado por `HomeController` (búsqueda en el dashboard
de Enfermero). Reutilizable tal cual para el módulo `enfermero/pacientes`.

---

## 5. Citas — `Appointments` (módulo: Citas ✅)

DTOs (`AppointmentDtos.cs`):

| DTO | Campos |
|---|---|
| `AppointmentResponse` | `Guid AppointmentCode` · `Guid PatientCode` · `string PatientNames` · `string PatientSurnames` · `Guid DoctorCode` · `string DoctorNames` · `string DoctorSurnames` · `string SpecialtyName` · `string ConsultationTypeName` · `string StatusName` · `Guid StatusCode` · `DateTimeOffset ScheduledAt` · `string Date` · `string Time` · `DateTimeOffset CreatedAt` |
| `AppointmentPageResponse` | `AppointmentResponse[] Items` · `int Total` · `int Page` · `int PageSize` |
| `ConsultationTypeItem` | `string Code` · `string Name` |
| `AvailableDatesResponse` | `Guid DoctorCode` · `string[] AvailableDates` |
| `AvailableSlotItem` | `Guid AvailabilityCode` · `string Time` |
| `AvailableSlotsResponse` | `Guid DoctorCode` · `string Date` · `AvailableSlotItem[] Slots` |
| `CreateAppointmentRequest` | `Guid PatientCode` · `Guid AvailabilityCode` · `Guid ConsultationTypeCode` |

> **Gotcha**: la página usa `Total` (no `TotalCount`) y **no trae `TotalPages`** — a
> diferencia de los catálogos. Al construir el paginador calcula las páginas en el
> controller con `Total` + `PageSize`. `Date`/`Time` ya vienen formateados por la API.

Rutas:

| Método | Ruta | Cuerpo / query | Respuesta |
|---|---|---|---|
| GET | `/api/admin/appointments` | `page`, `pageSize`, `date?` (`yyyy-MM-dd`), `statusName?` | `AppointmentPageResponse` |
| GET | `/api/doctor/appointments` | `page`, `pageSize`, `date?` (`yyyy-MM-dd`), `statusName?` | `AppointmentPageResponse` |
| PATCH | `/api/appointment/{appointmentCode}/admin-confirm-payment` | `Guid appointmentCode` | — |
| GET | `/api/consultationtype` | — (público) | `ConsultationTypeItem[]` |
| GET | `/api/doctor/{doctorCode}/available-dates` | — (público) | `AvailableDatesResponse` |
| GET | `/api/doctor/{doctorCode}/available-slots` | `date` (`yyyy-MM-dd`, público) | `AvailableSlotsResponse` |
| POST | `/api/admin/appointment` | `CreateAppointmentRequest` | `AppointmentResponse` |

Cliente: `IAppointmentApiClient`. `AdminConfirmPaymentAsync` es la acción que dispara el
botón "Confirmar pago" del dashboard de Administrador (`HomeController`) y del listado
`AppointmentsController.ConfirmPayment`.

> **⚠ Contrato asumido**: las rutas de abajo (consultationtype, available-dates,
> available-slots, `POST /api/admin/appointment`) se agregaron siguiendo la doc móvil
> (`MOBILE_API_DOCS-v1.2.1.md` §8-§9, §15) porque `rxlink-api` no expone OpenAPI. Solo se
> verificó en vivo: `GET /api/consultationtype` responde 200, y un GET a
> `/api/admin/appointment` devuelve **405** (existe un endpoint no-GET en ese path → el
> `POST` de creación). El **shape del body** (`patientCode`, `availabilityCode`,
> `consultationTypeCode`) es un supuesto — validar contra `rxlink-api` si devuelve 400.

---

## 6. Disponibilidad — `Availability` (módulo pendiente: Doctores nuevo formulario)

DTOs (`AvailabilityDtos.cs`):

| DTO | Campos |
|---|---|
| `AvailabilityResponse` | `Guid AvailabilityCode` · `DateOnly Date` · `string StartTime` · `bool IsBooked` · `bool CanDelete` |
| `AvailabilitySlotItem` | `DateOnly Date` · `string StartTime` |
| `CreateAvailabilityRequest` | `IReadOnlyList<AvailabilitySlotItem> Slots` |

Rutas:

| Método | Ruta | Cuerpo / query | Respuesta |
|---|---|---|---|
| GET | `/api/doctor/{doctorCode}/availability` | `Guid doctorCode`, `month` (`yyyy-MM`) | `IReadOnlyList<AvailabilityResponse>` |
| POST | `/api/doctor/{doctorCode}/availability` | `Guid doctorCode`, `CreateAvailabilityRequest` | `IReadOnlyList<AvailabilityResponse>` |
| DELETE | `/api/availability/{availabilityCode}` | `Guid availabilityCode` | — |

Cliente: `IAvailabilityApiClient` — ya usado por `DoctorsController` (calendario de
disponibilidad). Este es el único cliente que borra con `DELETE` (slot puntual no
reservado; `CanDelete` lo indica).

---

## 7. Prescripciones / Recetas — `Prescriptions` (módulo pendiente: Consultas, Enfermero→dispensación)

DTOs (`PrescriptionDtos.cs`):

| DTO | Campos |
|---|---|
| `DoctorDraftPrescriptionResponse` | `Guid PrescriptionCode` · `Guid PatientCode` · `string PatientNames` · `string PatientSurnames` · `string DiagnosticDescription` · `DateTimeOffset CreatedAt` · `int DetailCount` |
| `NurseDispensationResponse` | `Guid PrescriptionCode` · `Guid PatientCode` · `string PatientNames` · `string PatientSurnames` · `string DiagnosticDescription` · `DateTimeOffset DispensedAt` · `int DetailCount` · `string MedicationNames` |

Rutas:

| Método | Ruta | Cuerpo / query | Respuesta |
|---|---|---|---|
| GET | `/api/doctor/prescriptions/drafts` | — | `IReadOnlyList<DoctorDraftPrescriptionResponse>` |
| GET | `/api/nurse/dispensations` | `date?` (`yyyy-MM-dd`) | `IReadOnlyList<NurseDispensationResponse>` |

Cliente: `IPrescriptionApiClient`. El módulo Consultas completo (diagnóstico +
prescripción durante la consulta) requerirá ampliarlo con los endpoints de crear
prescripción y sus detalles — ver `MIGRATION.md`.

---

## 8. Perfil — `Profile` (módulo pendiente: Perfil)

DTOs (`ProfileDtos.cs`):

| DTO | Campos |
|---|---|
| `MyProfileResponse` | `Guid UserCode` · `string Names` · `string Surnames` · `string? SpecialtyName` |

Rutas:

| Método | Ruta | Respuesta |
|---|---|---|
| GET | `/api/profile` | `MyProfileResponse` |

Cliente: `IProfileApiClient` — ya usado por `DoctorsController` (encabezado de "Mi
disponibilidad" para el rol Doctor). El módulo Perfil requerirá añadir cambio de
contraseña (`PATCH /api/profile/password` según `MIGRATION.md`).

---

## 9. Autenticación — `Auth` (ya implementado)

DTOs (`AuthDtos.cs`):

| DTO | Campos |
|---|---|
| `LoginRequest` | `string Username` · `string Password` |
| `RefreshTokenRequest` | `string RefreshToken` |
| `LogoutRequest` | `string RefreshToken` |
| `UserInfo` | `string UserCode` · `string Username` · `string FullName` · `string RoleName` |
| `LoginResponse` | `string AccessToken` · `string RefreshToken` · `DateTimeOffset ExpiresAt` · `UserInfo User` |

Rutas:

| Método | Ruta | Cuerpo | Respuesta |
|---|---|---|---|
| POST | `/api/auth/login` | `LoginRequest` | `LoginResponse` |
| POST | `/api/auth/refresh` | `RefreshTokenRequest` | `LoginResponse` |
| POST | `/api/auth/logout` | `LogoutRequest` + header `Authorization: Bearer <accessToken>` | — |

Cliente: `IAuthApiClient` — **anónimo** (no usa `AuthTokenHandler`). El `LoginResponse`
se convierte en `ClaimsPrincipal` vía `AuthClaimsFactory.CreatePrincipal` y se guarda en
la cookie `RxLink.Cookies` (`RxLinkAuthConstants.CookieScheme`). Claims disponibles:
`NameIdentifier` (UserCode), `Name` (Username), `Role` (RoleName), `rxlink:full_name`,
`rxlink:access_token`, `rxlink:refresh_token`, `rxlink:expires_at`.

---

## 10. Navegación — `Navigation` (ya implementado)

DTOs (`NavigationDtos.cs`):

| DTO | Campos |
|---|---|
| `NavigationItem` | `string ItemCode` · `string Label` · `string Icon` · `string Path` · `int Order` |
| `NavigationModule` | `string ModuleCode` · `string Label` · `string Icon` · `int Order` · `NavigationItem[] Items` |
| `NavigationResponse` | `NavigationModule[] Modules` |

Rutas:

| Método | Ruta | Respuesta |
|---|---|---|
| GET | `/api/navigation` | `NavigationResponse` |

Cliente: `INavigationApiClient` — ya usado por `SidebarViewComponent`/`TopBarViewComponent`.
Filtrado por rol; el sidebar renderiza el menú desde aquí (no se toca al crear vistas).

---

## 11. Resumen por módulo pendiente en `RxLink.Mvc.Web`

| Módulo faltante (`MIGRATION.md`) | Cliente ya disponible | DTO principal | Rutas clave |
|---|---|---|---|
| Perfil | `IProfileApiClient` (extender: `PATCH /api/profile/password`) | `MyProfileResponse` | `GET /api/profile` |
| Usuarios | `IUserApiClient` (extender a CRUD completo) | `UserResponse`, `UserPageResponse` | `GET /api/user`, `GET /api/user/{code}` |
| Pacientes | `IPatientApiClient` (extender: perfil/historial) | `PatientResponse`, `PatientPageResponse` | `GET /api/patient` |
| Enfermero → Pacientes | `IPatientApiClient` (reutilizar tal cual) | `PatientResponse` | `GET /api/patient` |
| Citas | `IAppointmentApiClient` ✅ (extendido: consultationtype, available-dates/slots, create) | `AppointmentResponse`, `AppointmentPageResponse`, `CreateAppointmentRequest` | `GET /api/admin/appointments`, `GET /api/doctor/appointments`, `PATCH /api/appointment/{code}/admin-confirm-payment`, `POST /api/admin/appointment` (*asumido*) |
| Consultas | `IPrescriptionApiClient` (extender) + `IAppointmentApiClient` | `DoctorDraftPrescriptionResponse` | `GET /api/doctor/prescriptions/drafts`, `GET /api/doctor/appointments` |
| Doctores (nuevo slot) | `IAvailabilityApiClient` | `AvailabilityResponse`, `CreateAvailabilityRequest` | `GET/POST /api/doctor/{code}/availability`, `DELETE /api/availability/{code}` |
