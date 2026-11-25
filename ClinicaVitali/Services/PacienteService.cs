using ClinicaVitali.DTOs;
using ClinicaVitali.Models;
using ClinicaVitali.Services.Interfaces;

namespace ClinicaVitali.Services
{
    public class PacienteService : IPacienteService
    {
        private const string Archivo = "pacientes.json";
        private readonly IJsonStorageService _storage;

        public PacienteService(IJsonStorageService storage)
        {
            _storage = storage;
        }

        public async Task<List<Paciente>> ObtenerTodosAsync()
        {
            return await _storage.LeerAsync<Paciente>(Archivo);
        }

        public async Task<Paciente?> ObtenerPorIdAsync(int id)
        {
            var pacientes = await _storage.LeerAsync<Paciente>(Archivo);
            return pacientes.FirstOrDefault(p => p.Id == id);
        }

        public async Task<Paciente?> ObtenerPorCedulaAsync(string cedula)
        {
            var pacientes = await _storage.LeerAsync<Paciente>(Archivo);
            return pacientes.FirstOrDefault(p =>
                p.Cedula.Equals(cedula.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        public async Task<ServiceResult<Paciente>> CrearAsync(PacienteCreateDto dto)
        {
            var pacientes = await _storage.LeerAsync<Paciente>(Archivo);

            bool cedulaExiste = pacientes.Any(p =>
                p.Cedula.Equals(dto.Cedula.Trim(), StringComparison.OrdinalIgnoreCase));

            if (cedulaExiste)
            {
                return ServiceResult<Paciente>.Error(
                    $"Ya existe un paciente registrado con la cédula {dto.Cedula}.", 409);
            }

            int nuevoId = pacientes.Count > 0 ? pacientes.Max(p => p.Id) + 1 : 1;

            var nuevoPaciente = new Paciente
            {
                Id = nuevoId,
                Nombre = dto.Nombre.Trim(),
                Cedula = dto.Cedula.Trim(),
                FechaNacimiento = dto.FechaNacimiento,
                Genero = dto.Genero,
                Direccion = dto.Direccion.Trim(),
                Telefono = dto.Telefono.Trim(),
                Correo = dto.Correo.Trim(),
                EstadoClinico = dto.EstadoClinico.Trim(),
                FechaRegistro = DateTime.Now
            };

            pacientes.Add(nuevoPaciente);
            await _storage.GuardarAsync(Archivo, pacientes);

            return ServiceResult<Paciente>.Ok(nuevoPaciente, "Paciente registrado correctamente.", 201);
        }

        public async Task<ServiceResult<Paciente>> ActualizarAsync(int id, PacienteUpdateDto dto)
        {
            var pacientes = await _storage.LeerAsync<Paciente>(Archivo);
            var paciente = pacientes.FirstOrDefault(p => p.Id == id);

            if (paciente is null)
            {
                return ServiceResult<Paciente>.Error($"No se encontró un paciente con el ID {id}.", 404);
            }

            // Validar que si viene una nueva cédula, no pertenezca a otro paciente
            if (dto.Cedula is not null)
            {
                bool cedulaEnUso = pacientes.Any(p =>
                    p.Id != id &&
                    p.Cedula.Equals(dto.Cedula.Trim(), StringComparison.OrdinalIgnoreCase));

                if (cedulaEnUso)
                {
                    return ServiceResult<Paciente>.Error(
                        $"La cédula {dto.Cedula} ya está asignada a otro paciente.", 409);
                }

                paciente.Cedula = dto.Cedula.Trim();
            }

            // Modificar únicamente los valores que NO son nulos
            if (dto.Nombre is not null) paciente.Nombre = dto.Nombre.Trim();
            if (dto.FechaNacimiento is not null) paciente.FechaNacimiento = dto.FechaNacimiento.Value;
            if (dto.Genero is not null) paciente.Genero = dto.Genero;
            if (dto.Direccion is not null) paciente.Direccion = dto.Direccion.Trim();
            if (dto.Telefono is not null) paciente.Telefono = dto.Telefono.Trim();
            if (dto.Correo is not null) paciente.Correo = dto.Correo.Trim();
            if (dto.EstadoClinico is not null) paciente.EstadoClinico = dto.EstadoClinico.Trim();

            await _storage.GuardarAsync(Archivo, pacientes);

            return ServiceResult<Paciente>.Ok(paciente, "Paciente actualizado correctamente.");
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var pacientes = await _storage.LeerAsync<Paciente>(Archivo);
            var paciente = pacientes.FirstOrDefault(p => p.Id == id);

            if (paciente is null) return false;

            pacientes.Remove(paciente);
            await _storage.GuardarAsync(Archivo, pacientes);
            return true;
        }
    }
}