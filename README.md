# ClinicaVitaliAPI
API RESTful para la gestión de pacientes, médicos y citas de la **Clínica Médica Vitali** (Curso IS052 - Análisis y diseño de archivos).

## Tecnologías utilizadas
- .NET 10 / ASP.NET Core Web API (Controladores)
- Persistencia dual configurable: **Archivos JSON** (`Data/`) y **MySQL** (`MySqlConnector`)
- Autenticación Básica (`Authorization: Basic`)
- Documentación OpenAPI / Swagger UI (`/swagger`)
- Pruebas unitarias con xUnit (`ClinicaVitali.Tests`)

## Configuración de Base de Datos (JSON / MySQL)
El proveedor de almacenamiento se configura en `ClinicaVitali/appsettings.json` mediante la propiedad `StorageProvider`:
- `"JSON"`: Almacena la información en `Data/pacientes.json`, `Data/medicos.json` y `Data/citas.json`.
- `"MySQL"`: Almacena la información en una base de datos MySQL.

### Pasos para usar MySQL
1. Ejecutar el script `ClinicaVitali/Database/clinica_vitali.sql` en MySQL Workbench para crear la base de datos `clinica_vitali` y sus tablas (`pacientes`, `medicos`, `citas_medicas`).
2. Configurar la cadena `MySqlConnection` en `ClinicaVitali/appsettings.json` con su usuario y contraseña local.
3. Establecer `"StorageProvider": "MySQL"` en `appsettings.json`.

## Autenticación
Todos los endpoints están protegidos mediante **Autenticación Básica** (configurada en `appsettings.json`):
- **Usuario:** `admin`
- **Contraseña:** `Vitali2026*`

## Endpoints principales

### Pacientes (`/api/pacientes`)
- `GET /api/pacientes` — Listar todos los pacientes
- `GET /api/pacientes/{id}` — Obtener paciente por ID
- `GET /api/pacientes/cedula/{cedula}` — Buscar paciente por cédula
- `POST /api/pacientes` — Registrar nuevo paciente
- `PUT /api/pacientes/{id}` — Actualización parcial (únicamente modifica campos no nulos)
- `DELETE /api/pacientes/{id}` — Eliminar paciente

### Médicos (`/api/medicos`)
- `GET /api/medicos` — Listar todos los médicos
- `GET /api/medicos/{id}` — Obtener médico por ID único
- `POST /api/medicos` — Registrar nuevo médico
- `PUT /api/medicos/{id}` — Actualización parcial (únicamente modifica campos no nulos)
- `DELETE /api/medicos/{id}` — Eliminar médico

### Citas Médicas (`/api/citas`)
- `GET /api/citas` — Listar todas las citas
- `GET /api/citas/{id}` — Obtener cita por ID único
- `POST /api/citas` — Programar nueva cita (valida existencia de paciente, médico activo y choque de horario)
- `PUT /api/citas/{id}` — Actualización parcial (únicamente modifica campos no nulos)
- `DELETE /api/citas/{id}` — Eliminar cita

## Ejecución y pruebas
1. Abrir `ClinicaVitali.slnx` en Visual Studio y presionar **F5** (Swagger UI disponible en `/swagger`).
2. Para ejecutar las pruebas unitarias: `dotnet test` (o desde *Prueba -> Ejecutar todas las pruebas* en Visual Studio).