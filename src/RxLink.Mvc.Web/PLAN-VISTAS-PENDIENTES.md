# Plan de vistas pendientes — RxLink.Mvc.Web

Plan detallado de las vistas que faltan por migrar, complementario a `GUIA-DESARROLLO.md`
(que explica el **patrón** a seguir) y a `RxLink.Mvc.ApiClient/API-REFERENCIA.md` (el
**qué**: DTOs y rutas). Este documento define **el orden y el alcance** de cada módulo,
qué se puede construir hoy con los clientes existentes y qué queda bloqueado hasta
extender `RxLink.Mvc.ApiClient`.

Regla de oro (repetida): **las vistas NO llaman a la API directamente** — el controller
usa el cliente tipado, envuelve los DTOs en un ViewModel y lo pasa a la vista.

---

## 1. Estado actual

| Módulo | Ruta(s) | Status |
|---|---|---|
| Inicio (dashboards por rol) | `/inicio` | ✅ |
| Configuración → Especialidades | `/configuracion/especialidades` | ✅ |
| Configuración → Alergias | `/configuracion/alergias` | ✅ |
| Configuración → Medicamentos | `/configuracion/medicamentos` | ✅ |
| Doctores (disponibilidad) | `/doctores`, `/doctores/{userCode}/disponibilidad` | ✅ |
| Usuarios (listado) | `/usuarios` | ✅ (solo listado) |
| Autenticación | `/login`, `/logout` | ✅ |
| Navegación (sidebar/topbar) | — | ✅ |
| **Citas (admin)** | `/citas`, `/citas/nueva` | ✅ |
| **Pacientes** | `/pacientes`, `/pacientes/personas`, `/pacientes/{code}/perfil` | ⬜ |
| **Enfermero → Pacientes** | `/enfermero/pacientes`, `/enfermero/pacientes/{code}` | ⬜ |
| **Perfil** | `/perfil`, `/perfil/clave` | ⬜ |
| **Consultas (doctor)** | `/consultas`, `/consultas/{appointmentCode}` | ⬜ |
| **Usuarios (CRUD completo)** | `/usuarios` | ⬜ bloqueado |

> Los dashboards ya enlazan a algunas de estas rutas (hoy 404):
> `/consultas`, `/consultas/{code}`, `/pacientes/{code}/perfil`, `/enfermero/pacientes/{code}`.
> (`/citas` ya no 404: módulo Citas completado, ver §4.)

---

## 2. Orden de implementación (alineado a `MIGRATION.md`)

1. **Perfil** — pequeño y autocontenido (`GET /api/profile` ya existe).
2. ~~**Citas (listado admin)**~~ — ✅ hecho (listado, filtros, confirmar pago y `/citas/nueva`).
3. **Pacientes** y **Enfermero → Pacientes** — listados reutilizando `IPatientApiClient`.
4. **Consultas** y **Usuarios CRUD** — requieren ampliar `RxLink.Mvc.ApiClient` primero.

Cada módulo usa el mismo esqueleto de la guía: Controller + `ViewModels/<Feature>/` +
`Views/<Feature>/` (carpeta = nombre del controlador), registro de clientes ya existente,
y solo se tocan `_ViewImports.cshtml`, `IconRegistry.cs` o `site.js` si hace falta.

---

## 3. Módulo: Perfil — `/perfil`, `/perfil/clave`

Rol: **todos** (Administrador, Doctor, Enfermero). No es un CRUD de catálogo: es una
vista de ficha + formulario de cambio de contraseña.

### Alcance viable hoy
- Tarjeta de información: `IProfileApiClient.GetMyProfileAsync()` → `MyProfileResponse`
  (`Guid UserCode`, `string Names`, `string Surnames`, `string? SpecialtyName`).
- Reusa el patrón de ficha del encabezado "Mi disponibilidad" de `DoctorsController`.

### Bloqueado (requiere `RxLink.Mvc.ApiClient`)
- Cambio de contraseña: `PATCH /api/profile/password` **no está** en `IProfileApiClient`.
  Añadirlo (DTO request/response + método + `EnsureApiSuccessAsync`) antes de habilitar el formulario.

