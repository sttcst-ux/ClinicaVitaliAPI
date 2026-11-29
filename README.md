# ClinicaVitaliAPI
API RESTful para la gestión de pacientes, médicos y citas de la **Clínica Médica Vitali** (Curso IS052 - Análisis y diseño de sistemas).

## Tecnologías utilizadas
- .NET / ASP.NET Core Web API (Controladores)
- Persistencia en archivos JSON (`Data/`)
- Autenticación Básica (`Authorization: Basic`)
- Documentación OpenAPI / Swagger UI (`/swagger`)
- Pruebas unitarias con xUnit (`ClinicaVitali.Tests`)

## Autenticación
Todos los endpoints requieren **Autenticación Básica** con credenciales configuradas en `appsettings.json`:
- **Usuario:** `admin`
- **Contraseña:** `Vitali2026*`

## Endpoints principales

### Pacientes (`/api/pacientes`)
- `GET /api/pacientes` — Listar todos los pacientes
- `GET /api/pacientes/{id}` — Obtener paciente por ID
- `GET /api/pacientes/cedula/{cedula}` — Buscar paciente por cédula
- `POST /api/pacientes` — Registrar nuevo paciente
- `PUT /api/pacientes/{id}` — Actualización parcial (solo modifica campos no nulos)
- `DELETE /api/pacientes/{id}` — Eliminar paciente

### Médicos (`/api/medicos`)
- `GET /api/medicos` — Listar todos los médicos
- `GET /api/medicos/{id}` — Obtener médico por ID único
- `POST /api/medicos` — Registrar nuevo médico
- `PUT /api/medicos/{id}` — Actualización parcial (solo modifica campos no nulos)
- `DELETE /api/medicos/{id}` — Eliminar médico

### Citas Médicas (`/api/citas`)
- `GET /api/citas` — Listar todas las citas
- `GET /api/citas/{id}` — Obtener cita por ID único
- `POST /api/citas` — Programar nueva cita (valida existencia de paciente, médico activo y disponibilidad)
- `PUT /api/citas/{id}` — Actualización parcial (solo modifica campos no nulos)
- `DELETE /api/citas/{id}` — Eliminar cita

## Ejecución y pruebas
1. Abrir `ClinicaVitali.slnx` en Visual Studio y presionar **F5** (Swagger UI disponible en `/swagger`).
2. Para ejecutar las pruebas unitarias: `dotnet test` (o desde *Prueba -> Ejecutar todas las pruebas* en Visual Studio).