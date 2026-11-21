using ClinicaVitali.DTOs;
using ClinicaVitali.Models;
using ClinicaVitali.Services.Interfaces;

namespace ClinicaVitali.Services
{
    public class MedicoService : IMedicoService
    {
        private const string Archivo = "medicos.json";
        private readonly IJsonStorageService _storage;

        public MedicoService(IJsonStorageService storage)
        {
            _storage = storage;
        }

        public async Task<List<Medico>> ObtenerTodosAsync()
        {
            return await _storage.LeerAsync<Medico>(Archivo);
        }

        public async Task<Medico?> ObtenerPorIdAsync(int id)
        {
            var medicos = await _storage.LeerAsync<Medico>(Archivo);
            return medicos.FirstOrDefault(m => m.Id == id);
        }

        public async Task<ServiceResult<Medico>> CrearAsync(MedicoCreateDto dto)
        {
            var medicos = await _storage.LeerAsync<Medico>(Archivo);

            bool licenciaExiste = medicos.Any(m =>
                m.CedulaProfesional.Equals(dto.CedulaProfesional.Trim(), StringComparison.OrdinalIgnoreCase));

            if (licenciaExiste)
            {
                return ServiceResult<Medico>.Error(
                    $"Ya existe un médico con la cédula profesional {dto.CedulaProfesional}.", 409);
            }

            int nuevoId = medicos.Count > 0 ? medicos.Max(m => m.Id) + 1 : 1;

            var nuevoMedico = new Medico
            {
                Id = nuevoId,
                Nombre = dto.Nombre.Trim(),
                CedulaProfesional = dto.CedulaProfesional.Trim(),
                Especialidad = dto.Especialidad.Trim(),
                Telefono = dto.Telefono.Trim(),
                Correo = dto.Correo.Trim(),
                HorarioConsulta = dto.HorarioConsulta.Trim(),
                Estado = dto.Estado
            };

            medicos.Add(nuevoMedico);
            await _storage.GuardarAsync(Archivo, medicos);

            return ServiceResult<Medico>.Ok(nuevoMedico, "Médico registrado correctamente.", 201);
        }

        public async Task<ServiceResult<Medico>> ActualizarAsync(int id, MedicoUpdateDto dto)
        {
            var medicos = await _storage.LeerAsync<Medico>(Archivo);
            var medico = medicos.FirstOrDefault(m => m.Id == id);

            if (medico is null)
            {
                return ServiceResult<Medico>.Error($"No se encontró un médico con el ID {id}.", 404);
            }

            if (dto.CedulaProfesional is not null)
            {
                bool licenciaEnUso = medicos.Any(m =>
                    m.Id != id &&
                    m.CedulaProfesional.Equals(dto.CedulaProfesional.Trim(), StringComparison.OrdinalIgnoreCase));

                if (licenciaEnUso)
                {
                    return ServiceResult<Medico>.Error(
                        $"La cédula profesional {dto.CedulaProfesional} ya pertenece a otro médico.", 409);
                }

                medico.CedulaProfesional = dto.CedulaProfesional.Trim();
            }

            // Modificar únicamente los valores que NO son nulos
            if (dto.Nombre is not null) medico.Nombre = dto.Nombre.Trim();
            if (dto.Especialidad is not null) medico.Especialidad = dto.Especialidad.Trim();
            if (dto.Telefono is not null) medico.Telefono = dto.Telefono.Trim();
            if (dto.Correo is not null) medico.Correo = dto.Correo.Trim();
            if (dto.HorarioConsulta is not null) medico.HorarioConsulta = dto.HorarioConsulta.Trim();
            if (dto.Estado is not null) medico.Estado = dto.Estado;

            await _storage.GuardarAsync(Archivo, medicos);

            return ServiceResult<Medico>.Ok(medico, "Médico actualizado correctamente.");
        }

        public async Task<bool> EliminarAsync(int id)
        {
            var medicos = await _storage.LeerAsync<Medico>(Archivo);
            var medico = medicos.FirstOrDefault(m => m.Id == id);

            if (medico is null) return false;

            medicos.Remove(medico);
            await _storage.GuardarAsync(Archivo, medicos);
            return true;
        }
    }
}