### Archivos a crear
| Archivo | Contenido |
|---|---|
| `Controllers/ProfileController.cs` | `[Authorize]`, `[Route("perfil")]`. `Index` (GET) carga `MyProfileResponse`; `ChangePassword` (POST o PATCH `clave`) con `SaveAsync` privado. Roles: respetar lo que exija la API (todas las roles autenticadas). |
| `ViewModels/Profile/ProfileInfoViewModel.cs` | record: `Names`, `Surnames`, `SpecialtyName?`. |
| `ViewModels/Profile/ChangePasswordViewModel.cs` | clase con `DataAnnotations` en español (`[Required]`, `[StringLength]`, `[Compare]` para "Confirmar contraseña"). |
| `Views/Profile/Index.cshtml` | Tarjeta de datos + botón/enlace a `clave`. |
| `Views/Profile/_ChangePasswordForm.cshtml` (opcional partial) | Formulario con `AntiForgeryToken`, validación estilo `_MedicationFormFields.cshtml`. |

### Gotchas
- Título de página con `Instrument Serif`; paleta stone + teal con variantes `dark:`.
- El formulario mutante lleva `@Html.AntiForgeryToken()`; errores de API vía
  `ModelState.AddModelError(string.Empty, ex.Message)`.
- Si el cliente aún no expone el cambio de clave, renderizar la tarjeta y el formulario
  **deshabilitado** o dejar el endpoint para una segunda iteración (no inventar rutas).

---

## 4. Módulo: Citas (admin) — `/citas`, `/citas/nueva` ✅

Rol: **Administrador**. CRUD de listado con filtros + acción puntual + creación completa.

### Cliente disponible (extendido)
`IAppointmentApiClient`:
- `GetAdminAppointmentsAsync(page, pageSize, date?, statusName?)` → GET `/api/admin/appointments`.
- `AdminConfirmPaymentAsync(appointmentCode)` → PATCH confirmar pago.
- `GetConsultationTypesAsync()` → GET `/api/consultationtype` (público).
- `GetAvailableDatesAsync(doctorCode)` → GET `/api/doctor/{code}/available-dates` (público).
- `GetAvailableSlotsAsync(doctorCode, date)` → GET `/api/doctor/{code}/available-slots` (público).
- `CreateAsync(request)` → POST `/api/admin/appointments` — **⚠ contrato asumido** (ver §Bloqueado).

### ⚠️ Gotcha principal del paginador (ya documentado en API-REFERENCIA)
`AppointmentPageResponse` usa **`Total`** (no `TotalCount`) y **no trae `TotalPages`**.
El controller debe calcular las páginas: `TotalPages = (int)Math.Ceiling(Total / (double)PageSize)`.
`Date`/`Time` ya vienen formateados por la API (no reformatear).

### Alcance implementado
- `Index` (GET) y `Table` (GET `table`): lista paginada con buscador de fecha
  (`<input type="date">`) y filtro de estado (`<select>`), patrón htmx del `DoctorsController`.
- `ConfirmPayment` (PATCH `{code:guid}/confirmar-pago`): botón por fila que llama a
  `AdminConfirmPaymentAsync` y devuelve la `_Table` refrescada (patrón `ToggleStatusAsync`).
- `Nueva` (GET `nueva`) y `Create` (POST `nueva`): formulario completo en cascada:
  búsqueda de paciente (htmx `nueva/pacientes`, select viaja en `Form.PatientCode`) →
  doctor → fechas disponibles (`nueva/fechas`) → horarios (`nueva/horarios`, cascade
  `#doctor-select, #date-select`) → tipo de consulta. PRG a `Index` al crear.

### Bloqueado (requiere el backend real)
- `POST /api/admin/appointments` se modeló como `{ patientCode, availabilityCode,
  consultationTypeCode }` (patrón de `POST /api/appointment` del doc móvil), pero **no
  está documentado** para el admin y `rxlink-api` no expone OpenAPI. Solo se verificó en
  vivo que `GET /api/consultationtype` responde 200. **Pendiente**: validar el contrato
  real de creación contra `rxlink-api` y ajustar `AppointmentApiClient.CreateAsync` si difiere.

