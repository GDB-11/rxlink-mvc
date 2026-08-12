# RxLink — Documentación de API para Aplicación Móvil de Pacientes

> **Audiencia:** Equipo Android / Kotlin que desarrolla la aplicación móvil exclusiva para pacientes.
> **Fecha:** 2026-06-18

---

## Índice

1. [Descripción general](#1-descripción-general)
2. [URL base y entornos](#2-url-base-y-entornos)
3. [Autenticación](#3-autenticación)
4. [Convenciones generales](#4-convenciones-generales)
5. [Formato de errores](#5-formato-de-errores)
6. [Flujo de registro](#6-flujo-de-registro)
7. [Login y manejo de tokens](#7-login-y-manejo-de-tokens)
8. [Descubrimiento de médicos](#8-descubrimiento-de-médicos)
9. [Reserva de cita](#9-reserva-de-cita)
10. [Citas del paciente](#10-citas-del-paciente)
11. [Historial médico — Diagnósticos](#11-historial-médico--diagnósticos)
12. [Historial médico — Recetas](#12-historial-médico--recetas)
13. [Perfil del paciente](#13-perfil-del-paciente)
14. [Máquina de estados de la cita](#14-máquina-de-estados-de-la-cita)
15. [Tipos de consulta](#15-tipos-de-consulta)
16. [Implementaciones recientes](#16-implementaciones-recientes)
17. [Resumen del flujo completo](#17-resumen-del-flujo-completo)


---

## 1. Descripción general

RxLink es una plataforma de gestión clínica. La aplicación móvil es exclusiva para **pacientes**: autoregistro, búsqueda de médicos por especialidad, reserva de citas (virtual o presencial), pago simulado y acceso de solo lectura a sus diagnósticos y recetas.

Los pacientes son un **dominio de autenticación separado** del personal de la clínica (administradores, médicos, enfermeros). Utilizan endpoints de autenticación propios y reciben un JWT con el claim personalizado `patient_code`, distinto del claim `sub` del personal.

---

## 2. URL base y entornos

| Entorno | URL base |
|---------|----------|
| Desarrollo local | `http://localhost:5207` |
| Staging / Producción | Por confirmar con el equipo de backend |

Todos los endpoints tienen el prefijo `/api`.

---

## 3. Autenticación

### 3.1 Tipo de token

Bearer JWT. Incluir el access token en cada solicitud autenticada:

```
Authorization: Bearer <accessToken>
```

### 3.2 Claims del JWT del paciente

| Claim | Tipo | Descripción |
|-------|------|-------------|
| `patient_code` | UUID (string) | Identificador público del paciente — usado internamente por la API |
| `role` | `"Patient"` | Claim de rol — requerido para autorización |
| `email` | string | Correo electrónico del paciente |

> **Importante:** El claim `patient_code` es distinto del claim `sub` que usan los tokens del personal. Nunca mezclar los dos tipos de tokens.

### 3.3 Vida útil de los tokens

Los tiempos de expiración exactos son configurables en el servidor. Tratar el campo `expiresAt` de la respuesta como fuente autoritativa.

### 3.4 Estrategia de refresco de token

1. Antes de cualquier llamada autenticada, verificar si el access token ha expirado (`expiresAt`).
2. Si expiró, llamar a `POST /api/patient-auth/refresh` con el refresh token almacenado.
3. Si el refresh devuelve `401`, la sesión expiró por completo — redirigir al usuario a la pantalla de login.
4. Almacenar ambos tokens de forma segura (Android Keystore / EncryptedSharedPreferences).

---

## 4. Convenciones generales

### 4.1 Identificadores

Todos los identificadores públicos en parámetros y cuerpos son **UUIDs**. Nunca se exponen IDs enteros. Los parámetros de ruta siempre son `{code}` de tipo UUID.

### 4.2 Formatos de fecha y hora

| Tipo | Formato | Ejemplo |
|------|---------|---------|
| Fecha (`DateOnly`) | `"YYYY-MM-DD"` | `"1990-04-15"` |
| Fecha y hora (`DateTimeOffset`) | ISO 8601 UTC | `"2026-06-17T14:30:00+00:00"` |

### 4.3 Paginación

Las respuestas paginadas siguen la estructura:

```json
{
  "items": [...],
  "total": 42,
  "page": 1,
  "pageSize": 10
}
```

Tamaño de página por defecto: `10`. Enviar `page` y `pageSize` como query parameters.

### 4.4 Content-Type

Todas las solicitudes con cuerpo (POST/PUT/PATCH) deben enviarse como JSON:

```
Content-Type: application/json
```

---

## 5. Formato de errores

### 5.1 Errores de dominio

La mayoría de los errores devuelven un objeto con `message`:

```json
{ "message": "Descripción del error." }
```

Los errores `500` pueden incluir `details` adicionales:

```json
{ "message": "Error al procesar la solicitud.", "details": "Información técnica adicional." }
```

### 5.2 Errores de validación (`400 Bad Request`)

Cuando el cuerpo de la solicitud no supera la validación de modelo, la respuesta tiene la siguiente estructura. Los nombres de campo están en **camelCase**:

```json
{
  "title": "One or more validation errors occurred.",
  "errors": {
    "email": ["The Email field is not a valid e-mail address."],
    "password": ["The field Password must be a string or array type with a minimum length of '8'."]
  }
}
```

### 5.3 Tabla de códigos HTTP

| Código | Significado |
|--------|-------------|
| `200 OK` | Operación exitosa con cuerpo de respuesta |
| `201 Created` | Recurso creado exitosamente |
| `204 No Content` | Operación exitosa sin cuerpo |
| `400 Bad Request` | Error de validación — revisar `errors` en el cuerpo |
| `401 Unauthorized` | Token ausente, inválido o sesión expirada |
| `403 Forbidden` | Autenticado pero sin permiso para esta acción |
| `404 Not Found` | Recurso no encontrado |
| `409 Conflict` | Regla de negocio violada (slot ya reservado, transición inválida, etc.) |
| `422 Unprocessable Entity` | Error semántico (ej. fecha en el pasado) |
| `500 Internal Server Error` | Fallo interno del servidor |

---

## 6. Flujo de registro

### 6.1 Cargar datos de referencia (públicos — sin token)

Antes de mostrar el formulario de registro, cargar los datos para los selectores.

---

#### `GET /api/documenttype`

Devuelve todos los tipos de documento activos (DNI, Pasaporte, etc.).

**Autenticación:** Ninguna (público)

**Respuesta `200 OK`:**
```json
[
  { "code": "a1b2c3d4-e5f6-7890-abcd-ef1234567890", "name": "DNI" },
  { "code": "b2c3d4e5-f6a7-8901-bcde-f12345678901", "name": "Pasaporte" },
  { "code": "c3d4e5f6-a7b8-9012-cdef-123456789012", "name": "Carné de extranjería" }
]
```

**Errores posibles:**

| Estado | Cuerpo | Condición |
|--------|--------|-----------|
| `500` | `{ "message": "Error inesperado al procesar la solicitud." }` | Fallo del servidor |

---

#### `GET /api/sex`

Devuelve todas las opciones de sexo biológico.

**Autenticación:** Ninguna (público)

**Respuesta `200 OK`:**
```json
[
  { "code": "d4e5f6a7-b8c9-0123-defa-234567890123", "name": "Masculino" },
  { "code": "e5f6a7b8-c9d0-1234-efab-345678901234", "name": "Femenino" }
]
```

**Errores posibles:**

| Estado | Cuerpo | Condición |
|--------|--------|-----------|
| `500` | `{ "message": "Error inesperado al procesar la solicitud." }` | Fallo del servidor |

---

#### `GET /api/consultationtype`

Devuelve todos los tipos de consulta activos (Virtual, Presencial).

**Autenticación:** Ninguna (público)

**Respuesta `200 OK`:**
```json
[
  { "code": "22334455-6677-8899-aabb-223344556677", "name": "Virtual" },
  { "code": "33445566-7788-99aa-bbcc-334455667788", "name": "Presencial" }
]
```

> Usar el `code` devuelto como `consultationTypeCode` al crear una cita (§9.3).

**Errores posibles:**

| Estado | Cuerpo | Condición |
|--------|--------|-----------|
| `500` | `{ "message": "Error inesperado al procesar la solicitud." }` | Fallo del servidor |

---

### 6.2 Registrar paciente

#### `POST /api/patient-auth/register`

**Autenticación:** Ninguna (público)

**Cuerpo de la solicitud:**
```json
{
  "names": "Juan Carlos",
  "surnames": "Pérez García",
  "birthDate": "1990-04-15",
  "sexCode": "d4e5f6a7-b8c9-0123-defa-234567890123",
  "phone": "+51987654321",
  "alternativePhone": "+51912345678",
  "email": "juan@example.com",
  "address": "Av. Lima 123, Miraflores",
  "emergencyContactName": "María Pérez",
  "emergencyContactPhone": "+51998877665",
  "documentTypeCode": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "documentNumber": "12345678",
  "password": "MiClave2024!"
}
```

| Campo | Requerido | Restricciones |
|-------|-----------|---------------|
| `names` | Sí | máx. 200 caracteres |
| `surnames` | Sí | máx. 150 caracteres |
| `birthDate` | Sí | formato `YYYY-MM-DD` |
| `sexCode` | Sí | UUID obtenido de `GET /api/sex` |
| `phone` | Sí | máx. 30 caracteres |
| `alternativePhone` | No | máx. 30 caracteres |
| `email` | Sí | email válido, máx. 254 caracteres |
| `address` | No | string libre |
| `emergencyContactName` | No | máx. 200 caracteres |
| `emergencyContactPhone` | No | máx. 30 caracteres |
| `documentTypeCode` | Sí | UUID obtenido de `GET /api/documenttype` |
| `documentNumber` | Sí | máx. 50 caracteres |
| `password` | Sí | mín. 8 caracteres |

**Respuesta `200 OK` — registrado e ingresado automáticamente:**
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "dGhpcyBpcyBhIHJlZnJlc2ggdG9rZW4...",
  "expiresAt": "2026-06-17T15:30:00Z",
  "patient": {
    "patientCode": "11223344-5566-7788-99aa-bbccddeeff00",
    "names": "Juan Carlos",
    "surnames": "Pérez García",
    "email": "juan@example.com",
    "medicalRecordNumber": "HC-0042"
  }
}
```

**Errores posibles:**

| Estado | Cuerpo | Condición |
|--------|--------|-----------|
| `400` | `{ "title": "One or more validation errors occurred.", "errors": { "email": ["The Email field is not a valid e-mail address."], "password": ["The field Password must be a string or array type with a minimum length of '8'."] } }` | Datos del formulario inválidos |
| `404` | `{ "message": "La persona indicada no existe en el sistema." }` | `personCode` enviado pero no existe |
| `409` | `{ "message": "Ya existe una cuenta con esas credenciales. Por favor inicia sesión." }` | El email ya está registrado |
| `500` | `{ "message": "Error al generar el token de acceso.", "details": "..." }` | Fallo interno al crear el JWT |
| `500` | `{ "message": "Error al almacenar la sesión.", "details": "..." }` | Fallo interno al guardar el refresh token |

---

## 7. Login y manejo de tokens

### 7.1 Login

#### `POST /api/patient-auth/login`

**Autenticación:** Ninguna (público)

**Cuerpo de la solicitud:**
```json
{
  "email": "juan@example.com",
  "password": "MiClave2024!"
}
```

**Respuesta `200 OK`:**
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "dGhpcyBpcyBhIHJlZnJlc2ggdG9rZW4...",
  "expiresAt": "2026-06-17T15:30:00Z",
  "patient": {
    "patientCode": "11223344-5566-7788-99aa-bbccddeeff00",
    "names": "Juan Carlos",
    "surnames": "Pérez García",
    "email": "juan@example.com",
    "medicalRecordNumber": "HC-0042"
  }
}
```

**Errores posibles:**

| Estado | Cuerpo | Condición |
|--------|--------|-----------|
| `400` | `{ "title": "One or more validation errors occurred.", "errors": { "email": ["The Email field is not a valid e-mail address."] } }` | Email con formato inválido |
| `401` | `{ "message": "Correo electrónico o contraseña incorrectos." }` | Credenciales incorrectas |
| `401` | `{ "message": "La cuenta se encuentra inactiva. Contacte al administrador." }` | Cuenta desactivada por la clínica |
| `401` | `{ "message": "Esta cuenta no tiene acceso al app. Contacte al administrador." }` | Paciente sin credenciales de app configuradas |
| `500` | `{ "message": "Error al generar el token de acceso.", "details": "..." }` | Fallo interno |

---

### 7.2 Refrescar token

#### `POST /api/patient-auth/refresh`

**Autenticación:** Ninguna (público)

**Cuerpo de la solicitud:**
```json
{
  "refreshToken": "dGhpcyBpcyBhIHJlZnJlc2ggdG9rZW4..."
}
```

**Respuesta `200 OK`** — misma estructura que el login (§7.1), con tokens nuevos.

**Errores posibles:**

| Estado | Cuerpo | Condición |
|--------|--------|-----------|
| `400` | `{ "title": "One or more validation errors occurred.", "errors": { "refreshToken": ["The refreshToken field is required."] } }` | Campo vacío |
| `401` | `{ "message": "Sesión no encontrada o expirada." }` | Refresh token inválido o expirado — forzar logout |
| `500` | `{ "message": "Error al generar el token de acceso.", "details": "..." }` | Fallo interno |

---

### 7.3 Logout

#### `POST /api/patient-auth/logout`

**Autenticación:** Bearer token del paciente requerido

**Cuerpo de la solicitud:** Ninguno

**Respuesta `204 No Content`:** Sin cuerpo.

Invalida el refresh token en el servidor. Después de esta llamada, eliminar ambos tokens del almacenamiento local.

**Errores posibles:**

| Estado | Cuerpo | Condición |
|--------|--------|-----------|
| `401` | Sin cuerpo | Token ausente o inválido |
| `500` | `{ "message": "Error inesperado al procesar la solicitud." }` | Fallo interno |

---

## 8. Descubrimiento de médicos

Ambos endpoints son **públicos** — no requieren token. Son el punto de entrada para navegar antes de registrarse.

### 8.1 Listar todas las especialidades activas

#### `GET /api/specialties`

**Autenticación:** Ninguna (público)

**Respuesta `200 OK`:**
```json
[
  {
    "specialtyCode": "aabbccdd-eeff-0011-2233-445566778899",
    "name": "Cardiología",
    "doctorCount": 3
  },
  {
    "specialtyCode": "bbccddee-ff00-1122-3344-556677889900",
    "name": "Pediatría",
    "doctorCount": 5
  },
  {
    "specialtyCode": "ccddeeff-0011-2233-4455-667788990011",
    "name": "Dermatología",
    "doctorCount": 2
  }
]
```

**Errores posibles:**

| Estado | Cuerpo | Condición |
|--------|--------|-----------|
| `500` | `{ "message": "Error inesperado al procesar la solicitud de especialidades." }` | Fallo interno |

---

### 8.2 Obtener médicos de una especialidad

#### `GET /api/specialty/{code}/doctors`

**Autenticación:** Ninguna (público)

**Parámetro de ruta:**

| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| `code` | UUID | `specialtyCode` obtenido en §8.1 |

**Ejemplo de solicitud:**
```
GET /api/specialty/aabbccdd-eeff-0011-2233-445566778899/doctors
```

**Respuesta `200 OK`:**
```json
[
  {
    "userCode": "ddeeff00-1122-3344-5566-778899001122",
    "names": "Carlos Alberto",
    "surnames": "Mendoza Ríos",
    "licenseNumber": "CMP-12345",
    "specialtyName": "Cardiología"
  },
  {
    "userCode": "eeff0011-2233-4455-6677-889900112233",
    "names": "Ana",
    "surnames": "Torres Vega",
    "licenseNumber": "CMP-67890",
    "specialtyName": "Cardiología"
  }
]
```

> `userCode` es el código del médico y se usa en todos los pasos siguientes de reserva.  
> `licenseNumber` puede ser `null` si el médico no tiene número de colegiatura registrado.

**Errores posibles:**

| Estado | Cuerpo | Condición |
|--------|--------|-----------|
| `404` | `{ "message": "La especialidad no fue encontrada o ya está inactiva." }` | La especialidad no existe o fue desactivada |
| `500` | `{ "message": "Error inesperado al procesar la solicitud de especialidades." }` | Fallo interno |

---

## 9. Reserva de cita

El flujo de reserva tiene tres pasos: elegir fecha → elegir horario → confirmar y pagar.

### 9.1 Obtener fechas disponibles

Devuelve las fechas (dentro de los próximos 30 días desde hoy) que tienen al menos un slot libre.

#### `GET /api/doctor/{code}/available-dates`

**Autenticación:** Ninguna (público)

**Parámetro de ruta:**

| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| `code` | UUID | `userCode` del médico obtenido en §8.2 |

**Ejemplo de solicitud:**
```
GET /api/doctor/ddeeff00-1122-3344-5566-778899001122/available-dates
```

**Respuesta `200 OK`:**
```json
{
  "doctorCode": "ddeeff00-1122-3344-5566-778899001122",
  "availableDates": [
    "2026-06-18",
    "2026-06-19",
    "2026-06-23",
    "2026-06-25"
  ]
}
```

> Si el médico no tiene ninguna disponibilidad en los próximos 30 días, `availableDates` será un array vacío `[]`.

**Errores posibles:**

| Estado | Cuerpo | Condición |
|--------|--------|-----------|
| `500` | `{ "message": "Error inesperado al procesar la solicitud de disponibilidad." }` | Fallo interno |

---

### 9.2 Obtener horarios disponibles para una fecha

#### `GET /api/doctor/{code}/available-slots`

**Autenticación:** Ninguna (público)

**Parámetro de ruta:**

| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| `code` | UUID | `userCode` del médico |

**Query parameter:**

| Parámetro | Tipo | Requerido | Descripción |
|-----------|------|-----------|-------------|
| `date` | `YYYY-MM-DD` | Sí | Fecha seleccionada en el paso anterior |

**Ejemplo de solicitud:**
```
GET /api/doctor/ddeeff00-1122-3344-5566-778899001122/available-slots?date=2026-06-18
```

**Respuesta `200 OK`:**
```json
{
  "doctorCode": "ddeeff00-1122-3344-5566-778899001122",
  "date": "2026-06-18",
  "slots": [
    { "availabilityCode": "ff001122-3344-5566-7788-990011223344", "time": "09:00" },
    { "availabilityCode": "00112233-4455-6677-8899-001122334455", "time": "09:30" },
    { "availabilityCode": "11223344-5566-7788-99aa-112233445566", "time": "10:30" }
  ]
}
```

> Devuelve `slots: []` (no `404`) cuando no hay slots disponibles en esa fecha.  
> Guardar el `availabilityCode` del slot que el paciente elija — es requerido en el paso siguiente.

**Errores posibles:**

| Estado | Cuerpo | Condición |
|--------|--------|-----------|
| `400` | `{ "title": "One or more validation errors occurred.", "errors": { "date": ["The Date field is required."] } }` | Falta el parámetro `date` |
| `500` | `{ "message": "Error inesperado al procesar la solicitud de disponibilidad." }` | Fallo interno |

---

### 9.3 Crear la cita

#### `POST /api/appointment`

**Autenticación:** Bearer token del paciente requerido

**Cuerpo de la solicitud:**
```json
{
  "availabilityCode": "ff001122-3344-5566-7788-990011223344",
  "consultationTypeCode": "22334455-6677-8899-aabb-223344556677"
}
```

| Campo | Requerido | Descripción |
|-------|-----------|-------------|
| `availabilityCode` | Sí | UUID del slot elegido en §9.2 |
| `consultationTypeCode` | Sí | UUID del tipo de consulta — ver nota §9.3.1 |

#### 9.3.1 Tipos de consulta

Los tipos de consulta identifican si la cita es **virtual** o **presencial**.

Obtenerlos con `GET /api/consultationtype` (público — sin token, ver §15).

**Respuesta `201 Created`:**
```json
{
  "appointmentCode": "33445566-7788-99aa-bbcc-334455667788",
  "patientCode": "11223344-5566-7788-99aa-bbccddeeff00",
  "patientNames": "Juan Carlos",
  "patientSurnames": "Pérez García",
  "doctorCode": "ddeeff00-1122-3344-5566-778899001122",
  "doctorNames": "Carlos Alberto",
  "doctorSurnames": "Mendoza Ríos",
  "specialtyName": "Cardiología",
  "consultationTypeName": "Virtual",
  "statusName": "PendientePago",
  "statusCode": "44556677-8899-aabb-ccdd-445566778899",
  "scheduledAt": "2026-06-18T09:00:00+00:00",
  "date": "2026-06-18",
  "time": "09:00",
  "createdAt": "2026-06-17T14:32:00+00:00"
}
```

La cita se crea con estado **`PendientePago`** y el slot queda bloqueado de inmediato.

**Errores posibles:**

| Estado | Cuerpo | Condición |
|--------|--------|-----------|
| `401` | Sin cuerpo | Token ausente o inválido |
| `403` | Sin cuerpo | El token no tiene rol `Patient` |
| `404` | `{ "message": "El horario de disponibilidad no fue encontrado." }` | El `availabilityCode` no existe o fue eliminado |
| `404` | `{ "message": "El tipo de consulta no fue encontrado." }` | El `consultationTypeCode` no existe o está inactivo |
| `404` | `{ "message": "El paciente no fue encontrado." }` | El paciente del token no está activo |
| `409` | `{ "message": "El horario ya no está disponible." }` | El slot fue reservado por otro paciente (condición de carrera) |
| `422` | `{ "message": "El horario seleccionado ya pasó." }` | La fecha del slot es pasada |
| `500` | `{ "message": "Error inesperado al procesar la solicitud de la cita.", "details": "..." }` | Fallo interno |

---

### 9.4 Confirmar el pago (simulado)

Transiciona la cita de `PendientePago` → `Confirmado`.

#### `PATCH /api/appointment/{code}/confirm-payment`

**Autenticación:** Bearer token del paciente requerido

**Parámetro de ruta:**

| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| `code` | UUID | `appointmentCode` obtenido en §9.3 |

**Cuerpo de la solicitud:** Ninguno

**Respuesta `204 No Content`:** Sin cuerpo.

> Este es un pago simulado — no hay integración con pasarela de pagos real. Llamar a este endpoint tras mostrar la pantalla de confirmación de pago al paciente.

**Errores posibles:**

| Estado | Cuerpo | Condición |
|--------|--------|-----------|
| `401` | Sin cuerpo | Token ausente o inválido |
| `403` | `{ "message": "No tiene permiso para realizar esta acción sobre la cita." }` | La cita no pertenece al paciente autenticado |
| `409` | `{ "message": "La transición de estado solicitada no es válida para el estado actual de la cita." }` | La cita no está en estado `PendientePago` |
| `500` | `{ "message": "Error inesperado al procesar la solicitud de la cita.", "details": "..." }` | Fallo interno |

---

### 9.5 Cancelar una cita

#### `PATCH /api/appointment/{code}/cancel`

**Autenticación:** Bearer token del paciente requerido

**Parámetro de ruta:**

| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| `code` | UUID | `appointmentCode` a cancelar |

**Cuerpo de la solicitud:** Ninguno

**Respuesta `204 No Content`:** Sin cuerpo.

Los pacientes pueden cancelar citas en estado `PendientePago` o `Confirmado`. La cancelación libera el slot de inmediato.

**Errores posibles:**

| Estado | Cuerpo | Condición |
|--------|--------|-----------|
| `401` | Sin cuerpo | Token ausente o inválido |
| `403` | `{ "message": "No tiene permiso para realizar esta acción sobre la cita." }` | La cita no pertenece al paciente autenticado |
| `409` | `{ "message": "La transición de estado solicitada no es válida para el estado actual de la cita." }` | La cita ya está en un estado terminal (Completado, Cancelado, NoAsistio) |
| `500` | `{ "message": "Error inesperado al procesar la solicitud de la cita.", "details": "..." }` | Fallo interno |

---

## 10. Citas del paciente

### 10.1 Listar mis citas

#### `GET /api/patient/appointments`

**Autenticación:** Bearer token del paciente requerido

**Query parameters:**

| Parámetro | Tipo | Valor por defecto | Descripción |
|-----------|------|-------------------|-------------|
| `page` | int | `1` | Número de página |
| `pageSize` | int | `10` | Elementos por página |

**Ejemplo de solicitud:**
```
GET /api/patient/appointments?page=1&pageSize=10
```

**Respuesta `200 OK`:**
```json
{
  "items": [
    {
      "appointmentCode": "33445566-7788-99aa-bbcc-334455667788",
      "patientCode": "11223344-5566-7788-99aa-bbccddeeff00",
      "patientNames": "Juan Carlos",
      "patientSurnames": "Pérez García",
      "doctorCode": "ddeeff00-1122-3344-5566-778899001122",
      "doctorNames": "Carlos Alberto",
      "doctorSurnames": "Mendoza Ríos",
      "specialtyName": "Cardiología",
      "consultationTypeName": "Virtual",
      "statusName": "Confirmado",
      "statusCode": "44556677-8899-aabb-ccdd-445566778899",
      "scheduledAt": "2026-06-18T09:00:00+00:00",
      "date": "2026-06-18",
      "time": "09:00",
      "createdAt": "2026-06-17T14:32:00+00:00"
    },
    {
      "appointmentCode": "55667788-99aa-bbcc-ddee-556677889900",
      "patientCode": "11223344-5566-7788-99aa-bbccddeeff00",
      "patientNames": "Juan Carlos",
      "patientSurnames": "Pérez García",
      "doctorCode": "eeff0011-2233-4455-6677-889900112233",
      "doctorNames": "Ana",
      "doctorSurnames": "Torres Vega",
      "specialtyName": "Cardiología",
      "consultationTypeName": "Presencial",
      "statusName": "Completado",
      "statusCode": "66778899-aabb-ccdd-eeff-667788990011",
      "scheduledAt": "2026-05-10T10:00:00+00:00",
      "date": "2026-05-10",
      "time": "10:00",
      "createdAt": "2026-05-08T09:15:00+00:00"
    }
  ],
  "total": 2,
  "page": 1,
  "pageSize": 10
}
```

Los resultados están ordenados por `scheduledAt` descendente (más reciente primero).

**Errores posibles:**

| Estado | Cuerpo | Condición |
|--------|--------|-----------|
| `401` | Sin cuerpo | Token ausente o inválido |
| `403` | Sin cuerpo | El token no tiene rol `Patient` |
| `500` | `{ "message": "Error inesperado al procesar la solicitud de la cita.", "details": "..." }` | Fallo interno |

---

### 10.2 Obtener detalle de una cita

#### `GET /api/appointment/{code}`

**Autenticación:** Bearer token del paciente requerido

**Parámetro de ruta:**

| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| `code` | UUID | `appointmentCode` de la cita |

**Ejemplo de solicitud:**
```
GET /api/appointment/33445566-7788-99aa-bbcc-334455667788
```

**Respuesta `200 OK`** — misma estructura que cada item de la lista en §10.1:
```json
{
  "appointmentCode": "33445566-7788-99aa-bbcc-334455667788",
  "patientCode": "11223344-5566-7788-99aa-bbccddeeff00",
  "patientNames": "Juan Carlos",
  "patientSurnames": "Pérez García",
  "doctorCode": "ddeeff00-1122-3344-5566-778899001122",
  "doctorNames": "Carlos Alberto",
  "doctorSurnames": "Mendoza Ríos",
  "specialtyName": "Cardiología",
  "consultationTypeName": "Virtual",
  "statusName": "Confirmado",
  "statusCode": "44556677-8899-aabb-ccdd-445566778899",
  "scheduledAt": "2026-06-18T09:00:00+00:00",
  "date": "2026-06-18",
  "time": "09:00",
  "createdAt": "2026-06-17T14:32:00+00:00"
}
```

**Errores posibles:**

| Estado | Cuerpo | Condición |
|--------|--------|-----------|
| `401` | Sin cuerpo | Token ausente o inválido |
| `403` | `{ "message": "No tiene permiso para realizar esta acción sobre la cita." }` | La cita no pertenece al paciente autenticado |
| `404` | `{ "message": "La cita no fue encontrada." }` | El código de cita no existe |
| `500` | `{ "message": "Error inesperado al procesar la solicitud de la cita.", "details": "..." }` | Fallo interno |

---

## 11. Historial médico — Diagnósticos

Los diagnósticos son creados por el médico después de una cita `Completada` y están vinculados al `appointmentCode`.

### `GET /api/patient/diagnostics`

**Autenticación:** Bearer token del paciente requerido

**Query parameters:**

| Parámetro | Tipo | Valor por defecto |
|-----------|------|-------------------|
| `page` | int | `1` |
| `pageSize` | int | `10` |

**Respuesta `200 OK`:**
```json
{
  "items": [
    {
      "diagnosticCode": "77889900-aabb-ccdd-eeff-778899001122",
      "appointmentCode": "33445566-7788-99aa-bbcc-334455667788",
      "patientCode": "11223344-5566-7788-99aa-bbccddeeff00",
      "statusCode": "88990011-bbcc-ddee-ff00-889900112233",
      "statusName": "Activo",
      "description": "Hipertensión arterial leve. Se recomienda control de sal y actividad física moderada.",
      "diagnosedAt": "2026-06-18",
      "notes": "Reposo relativo por 3 días. Control en 30 días.",
      "createdAt": "2026-06-18T10:30:00+00:00",
      "prescription": {
        "prescriptionCode": "99001122-ccdd-eeff-0011-990011223344",
        "statusCode": "aabb1122-ddee-ff00-1122-aabb11223344",
        "statusName": "Activo",
        "validUntil": "2026-07-18",
        "detailCount": 2
      }
    },
    {
      "diagnosticCode": "aabb1122-ccdd-eeff-0011-aabb11223344",
      "appointmentCode": "55667788-99aa-bbcc-ddee-556677889900",
      "patientCode": "11223344-5566-7788-99aa-bbccddeeff00",
      "statusCode": "88990011-bbcc-ddee-ff00-889900112233",
      "statusName": "Activo",
      "description": "Control de rutina. Paciente en buen estado general.",
      "diagnosedAt": "2026-05-10",
      "notes": null,
      "createdAt": "2026-05-10T10:45:00+00:00",
      "prescription": null
    }
  ],
  "totalCount": 2,
  "page": 1,
  "pageSize": 10,
  "totalPages": 1
}
```

**Errores posibles:**

| Estado | Cuerpo | Condición |
|--------|--------|-----------|
| `401` | Sin cuerpo | Token ausente o inválido |
| `403` | Sin cuerpo | El token no tiene rol `Patient` |
| `500` | `{ "message": "...", "details": "..." }` | Fallo interno |

> El campo `prescription` es `null` cuando el médico no ha emitido una receta para ese diagnóstico.  
> Cuando `prescription` está presente, usar su `prescriptionCode` para obtener el detalle completo (§12).

---

## 12. Historial médico — Recetas

Las recetas están vinculadas a un diagnóstico y contienen una o más líneas de medicamentos.

### `GET /api/prescription/patient/{code}`

**Autenticación:** Bearer token del paciente requerido

**Parámetro de ruta:**

| Parámetro | Tipo | Descripción |
|-----------|------|-------------|
| `code` | UUID | `prescriptionCode` obtenido del diagnóstico (§11) |

> Este endpoint es exclusivo para pacientes. Los clínicos (Doctor, Enfermero) usan `GET /api/prescription/{code}`.

**Respuesta `200 OK`:**
```json
{
  "prescriptionCode": "99001122-ccdd-eeff-0011-990011223344",
  "diagnosticCode": "77889900-aabb-ccdd-eeff-778899001122",
  "diagnosticDescription": "Hipertensión arterial leve. Se recomienda control de sal y actividad física moderada.",
  "patientCode": "11223344-5566-7788-99aa-bbccddeeff00",
  "statusName": "Activo",
  "statusCode": "aabb1122-ddee-ff00-1122-aabb11223344",
  "notes": "Tomar todos los medicamentos con comida.",
  "validUntil": "2026-07-18",
  "createdAt": "2026-06-18T10:45:00+00:00",
  "details": [
    {
      "prescriptionDetailCode": "bbcc2233-eeff-0011-2233-bbcc22334455",
      "medicationCode": "ccdd3344-ff00-1122-3344-ccdd33445566",
      "medicationName": "Enalapril",
      "dose": "10 mg",
      "administrationRouteCode": "ddee4455-0011-2233-4455-ddee44556677",
      "administrationRouteName": "Oral",
      "frequencyCode": "eeff5566-1122-3344-5566-eeff55667788",
      "frequencyDescription": "Cada 12 horas",
      "durationDays": 30,
      "instructions": "Tomar preferiblemente por la mañana."
    },
    {
      "prescriptionDetailCode": "ff006677-2233-4455-6677-ff0066778899",
      "medicationCode": "00117788-3344-5566-7788-001177889900",
      "medicationName": "Amlodipino",
      "dose": "5 mg",
      "administrationRouteCode": "ddee4455-0011-2233-4455-ddee44556677",
      "administrationRouteName": "Oral",
      "frequencyCode": "11228899-4455-6677-8899-112288990011",
      "frequencyDescription": "Una vez al día",
      "durationDays": 30,
      "instructions": null
    }
  ]
}
```

**Errores posibles:**

| Estado | Cuerpo | Condición |
|--------|--------|-----------|
| `401` | Sin cuerpo | Token ausente o inválido |
| `403` | `{ "message": "No tiene permiso para acceder a esta receta." }` | La receta no pertenece al paciente autenticado |
| `404` | `{ "message": "La receta no fue encontrada." }` | El código no existe o fue eliminado |
| `500` | `{ "message": "...", "details": "..." }` | Fallo interno |

### Estados posibles de la receta

| Estado | Significado para el paciente |
|--------|------------------------------|
| `Borrador` | El médico aún la está editando — no disponible aún |
| `Activo` | Firmada y válida — el paciente puede presentarla |
| `Suspendido` | Suspendida temporalmente por el médico |
| `Cancelado` | Anulada — no dispensable |
| `Dispensado` | Los medicamentos ya fueron entregados por enfermería |
| `Finalizado` | Dispensada y el periodo de validez venció |
| `Caducado` | Venció sin ser dispensada |

---

## 13. Perfil del paciente

### 13.1 Obtener perfil propio

#### `GET /api/patient/me`

**Autenticación:** Bearer token del paciente requerido

**Cuerpo de la solicitud:** Ninguno

**Respuesta `200 OK`:**
```json
{
  "patientCode": "11223344-5566-7788-99aa-bbccddeeff00",
  "personCode": "f6a7b8c9-d0e1-2345-fabc-456789012345",
  "medicalRecordNumber": "HC-0042",
  "isActive": true,
  "names": "Juan Carlos",
  "surnames": "Pérez García",
  "birthDate": "1990-04-15",
  "phone": "+51987654321",
  "alternativePhone": null,
  "email": "juan@example.com",
  "address": "Av. Lima 123, Miraflores",
  "emergencyContactName": "María Pérez",
  "emergencyContactPhone": "+51998877665",
  "allergies": [
    {
      "patientAllergyCode": "1122aabb-3344-5566-7788-1122aabb3344",
      "allergyCode": "2233bbcc-4455-6677-8899-2233bbcc4455",
      "allergyName": "Penicilina",
      "severityCode": "3344ccdd-5566-7788-99aa-3344ccdd5566",
      "severityName": "Alta",
      "notes": "Reacción anafiláctica reportada en 2018."
    }
  ]
}
```

**Errores posibles:**

| Estado | Cuerpo | Condición |
|--------|--------|-----------|
| `401` | Sin cuerpo | Token ausente o inválido |
| `403` | Sin cuerpo | El token no tiene rol `Patient` |
| `404` | `{ "message": "El paciente no fue encontrado o ya está inactivo." }` | Cuenta desactivada |
| `500` | `{ "message": "...", "details": "..." }` | Fallo interno |

---

### 13.2 Actualizar datos de contacto

#### `PATCH /api/patient/me`

**Autenticación:** Bearer token del paciente requerido

**Cuerpo de la solicitud:**
```json
{
  "phone": "+51987654321",
  "alternativePhone": "+51912345678",
  "address": "Av. Lima 456, Miraflores",
  "emergencyContactName": "María Pérez",
  "emergencyContactPhone": "+51998877665"
}
```

| Campo | Requerido | Restricciones |
|-------|-----------|---------------|
| `phone` | Sí | máx. 30 caracteres |
| `alternativePhone` | No | máx. 30 caracteres |
| `address` | No | string libre |
| `emergencyContactName` | No | máx. 200 caracteres |
| `emergencyContactPhone` | No | máx. 30 caracteres |

**Respuesta `204 No Content`:** Sin cuerpo.

**Errores posibles:**

| Estado | Cuerpo | Condición |
|--------|--------|-----------|
| `400` | `{ "title": "...", "errors": { ... } }` | Validación fallida |
| `401` | Sin cuerpo | Token ausente o inválido |
| `403` | Sin cuerpo | El token no tiene rol `Patient` |
| `404` | `{ "message": "El paciente no fue encontrado o ya está inactivo." }` | Cuenta desactivada |
| `500` | `{ "message": "...", "details": "..." }` | Fallo interno |

---

## 14. Máquina de estados de la cita

```
[Creación]
    │
    ▼
PendientePago ──[paciente confirma pago]──► Confirmado
    │                                           │
    │                                           ├──[médico completa]──► Completado
    │                                           │
    │                                           └──[admin registra inasistencia]──► NoAsistio
    │
    └──[paciente o admin cancela]──► Cancelado
                                    (desde PendientePago o Confirmado)
```

| Estado | Acciones disponibles para el paciente |
|--------|---------------------------------------|
| `PendientePago` | Confirmar pago (`§9.4`), Cancelar (`§9.5`) |
| `Confirmado` | Cancelar (`§9.5`) |
| `Completado` | Ver diagnóstico (`§11`) / Ver receta (`§12`) |
| `Cancelado` | Ninguna |
| `NoAsistio` | Ninguna |

---

## 15. Tipos de consulta

### `GET /api/consultationtype`

Endpoint dedicado que devuelve todos los tipos de consulta activos. Reemplaza el uso de `GET /api/lookups/appointments` para este propósito.

**Autenticación:** Ninguna (público)

**Respuesta `200 OK`:**
```json
[
  { "code": "22334455-6677-8899-aabb-223344556677", "name": "Virtual" },
  { "code": "33445566-7788-99aa-bbcc-334455667788", "name": "Presencial" }
]
```

**Errores posibles:**

| Estado | Cuerpo | Condición |
|--------|--------|-----------|
| `500` | `{ "message": "Error inesperado al procesar la solicitud." }` | Fallo interno |

> El endpoint anterior `GET /api/lookups/appointments` sigue disponible pero requiere token de paciente. Preferir `GET /api/consultationtype` por ser público y de menor alcance.

---

## 16. Implementaciones recientes

Los siguientes endpoints fueron añadidos para dar soporte completo a la aplicación móvil de pacientes.

### 16.1 Endpoint dedicado de tipos de consulta (público)

`GET /api/consultationtype` — nuevo endpoint público que devuelve los tipos de consulta activos. El flujo de reserva ya no necesita token para obtener este catálogo. Documentado en §15.

---

### 16.2 Acceso del paciente a sus propios diagnósticos

`GET /api/patient/diagnostics` — el `patientCode` se deriva automáticamente del claim `patient_code` del JWT. Documentado en §11.

---

### 16.3 Acceso del paciente a sus propias recetas

`GET /api/prescription/patient/{code}` — endpoint exclusivo para pacientes con validación de pertenencia. Retorna `403` si la receta no corresponde al paciente autenticado. Documentado en §12.

> `GET /api/prescription/{code}` sigue disponible solo para Doctor y Enfermero sin cambios.

---

### 16.4 Perfil propio del paciente

- `GET /api/patient/me` — perfil completo con alergias.
- `PATCH /api/patient/me` — actualiza teléfono, dirección y contacto de emergencia.

Documentado en §13.

---

### 16.5 Búsqueda de médicos por nombre

`GET /api/specialty/{code}/doctors?search=` — parámetro opcional que filtra por nombre o apellido del médico (case-insensitive). Cuando se omite, el comportamiento es el mismo que antes.

---

## 17. Resumen del flujo completo

```
── ONBOARDING ──────────────────────────────────────────────────
 1. [Público]  GET  /api/documenttype
 2. [Público]  GET  /api/sex
 3. [Público]  GET  /api/patient-auth/lookup?documentTypeCode=&documentNumber=
 4. [Público]  POST /api/patient-auth/register
    ─ o ─
    [Público]  POST /api/patient-auth/login

── DESCUBRIMIENTO ──────────────────────────────────────────────
 5. [Público]  GET  /api/specialties
 6. [Público]  GET  /api/specialty/{code}/doctors?search=

── RESERVA ─────────────────────────────────────────────────────
 7. [Público]  GET  /api/doctor/{code}/available-dates
 8. [Público]  GET  /api/doctor/{code}/available-slots?date=
 9. [Público]  GET  /api/consultationtype                   (tipos de consulta)
10. [Paciente] POST /api/appointment
11. [Paciente] PATCH /api/appointment/{code}/confirm-payment

── MIS CITAS ───────────────────────────────────────────────────
12. [Paciente] GET  /api/patient/appointments
13. [Paciente] GET  /api/appointment/{code}
14. [Paciente] PATCH /api/appointment/{code}/cancel

── HISTORIAL MÉDICO ────────────────────────────────────────────
15. [Paciente] GET  /api/patient/diagnostics
16. [Paciente] GET  /api/prescription/patient/{code}

── PERFIL ──────────────────────────────────────────────────────
17. [Paciente] GET  /api/patient/me
18. [Paciente] PATCH /api/patient/me

── SESIÓN ──────────────────────────────────────────────────────
19. [Paciente] POST /api/patient-auth/refresh
20. [Paciente] POST /api/patient-auth/logout
```
