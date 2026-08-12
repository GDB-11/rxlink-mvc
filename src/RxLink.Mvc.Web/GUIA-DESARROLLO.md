# Guía de desarrollo — nuevas vistas (RxLink.Mvc.Web)

Guía para añadir una nueva feature (módulo o CRUD) a la capa MVC **en armonía con las
vistas ya creadas** (Especialidades, Alergias, Medicamentos, Doctores). Léela completa
antes de empezar; los detalles de estética, htmx y "gotchas" evitan re-descubrir
decisiones ya tomadas.

Fuente de verdad de la arquitectura general: `README.md` (raíz del repo).
Tracker de qué falta por migrar: `MIGRATION.md` (raíz del repo).

---

## 1. Visión general del patrón

Cada feature sigue el mismo esqueleto que **Medicamentos** (el CRUD de referencia más
completo):

| Capa | Dónde | Rol |
|---|---|---|
| ApiClient | `RxLink.Mvc.ApiClient/<Feature>/` | Interfaz + DTOs + `HttpClient` tipado contra `rxlink-api` |
| Controller | `Controllers/<Feature>Controller.cs` | Acciones HTTP + orquestación htmx |
| ViewModels | `ViewModels/<Feature>/` | Modelos de las vistas (no son los DTOs) |
| Views | `Views/<Feature>/` | Razor: página, tabla, modales |

Regla de oro: **las vistas NO llaman a la API directamente** — el controller obtiene
datos vía el cliente tipado, los envuelve en un ViewModel y se los pasa a la vista.

---

## 2. Archivos a CREAR

### 2.1 `Controllers/<Feature>Controller.cs`

Copia la forma de `MedicationsController`. Convenciones:

- `[Authorize(Roles = "...")]` — replicar los roles que exige la API (Especialidades y
  Medicamentos son `Administrador`; Alergias es `Administrador,Doctor`).
- `[Route("configuracion/<ruta>")]` — la URL va aquí; **es independiente del nombre de
  la carpeta de vistas** (ver gotcha en §6).
- Métodos inyectados por constructor: `I<Feature>ApiClient` (+ `ILookupsApiClient` si
  el formulario tiene selects de catálogos).
- Acciones típicas de un CRUD de catálogo:
  - `Index` (GET) → página completa.
  - `Table` (GET `table`) → partial `_Table`, destino htmx de búsqueda/paginación.
  - `Form` (GET `form`) → partial `_FormModal` (crear o editar según `code`).
  - `Create` (POST) / `Update` (PUT `{code}`) → un `SaveAsync` privado compartido.
  - `<X>Confirm` (GET `{code}/<x>-confirm`) → carga el modal de confirmación.
  - `<X>` (PATCH `{code}/<x>`) → un `ToggleStatusAsync` privado compartido.
- Los botones de estado (desactivar/activar) usan `PATCH`, no DELETE (borrado lógico).
- La búsqueda y paginación **siempre** viajan de vuelta (`page`, `search`) para
  restaurar el mismo estado tras guardar.

### 2.2 `ViewModels/<Feature>/` — 5 archivos para un CRUD de catálogo

Copia los de `ViewModels/Medications/` y renombra:

| Archivo | Contenido |
|---|---|
| `<Feature>ListViewModel.cs` | record: `Items[]` (DTO de respuesta), `Page`, `PageSize`, `TotalCount`, `TotalPages`, `Search` |
| `<Feature>FormViewModel.cs` | clase con `DataAnnotations` en español (`[Required]`, `[Range]`, `[StringLength]`), `IsEditMode => Code is not null` |
| `<Feature>FormModalViewModel.cs` | record: `Form`, listas de lookups (si aplica), `Page`, `Search` |
| `<Feature>ConfirmViewModel.cs` | record: `Code`, `Name`, `Error? = null` |
| `<Feature>ConfirmModalViewModel.cs` | record: `Confirm`, `Page`, `Search` |

Detalles:
- Los mensajes de validación van en **español** y describen el campo, p.ej.
  `[Required(ErrorMessage = "El nombre es obligatorio.")]`.
- Los ViewModels son de la capa Web; los DTOs (de `RxLink.Mvc.ApiClient`) nunca se
  usan como modelo de formulario.

### 2.3 `Views/<Feature>/` — 6 archivos para un CRUD de catálogo

**La carpeta DEBE llamarse como el controlador** (ver gotcha §6).

