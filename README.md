# RxLink.Mvc

.NET 10 MVC + htmx rewrite of the RxLink frontend (currently SvelteKit, in `rxlink-sv`).
The backend (`rxlink-api`) and database are **untouched** — this project only replaces
the frontend, calling the same JSON REST API.

This first pass is a **scaffold + one fully-built reference feature** (auth +
Especialidades), meant to establish the pattern so a second developer can replicate it
for the remaining pages without re-deriving the architecture each time.

## Stack

- ASP.NET Core 10 MVC (Razor views, server-rendered)
- [htmx](https://htmx.org) 2.0 (vendored in `wwwroot/lib/htmx.min.js`, no CDN) for partial
  page updates — search, pagination, modals — without a SPA framework
- Tailwind CSS v4 (same config as `rxlink-sv`'s `src/app.css`: stone/teal palette,
  class-based dark mode, `@tailwindcss/forms` + `@tailwindcss/typography`)
- Icons: inlined Tabler Icons SVGs (MIT licensed, same icon set the Svelte app uses via
  `@tabler/icons-svelte`) — see `Services/IconRegistry.cs`

## Project layout

```
RxLink.Mvc.sln
src/
  RxLink.Mvc.ApiClient/    class library — DTOs + typed HttpClients for rxlink-api
    Auth/                  AuthApiClient, AuthTokenHandler, claims factory
    Navigation/            NavigationApiClient
    Specialties/           SpecialtyApiClient (the reference feature)
  RxLink.Mvc.Web/          ASP.NET Core MVC app
    Controllers/
    Views/
    ViewModels/
    Components/            TopBarViewComponent, SidebarViewComponent
    Services/               IconRegistry, NavigationRequestCache, active-module resolver
    TagHelpers/            <icon name="..." /> tag helper
    wwwroot/
package.json               Tailwind CLI build (`npm run watch:css` / `build:css`)
```

Two projects only — deliberately not a full Clean-Architecture/CQRS split. The typed
`IHttpClientFactory` clients + a shared `AuthTokenHandler` + per-feature ViewModels
already give clean separation without extra layers to onboard through.

## Prerequisites

- .NET 10 SDK
- Node.js (for the Tailwind CLI — there's no bundler/Vite here, .NET has its own dev
  server)
- `rxlink-api` running locally (default expected at `http://localhost:5207`, see
  `appsettings.Development.json`'s `Api:BaseUrl`)

## Running it

```bash
npm install                 # once
npm run watch:css           # terminal 1 — rebuilds wwwroot/css/site.css on change
cd src/RxLink.Mvc.Web
dotnet watch run            # terminal 2
```

Two terminals, not one integrated pipeline — this keeps the Tailwind CLI and the
ASP.NET Core dev server independent and easy to reason about, instead of wiring a
fragile MSBuild pre-build step.

## Auth architecture — why a cookie, not localStorage

The Svelte app stores rxlink-api's access/refresh JWTs in `localStorage` and attaches
`Authorization: Bearer` on every client-side `fetch` (`src/lib/api/api.ts`), refreshing
on 401. In server-rendered MVC the **browser never sees those tokens** — the server
does, instead:

- ASP.NET Core cookie authentication (`RxLinkAuthConstants.CookieScheme`) is the
  browser-facing session. The encrypted cookie's claims carry the rxlink-api tokens
  (`RxLinkClaimTypes.AccessToken/RefreshToken/ExpiresAt`) plus display info
  (`userCode`, `username`, `fullName`, `roleName`).
- `AuthTokenHandler` (a `DelegatingHandler`) is attached to every authenticated typed
  client via `.AddHttpMessageHandler<AuthTokenHandler>()`. It reads the access token
  from the signed-in user's claims, attaches the Bearer header, and on a 401 calls
  `/api/auth/refresh`, re-issues the cookie via `SignInAsync`, and retries once — the
  server-side equivalent of `api.ts`'s interceptor.
- **Known simplification:** concurrent 401s from the same user each trigger their own
  refresh call rather than sharing one in-flight refresh (the Svelte client queues
  these since it's single-tab; a server has many concurrent requests per user). Fine
  at this scale — revisit only if refresh volume becomes a real concern.

`AuthController` (`/login`, `/logout`) is the only place `SignInAsync`/`SignOutAsync`
are called from a request; `AuthClaimsFactory.CreatePrincipal()` is the single source of
truth for what goes into the cookie, shared with `AuthTokenHandler`'s refresh path.

## Navigation (topbar + sidebar)

`GET /api/navigation` returns the full role-filtered module/item tree in one call — the
Svelte app fetches it once and keeps everything in a client store, switching the visible
module's items with zero network calls. This MVC app does the same: `TopBarViewComponent`
and `SidebarViewComponent` share one fetch per request via `NavigationRequestCache`
(scoped), and `Sidebar/Default.cshtml` renders **every** module's item list up front
(only the active one visible) — clicking a module tab in the topbar just toggles
which `<ul>` is shown via a few lines of vanilla JS (`site.js`'s `moduleTabs()`), no
htmx round-trip needed, matching the original's behavior exactly.

## htmx conventions used by the Especialidades feature

- **Search / pagination**: `hx-get` on the search input / pagination buttons targeting
  `#specialty-table-container`, swapping in the `_Table` partial.
- **Create / edit modal**: a button/link `hx-get`s a form partial into `#modal`. The
  `<form>` inside uses `hx-post`/`hx-put` targeting `#specialty-table-container`.
- **Validation errors**: on failure the controller sets `HX-Retarget: #modal` +
  `HX-Reswap: innerHTML` response headers so the *same* endpoint can either return the
  refreshed table (success) or re-render the form with errors (failure) — without two
  separate URLs.
- **Closing the modal**: on success the controller sets `HX-Trigger: modal:close`; a
  `site.js` listener clears `#modal`'s innerHTML. Cancel buttons do the same locally via
  `data-close-modal`.
- **CSRF**: every mutating form includes `@Html.AntiForgeryToken()` as a hidden field —
  htmx serializes all fields of the form it's attached to, so this needs no extra
  wiring (no header/meta-tag dance required).
- Current page/search are round-tripped as hidden `page`/`search` inputs so a
  create/edit/activate/deactivate reloads the same table state the user was looking at
  (mirrors `specialties.svelte.ts`'s `loadPage()` re-using `_page`/`_search`).

## Adding a new CRUD feature (e.g. Alergias) — copy this pattern

1. **ApiClient**: new folder `RxLink.Mvc.ApiClient/Allergies/` with DTOs (mirror
   `src/lib/api/allergyApi.ts` field-for-field), an `IAllergyApiClient` +
   `AllergyApiClient` (see `Specialties/SpecialtyApiClient.cs`). Register it in
   `ServiceCollectionExtensions.AddRxLinkApiClients` with
   `.AddHttpMessageHandler<AuthTokenHandler>()`.
2. **ViewModels**: `Web/ViewModels/Allergies/` — a list VM, a form VM with
   `[Required]`/`[StringLength]` matching the DB column constraints (check
   `rxlink-db`'s migration for the table), a form-modal VM and confirm-modal VM
   wrapping page/search (see `SpecialtyFormModalViewModel`/`SpecialtyConfirmModalViewModel`).
3. **Controller**: copy `SpecialtiesController`'s shape — `Index`, `Table`, `Form`,
   `Create`/`Update`, `*Confirm` + the PATCH actions, same `HX-Retarget`/`HX-Trigger`
   pattern in a shared-looking `SaveAsync`/`ToggleStatusAsync` pair.
4. **Views**: `Views/Configuracion/Allergies/` — `Index`, `_Table`, `_FormModal`,
   `_<Entity>FormFields`, `_DeactivateConfirmModal`, `_ActivateConfirmModal`. Copy the
   Especialidades ones and rename/adjust fields.
5. **Icons**: if the nav seed data (`rxlink-db` migrations, `NavigationItem.Icon`)
   references a Tabler icon name not yet in `IconRegistry.Icons`, add it — the body
   markup can be sourced from the `@iconify-json/tabler` npm package's `icons.json`
   (`icons["<name>"].body`) or by matching Tabler's own SVGs at tabler.io/icons; keep
   the same 24×24 viewBox / `stroke="currentColor"` conventions already in the file.

## What's deliberately simplified for now

- `BrandingPanel`'s decorative `CrossPattern`/`DecorativeRings` background SVGs were
  skipped on the login page — everything else (copy, quote, feature list, logo,
  copyright) is faithful.
- Only Especialidades has full CRUD; every other route in the nav seed
  (`rxlink-db` migrations, e.g. `/pacientes`, `/doctores`, `/usuarios`, `/citas`,
  `/consultas`, `/enfermero/*`, `/perfil`, `/configuracion/{medicamentos,alergias}`)
  still needs a controller + views following the pattern above.
- `HomeController.Inicio` is a placeholder landing page, not the real dashboard(s)
  per role.

## Verified so far

Full walkthrough completed end-to-end against a live `rxlink-api` + real database:

- Solution builds clean (`dotnet build`), 0 warnings/errors.
- Tailwind CLI picks up classes from `.cshtml` files correctly.
- Unauthenticated `/` redirects to `/login`; invalid credentials show the friendly
  Spanish error (real 401 from the API); valid login redirects to `/inicio`.
- TopBar/Sidebar render the real role-filtered navigation tree for the logged-in user
  (5 modules for an admin account), active-module/active-item highlighting matches the
  current path, and all module item-lists are present in the DOM (client-side tab
  switch, no refetch) as designed.
- Especialidades: list + pagination (2 pages of seeded data), search filtering, create,
  edit, deactivate, and activate all round-tripped correctly against the live API,
  including the `HX-Retarget`/`HX-Reswap`/`HX-Trigger` header choreography.

**Bug found and fixed during this verification** — worth knowing before you add a new
feature: MVC resolves a bare `View()`/`PartialView()` call using the **controller's
name**, not the attribute-routed URL. Views were initially placed at
`Views/Configuracion/Specialties/*` (mirroring the URL path) and `SpecialtiesController`
couldn't find them — they had to move to `Views/Specialties/*` (matching the controller
name). The URL (`/configuracion/especialidades`) stays fully decoupled via the
`[Route]` attribute; only the *views folder* has to match the controller name unless
you pass an explicit view path.

Also note: when a Razor form's model is a wrapper type (e.g. `SpecialtyFormModalViewModel`
with a `Form` property) and fields are emitted via `asp-for="Form.Name"`, the receiving
controller action's parameter must be named `form` (matching that prefix) — not `model`
— or binding silently no-ops and every field comes back empty/default.
