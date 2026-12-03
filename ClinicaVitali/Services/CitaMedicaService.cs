using ClinicaVitali.DTOs;
using ClinicaVitali.Models;
using ClinicaVitali.Services.Interfaces;

namespace ClinicaVitali.Services
{
    public class CitaMedicaService : ICitaMedicaService
    {
        private const string ArchivoCitas = "citas.json";
        private const string ArchivoPacientes = "pacientes.json";
        private const string ArchivoMedicos = "medicos.json";

        private readonly IJsonStorageService _storage;

        public CitaMedicaService(IJsonStorageService storage)
        {
            _storage = storage;
        }

        public async Task<List<CitaMedica>> ObtenerTodosAsync()
        {
            return await _storage.LeerAsync<CitaMedica>(ArchivoCitas);
        }

        public async Task<CitaMedica?> ObtenerPorIdAsync(int id)
        {
            var citas = await _storage.LeerAsync<CitaMedica>(ArchivoCitas);
            return citas.FirstOrDefault(c => c.Id == id);
        }

        public async Task<ServiceResult<CitaMedica>> CrearAsync(CitaMedicaCreateDto dto)
        {
            var pacientes = await _storage.LeerAsync<Paciente>(ArchivoPacientes);
            if (!pacientes.Any(p => p.Id == dto.IdPaciente))
            {
                return ServiceResult<CitaMedica>.Error(
                    $"No existe un paciente con el ID {dto.IdPaciente}.", 404);
            }

            var medicos = await _storage.LeerAsync<Medico>(ArchivoMedicos);
            var medico = medicos.FirstOrDefault(m => m.Id == dto.IdMedico);
            if (medico is null)
            {
                return ServiceResult<CitaMedica>.Error(
                    $"No existe un médico con el ID {dto.IdMedico}.", 404);
            }

            if (medico.Estado == "Inactivo")
            {
                return ServiceResult<CitaMedica>.Error(
                    "No se puede agendar una cita con un médico inactivo.", 400);
            }

            var citas = await _storage.LeerAsync<CitaMedica>(ArchivoCitas);

            bool choqueHorario = citas.Any(c =>
                c.IdMedico == dto.IdMedico &&
                c.Fecha.Date == dto.Fecha.Date &&
                c.Hora == dto.Hora &&
                c.Estado != "Cancelada");

            if (choqueHorario)
            {
                return ServiceResult<CitaMedica>.Error(
                    "El médico ya tiene una cita programada en esa fecha y hora.", 409);
            }

            int nuevoId = citas.Count > 0 ? citas.Max(c => c.Id) + 1 : 1;

            var nuevaCita = new CitaMedica
            {
                Id = nuevoId,
                IdPaciente = dto.IdPaciente,
                IdMedico = dto.IdMedico,
                Fecha = dto.Fecha.Date,
                Hora = dto.Hora,
                Especialidad = dto.Especialidad.Trim(),
                Estado = dto.Estado
            };

            citas.Add(nuevaCita);
            await _storage.GuardarAsync(ArchivoCitas, citas);

            return ServiceResult<CitaMedica>.Ok(nuevaCita, "Cita médica registrada correctamente.", 201);
        }

        public async Task<ServiceResult<CitaMedica>> ActualizarAsync(int id, CitaMedicaUpdateDto dto)
        {
            var citas = await _storage.LeerAsync<CitaMedica>(ArchivoCitas);
            var cita = citas.FirstOrDefault(c => c.Id == id);

            if (cita is null)
            {
                return ServiceResult<CitaMedica>.Error($"No se encontró una cita médica con el ID {id}.", 404);
            }

            if (dto.IdPaciente is not null)
            {
                var pacientes = await _storage.LeerAsync<Paciente>(ArchivoPacientes);
                if (!pacientes.Any(p => p.Id == dto.IdPaciente.Value))
                {
                    return ServiceResult<CitaMedica>.Error(
                        $"No existe un paciente con el ID {dto.IdPaciente.Value}.", 404);
                }

                cita.IdPaciente = dto.IdPaciente.Value;
            }

            if (dto.IdMedico is not null)
            {
                var medicos = await _storage.LeerAsync<Medico>(ArchivoMedicos);
                var medico = medicos.FirstOrDefault(m => m.Id == dto.IdMedico.Value);
                if (medico is null)
                {
                    return ServiceResult<CitaMedica>.Error(
                        $"No existe un médico con el ID {dto.IdMedico.Value}.", 404);
                }

                if (medico.Estado == "Inactivo")
                {
                    return ServiceResult<CitaMedica>.Error(
                        "No se puede asignar la cita a un médico inactivo.", 400);
                }

                cita.IdMedico = dto.IdMedico.Value;
            }

            // Modificar únicamente los valores que NO son nulos
            if (dto.Fecha is not null) cita.Fecha = dto.Fecha.Value.Date;
            if (dto.Hora is not null) cita.Hora = dto.Hora;
            if (dto.Especialidad is not null) cita.Especialidad = dto.Especialidad.Trim();
            if (dto.Estado is not null) cita.Estado = dto.Estado;

            await _storage.GuardarAsync(ArchivoCitas, citas);

            return ServiceResult<CitaMedica>.Ok(cita, "Cita médica actualizada correctamente.");
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var citas = await _storage.LeerAsync<CitaMedica>(ArchivoCitas);
            var cita = citas.FirstOrDefault(c => c.Id == id);

            if (cita is null) return false;

            citas.Remove(cita);
            await _storage.GuardarAsync(ArchivoCitas, citas);
            return true;
        }
    }
}