| Archivo | Qué va |
|---|---|
| `Index.cshtml` | Encabezado (título + subtítulo), botón "Nuevo <X>", barra de búsqueda, `<div id="<feature>-table-container">` con el partial de la tabla y `<div id="modal"></div>` |
| `_Table.cshtml` | Tabla con filas, badges de estado, botones editar/desactivar/activar y paginación |
| `_FormModal.cshtml` | Modal con `<form hx-post="Create">` o `<form hx-put="Update">` según `IsEditMode` |
| `_<Feature>FormFields.cshtml` | Campos del formulario + `AntiForgeryToken` + campos ocultos `page`/`search` |
| `_DeactivateConfirmModal.cshtml` | Modal de confirmación para desactivar (`hx-patch`) |
| `_ActivateConfirmModal.cshtml` | Modal de confirmación para activar (`hx-patch`) |

---

## 3. Archivos a MODIFICAR (mínimo)

Solo estos, y solo si hace falta:

| Archivo | Cuándo / Qué |
|---|---|
| `Views\_ViewImports.cshtml` | **Casi siempre.** Añadir 2 `@using`: `...ViewModels.<Feature>` y `...ApiClient.<Feature>` (como las líneas 9 y 16 de Medicamentos). Si no, las vistas no compilan. |
| `Services\IconRegistry.cs` | **Solo si** las vistas usan un ícono Tabler que aún no existe en `Icons`. Añadir 1 línea por ícono (copiar el `body` del SVG desde `@iconify-json/tabler` o tabler.io). Reusa los existentes siempre que puedas. |
| `wwwroot\js\site.js` | **Solo si** introduces un comportamiento JS nuevo (p.ej. `addSlotRows()` que añadió Doctores). `htmxModal()` y `searchClear()` ya son genéricos: los reutiliza cualquier CRUD sin tocar nada. |

**Nunca se modifican** al crear un CRUD de catálogo:

- `Views\_ViewStart.cshtml`, `Views\Shared\_AppLayout.cshtml`, `Views\Shared\_HeadAssets.cshtml`
- `wwwroot\lib\htmx.min.js`
- `TagHelpers\IconTagHelper.cs`
- `Views\Shared\Components\Sidebar\Default.cshtml` / `TopBar\Default.cshtml` — ya
  renderizan el nuevo item de navegación desde los datos de la API.
- `wwwroot\css\app.css` / `site.css` — Tailwind escanea `.cshtml` automáticamente.

---

## 4. Convenciones de estilo (armonía visual)

### Paleta y modo oscuro

- Paleta **stone** (fondos/textos) + **teal** (acento/primario). Botón primario:
  `bg-teal-500 hover:bg-teal-600 dark:bg-teal-600 dark:hover:bg-teal-700`.
- **Cada clase que toque color/fondo/texrto lleva su variante `dark:`**. No se
  escribe solo el modo claro.
- Estados: Activo = badge `bg-teal-100 text-teal-900 dark:bg-teal-900 dark:text-teal-300`;
  Inactivo = `bg-stone-100 text-stone-600 dark:bg-stone-700 dark:text-stone-400`.
- Errores: `border-rose-500 bg-rose-50 ... dark:bg-rose-950/30`.

### Tipografía

- Sin serif (`Outfit`) para todo el body; los títulos de página usan `Instrument Serif`:
  `class="text-2xl font-semibold text-stone-900 dark:text-stone-50" style="font-family: 'Instrument Serif', serif;"`.
- Tamaños habituales: títulos `text-2xl`, subtítulos `text-sm text-stone-500`, labels
  `text-sm font-medium text-stone-700`, inputs `text-sm py-2.5 px-3.5`.

### Íconos

- Tag helper: `<icon name="nombre" size="16" />` (default 20). Íconos de Tabler.
- Usados por los CRUD: `plus`, `search`, `x`, `pencil`, `ban`, `circle-check`,
  `chevron-left`, `chevron-right`. Verifica `IconRegistry.Icons` antes de añadir uno nuevo.

### Botones de acción

- Icon-button de fila: `cursor-pointer rounded-lg p-1.5 text-stone-500 hover:bg-teal-50 hover:text-teal-700 dark:text-stone-400 dark:hover:bg-teal-900/30 dark:hover:text-teal-400` (editar/activar). Para desactivar, `rose` en vez de `teal`.
- Botón primario (submit/Crear): teal sólido (ver paleta).
- Botón cancelar: `rounded-lg border border-stone-200 px-4 py-2 text-sm font-medium text-stone-600 hover:bg-stone-50 dark:border-stone-700 dark:text-stone-400 dark:hover:bg-stone-700`.

### Formularios

- Cada campo: `<label asp-for="Form.X">` + input/select con clase base común y
  borde rojo condicional según `ViewData.ModelState["Form.X"]?.Errors.Count > 0`
  (ver `_MedicationFormFields.cshtml`).
- `<span asp-validation-for="Form.X" class="mt-1 block text-xs text-rose-600 dark:text-rose-400">`.
- Selects con `<option value="0">Seleccione…</option>` + `@foreach` sobre la lista de
  lookups del ViewModel.
- `maxlength` coherente con los `[StringLength]` del ViewModel.