### Archivos a crear
| Archivo | Contenido |
|---|---|
| `Controllers/AppointmentsController.cs` | `[Authorize(Roles = "Administrador")]`, `[Route("citas")]`. `Index`/`Table`/`ConfirmPayment`/`Nueva`/`Create`/`PatientSearch`/`Fechas`/`Horarios`. Parámetro de acción con prefijo `Form` (gotcha §6.2). |
| `ViewModels/Appointments/*.cs` | `AppointmentListViewModel`, `AppointmentFormViewModel` (DataAnnotations), `AppointmentPatientSearchViewModel`, `AvailableDatesViewModel`, `AvailableSlotsViewModel`, `NewAppointmentViewModel`. |
| `Views/Appointments/Index.cshtml` | Encabezado, filtros (fecha + estado), `<div id="appointment-table-container">`. |
| `Views/Appointments/_Table.cshtml` | Tabla: paciente, doctor, especialidad, tipo de consulta, fecha/hora, estado, acciones (Confirmar pago). Paginación con `hx-include` de ambos filtros. |
| `Views/Appointments/Nueva.cshtml` + parciales | `_PatientResults`, `_AvailableDates`, `_AvailableSlots`. |

### Gotchas adicionales
- Estados: `Confirmado`, `PendientePago`, `Completado` (además `Cancelado`, `NoAsistio`).
  El botón "Confirmar pago" solo cuando `StatusName == "PendientePago"`.
- `colspan` del "No hay citas" debe cubrir todas las columnas.
- `Create` re-renderiza `Nueva` con el ViewModel reconstruido (tipos de consulta, doctores
  y el chip del paciente) al fallar la validación — el nombre del paciente viaja en un
  campo oculto `Form.PatientDisplayName`.

---

## 5. Módulo: Pacientes — `/pacientes`, `/pacientes/personas`, `/pacientes/{code}/perfil`

Rol: **Doctor** (per API-REFERENCIA el cliente es del directorio). Listado igual al de
Usuarios.

### Cliente disponible
`IPatientApiClient.GetPageAsync(page, pageSize, search?)` → GET `/api/patient`.
DTO: `PatientResponse` (`Guid PatientCode`, `string MedicalRecordNumber`, `bool IsActive`,
`string Names`, `string Surnames`, `string Phone`). `PatientPageResponse` trae
`TotalCount`/`TotalPages` normales.

### Alcance viable hoy
- `Index` (GET) y `Table` (GET `table`): listado paginado + buscador (por nombre o Nº de
  expediente), patrón exacto de `UsersController`.

### Bloqueado (requiere extender el cliente)
- `/pacientes/{code}/perfil` (historial clínico — "Ver receta" del doctor apunta aquí).

### Archivos a crear
| Archivo | Contenido |
|---|---|
| `Controllers/PatientsController.cs` | `[Authorize(Roles = "Doctor")]`, `[Route("pacientes")]`. `Index`/`Table`. |
| `ViewModels/Patients/PatientListViewModel.cs` | record: `Items`, `Page`, `PageSize`, `TotalCount`, `TotalPages`, `Search`. |
| `Views/Patients/Index.cshtml` | Encabezado + buscador + contenedor de tabla. |
| `Views/Patients/_Table.cshtml` | Columnas: Nombre completo (`@item.Surnames, @item.Names`), Nº de expediente, Teléfono, Estado (badge Activo/Inactivo). Paginación con `#patient-search-input`. |

### Gotchas
- `_ViewImports.cshtml`: añadir `@using RxLink.Mvc.Web.ViewModels.Patients`
  (`RxLink.Mvc.ApiClient.Patients` ya está).
- Íconos a reutilizar: `search`, `x`, `chevron-left`, `chevron-right` (ya en `IconRegistry`).

---

## 6. Módulo: Enfermero → Pacientes — `/enfermero/pacientes`, `/enfermero/pacientes/{code}`

Rol: **Enfermero**. Reutiliza `IPatientApiClient` tal cual.

### Alcance viable hoy
- `Index` (GET) y `Table` (GET `table`): mismo listado que Pacientes pero en otra ruta,
  reutilizando la misma `_Table`/ViewModel si se refactoriza en una partial compartida, o
  duplicando el patrón (lo que haga el equipo; duplicar es más simple y consistente con
  el repo).

### Bloqueado (requiere extender el cliente)
- `/enfermero/pacientes/{code}` (detalle/historial — "Ver historial" del enfermero apunta aquí).

