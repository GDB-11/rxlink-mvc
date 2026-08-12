# Migration tracker — rxlink-sv (SvelteKit) → rxlink-mvc (.NET 10 MVC + htmx)

Source of truth for what's been ported and what's left. Update this file whenever a
module moves status. See `README.md` for the *how* (architecture, htmx conventions,
"adding a new CRUD feature" recipe) — this file is only the *what/status*.

Legend: ✅ done · 🚧 in progress · ⬜ not started

## Foundation (not a "module" but required by everything else)

| Piece | Svelte source | rxlink-mvc | Status |
|---|---|---|---|
| Auth (login/logout, cookie session, token refresh) | `src/routes/(auth)/login`, `src/lib/features/auth` | `Controllers/AuthController`, `Views/Auth`, `RxLink.Mvc.ApiClient/Auth` | ✅ |
| Layout (topbar + sidebar + role-filtered navigation) | `src/routes/(app)/+layout.svelte`, `src/lib/features/navigation` | `Components/{TopBar,Sidebar}ViewComponent`, `Views/Shared/_AppLayout.cshtml` | ✅ |

## Modules

| Module | Svelte route(s) | rxlink-mvc controller / views | Status | Notes |
|---|---|---|---|---|
| Inicio (dashboards) | `(app)/inicio` | `HomeController.Inicio` (+ `ConfirmPayment`, `PatientSearch`), `Views/Home/{Inicio,_AdminDashboard,_DoctorDashboard,_NurseDashboard,_NursePatientResults}` | ✅ | Role-based: Administrador/Doctor/Enfermero each get a different dashboard. Nurse's patient search here is a dashboard widget only, not the full `enfermero/pacientes` module. |
| Configuración → Especialidades | `(app)/configuracion/especialidades` | `SpecialtiesController`, `Views/Specialties` | ✅ | Reference CRUD implementation — copy this pattern for other catalogs. |
| Configuración → Alergias | `(app)/configuracion/alergias` | `AllergiesController`, `Views/Allergies` | ✅ | `Administrador,Doctor` (not admin-only like Especialidades). Adds an optional `Description` field over the base catalog shape. |
| Configuración → Medicamentos | `(app)/configuracion/medicamentos` | `MedicationsController`, `Views/Medications` | ✅ | `Administrador`-only. Not a pure copy of Especialidades — 5 fields incl. two FK dropdowns (`PharmaceuticalFormId`/`AdministrationRouteId`) populated from `GET /api/lookups/medications` (`ILookupsApiClient`). |
| Citas (admin appointments) | `(app)/citas`, `(app)/citas/nueva` | `AppointmentsController`, `Views/Appointments/{Index,_Table,Nueva,_PatientResults,_AvailableDates,_AvailableSlots}` | ✅ | Admin dashboard's "Ver todas" links now resolve. Paged list with date/status filters + row-level "Confirmar pago" (`PATCH admin-confirm-payment`). `/citas/nueva` is a cascading create form (patient search → doctor → available dates → slots → consultation type). **Caveat**: `POST /api/admin/appointment` (create) is an **assumed** contract — the ApiClient was extended with `CreateAsync` + the public lookups (`/api/consultationtype`, `/api/doctor/{code}/available-dates`, `/api/doctor/{code}/available-slots`) following the mobile API docs. Endpoint discovered by probing (a GET to that path returns 405 → non-GET route exists); the body shape (`{patientCode, availabilityCode, consultationTypeCode}`) is still unverified. Verify against rxlink-api. |
| Consultas (doctor consultations) | `(app)/consultas`, `(app)/consultas/[appointmentCode]` | — | ⬜ | Doctor dashboard's "Ver todas"/"Iniciar" links point here (currently 404). Backed by `src/lib/features/doctor-consultations` (~1.3k lines) — likely the most complex module (diagnostics + prescriptions during a consult). |
| Doctores (availability) | `(app)/doctores`, `(app)/doctores/[userCode]/disponibilidad` | `DoctorsController`, `Views/Doctors/{Index,_Table,Disponibilidad,_AvailabilityMonth,_AddSlotsModal}` | ✅ | Doctor dashboard's "Mi disponibilidad" link now resolves. Not catalog CRUD — a month-calendar grid of point-in-time slots (date+startTime, no duration). Directory list (`/doctores`) and admin add/delete are `Administrador`-only; `GET .../disponibilidad` is `Administrador,Doctor` with a server-side ownership check mirroring the API's own 403 (Doctor can only view their own). Doctor-role header data comes from `GET /api/profile` (new `IProfileApiClient`), not `GET /api/user/{code}` (admin-only) — a deliberate quirk carried over from `rxlink-sv`'s store. Introduced `IUserApiClient` (paged directory + get-by-code) and `IAvailabilityApiClient` — both reusable by later modules (Usuarios, Perfil). Add-slots form uses a fixed 10-row template shown/hidden via small JS (`site.js` `addSlotRows`) instead of dynamic server round-trips, to avoid list-index rebinding complexity — a deliberate simplification vs. the original's unbounded row list. |
| Pacientes (patient directory) | `(app)/pacientes`, `(app)/pacientes/personas`, `(app)/pacientes/[patientCode]/perfil` | — | ⬜ | Doctor dashboard's "Ver receta" links point at `pacientes/{code}/perfil` (currently 404). Backed by `src/lib/features/patients` (~920 lines) + `src/lib/features/medical-profile` (~2.5k lines, largest single feature — full clinical history/prescriptions view). |
| Enfermero → Pacientes | `(app)/enfermero/pacientes`, `(app)/enfermero/pacientes/[patientCode]` | — | ⬜ | Nurse dashboard's "Ir a pacientes"/"Ver historial" links point here (currently 404). Backed by `src/lib/features/nurse` (~780 lines) + shares `medical-profile` for the patient detail view. Patient-search API client (`IPatientApiClient`) already exists from Inicio — reuse it. |
| Usuarios (admin user management) | `(app)/usuarios`, `(app)/usuarios/personas` | — | ⬜ | Backed by `src/lib/features/users` (~860 lines) + `src/lib/features/persons` (~1.1k lines, shared by pacientes/personas too). `IUserApiClient` (paged list + get-by-code) already exists from Doctores — will need full CRUD (create/update/deactivate/activate) added to it. |
| Perfil (own profile) | `(app)/perfil`, `(app)/perfil/clave` | — | ⬜ | Small (~280 lines: `ChangePassword`, `ProfileInfoCard`), self-contained settings form — different shape than catalog CRUD. `IProfileApiClient` already exists (read-only `GetMyProfileAsync`) from Doctores — will need a change-password method added (`PATCH /api/profile/password`). |

## Suggested order (not binding — re-evaluate as we go)

1. ~~Especialidades~~ ✅ (reference implementation)
2. ~~Inicio~~ ✅ (role dashboards)
3. ~~Alergias, Medicamentos~~ ✅
4. ~~Doctores (disponibilidad)~~ ✅
5. Perfil — small, self-contained; `IProfileApiClient` groundwork already in place.
6. Usuarios (+ Pacientes/personas) — medium, shared `persons` groundwork used by other modules; `IUserApiClient` groundwork already in place.
7. Pacientes, Enfermero→Pacientes, Citas, Consultas — the big ones; do last since they're largest and some (Consultas, Pacientes' medical-profile) depend on patterns proven out by the smaller modules first.

## Next up

**Perfil** — see "Suggested order" above.