### Modales

- Contenedor: `fixed inset-0 z-50 flex items-center justify-center bg-stone-950/60 p-4 backdrop-blur-sm`.
- Tarjeta: `w-full max-w-lg overflow-hidden rounded-xl bg-white shadow-xl dark:bg-stone-800` (form) / `max-w-sm` (confirm).
- Header con borde inferior, body con `max-h-[70vh] overflow-y-auto`, footer con borde superior y botones alineados a la derecha.

---

## 5. Convenciones htmx (CRUD de catálogo)

- **Búsqueda**: input con `hx-get="Table"`, `hx-trigger="input changed delay:400ms, search"`,
  `hx-target="#<feature>-table-container"`, `hx-swap="innerHTML"`. Botón limpiar con
  `data-clear-search` (ya funciona con `site.js`).
- **Paginación**: botones con `hx-get="Table"` + `hx-include="#<feature>-search-input"`,
  target el contenedor de la tabla.
- **Abrir modal**: `hx-get="Form"` (o `DeactivateConfirm`/`ActivateConfirm`) con
  `hx-target="#modal"`, `hx-swap="innerHTML"`.
- **Formularios del modal**: `hx-post="Create"` / `hx-put="Update"` / `hx-patch="<X>"`
  con `hx-target="#<feature>-table-container"`, `hx-swap="innerHTML"`.
- **CSRF**: toda forma mutante incluye `@Html.AntiForgeryToken()` como campo oculto
  (htmx serializa todos los campos del form, no hace falta header).
- **Misma URL, dos resultados** (éxito/error): en éxito el controller responde con la
  tabla refrescada + cabecera `HX-Trigger: modal:close`; en error de validación o de
  API responde con las cabeceras `HX-Retarget: #modal` + `HX-Reswap: innerHTML` y
  devuelve el modal re-renderizado con los errores (`SaveAsync`/`ToggleStatusAsync`).
- **Cerrar modal**: el listener de `site.js` atiende `modal:close` (disparado por el
  servidor) y `[data-close-modal]` (botón Cancelar, local).
- **Estado tras guardar**: `page`/`search` viajan como campos ocultos del form para
  que la tabla recargada muestre la misma página/búsqueda.

---

## 6. Gotchas (errores ya encontrados en el repo)

1. **La carpeta de vistas debe llamarse como el CONTROLADOR, no como la URL.**
   `MedicationsController` + `Views/Medications/*`. Si la URL es
   `configuracion/medicamentos` pero pones las vistas en
   `Views/Configuracion/Medications/*`, MVC no las encuentra. La URL se decora con
   `[Route]`, el folder de vistas sigue al nombre del controlador.
2. **El parámetro de la acción se llama `form`, no `model`.** Cuando el modelo del form
   es un wrapper (`<Feature>FormModalViewModel` con propiedad `Form`) y los campos se
   envían como `Form.X`, la acción receptora debe declarar el parámetro con ese
   prefijo: `public Task<IActionResult> Create(<Feature>FormViewModel form, int page, string? search)`.
   Si lo llamas `model`, el binding falla en silencio y todos los campos llegan vacíos.
3. **Mensajes de error desde la API**: los clientes lanzan `ApiClientException` con el
   `message` de la API; el controller lo captura en `SaveAsync`/`ToggleStatusAsync` y lo
   muestra dentro del modal (`ModelState.AddModelError(string.Empty, ...)` o el campo
   `Error` del Confirm). No lo dejes pasar.
4. **Roles**: respeta los de la API. Un `[Authorize]` más restrictivo corta a usuarios
   legítimos; uno más permisivo deja entrar a quien la API rechazará luego.

---

## 7. Checklist de una feature nueva

- [ ] `RxLink.Mvc.ApiClient/<Feature>/` — DTOs, interfaz, cliente; registrado en
      `ServiceCollectionExtensions` con `.AddHttpMessageHandler<AuthTokenHandler>()`.
- [ ] `Controllers/<Feature>Controller.cs`.
- [ ] `ViewModels/<Feature>/` — los 5 archivos del patrón.
- [ ] `Views/<Feature>/` — los 6 archivos del patrón (nombre = controlador).
- [ ] `_ViewImports.cshtml` — 2 `@using`.
- [ ] `IconRegistry.cs` — íconos nuevos, solo si faltan.
- [ ] `site.js` — solo si hay interacción nueva.
- [ ] Build: `dotnet build` sin warnings ni errores.
- [ ] `npm run build:css` si cambiaste clases (Tailwind escanea los `.cshtml`).
- [ ] Probar contra `rxlink-api` corriendo: listado, búsqueda, paginación, crear,
      editar, activar/desactivar, y los dos caminos del modal (éxito y error).
- [ ] Actualizar `MIGRATION.md` (raíz) con el estado del módulo.