### Archivos a crear
| Archivo | Contenido |
|---|---|
| `Controllers/NursePatientsController.cs` | `[Authorize(Roles = "Enfermero")]`, `[Route("enfermero/pacientes")]`. `Index`/`Table`. |
| `ViewModels/...` + `Views/NursePatients/*` | Mismo esqueleto que Pacientes (2 vistas + 1 ViewModel). |

---

## 7. Módulo: Consultas (doctor) — `/consultas`, `/consultas/{appointmentCode}`

Rol: **Doctor**. Listado parcialmente viable; el flujo completo está bloqueado.

### Cliente disponible (parcial)
- `IAppointmentApiClient.GetDoctorAppointmentsAsync(page, pageSize, date?, statusName?)`
  → GET `/api/doctor/appointments`.
- `IPrescriptionApiClient.GetDoctorDraftPrescriptionsAsync()` → recetas en borrador.

### Alcance viable hoy
- `Index` (GET) y `Table` (GET `table`): agenda del doctor (filtro por fecha/estado) +
  sección de recetas en borrador.

### Bloqueado (requiere extender el cliente)
- `/consultas/{appointmentCode}` ("Iniciar consulta": diagnóstico + prescripción durante
  la consulta). Los endpoints de crear prescripción y detalles **no están modelados**.

### Archivos a crear (solo la parte viable)
| Archivo | Contenido |
|---|---|
| `Controllers/ConsultationsController.cs` | `[Authorize(Roles = "Doctor")]`, `[Route("consultas")]`. `Index`/`Table`. |
| `ViewModels/Consultations/ConsultationListViewModel.cs` | record con `Appointments`, `DraftPrescriptions`, `Page`, `TotalPages`, filtros. |
| `Views/Consultations/Index.cshtml` + `_Table.cshtml` | Agenda + lista de borradores. |

> Dejar el botón "Iniciar" que enlace a `/consultas/{code}` solo cuando el cliente exponga
> el endpoint de creación; hasta entonces, no inventar rutas ni DTOs.

---

## 8. Módulo: Usuarios — CRUD completo (`/usuarios`)

Rol: **Administrador**. El listado ya está hecho (`UsersController` + `Views/Users`).

### Bloqueado (requiere extender `RxLink.Mvc.ApiClient`)
`IUserApiClient` solo tiene `GetPageAsync` y `GetByCodeAsync`. Para completar el CRUD
añadir al cliente (DTOs + métodos + rutas), respetando la API:

| Operación | Ruta esperada |
|---|---|
| Crear | `POST /api/user` |
| Editar | `PUT /api/user/{code}` |
| Desactivar | `PATCH /api/user/{code}/deactivate` |
| Activar | `PATCH /api/user/{code}/activate` |

Cuando existan, replicar el patrón completo de `MedicationsController`:
`Form` (GET `form`) / `Create` / `Update` / `<X>Confirm` / `<X>` + `SaveAsync` +
`ToggleStatusAsync`, con `page`/`search` viajando siempre de vuelta.

---

## 9. Checklist por módulo (aplicar al implementar)

- [ ] `Controllers/<Feature>Controller.cs` — `[Authorize(Roles = "…")]` respetando la API,
      `[Route("…")]` con la URL exacta, métodos inyectados por constructor.
- [ ] `ViewModels/<Feature>/` — record(s) de lista; clase(s) de form con `DataAnnotations`
      en español si aplica.
- [ ] `Views/<Feature>/` — **carpeta con el nombre del CONTROLADOR** (gotcha §6.1);
      `Index.cshtml` + `_Table.cshtml` mínimo; modales solo si hay mutación.
- [ ] `_ViewImports.cshtml` — añadir `@using ...ViewModels.<Feature>` (y el
      `@using ...ApiClient.<Feature>` si no existe).
- [ ] `IconRegistry.cs` — solo si falta un ícono Tabler.
- [ ] `site.js` — solo si hay interacción JS nueva.
- [ ] Paginador: verificar campo correcto (`TotalCount`/`TotalPages` vs `Total` calculado
      de Citas).
- [ ] Build: `dotnet build` sin warnings ni errores.
- [ ] `npm run build:css` si cambiaste clases Tailwind.
- [ ] Probar contra `rxlink-api`: listado, búsqueda, filtros, paginación y ambos caminos
      de cada modal (éxito y error).
- [ ] Actualizar `MIGRATION.md` (raíz) con el nuevo estado.
