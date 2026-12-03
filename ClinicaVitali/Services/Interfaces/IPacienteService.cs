using ClinicaVitali.DTOs;
using ClinicaVitali.Models;

namespace ClinicaVitali.Services.Interfaces
{
    public interface IPacienteService
    {
        Task<List<Paciente>> ObtenerTodosAsync();
        Task<Paciente?> ObtenerPorIdAsync(int id);
        Task<Paciente?> ObtenerPorCedulaAsync(string cedula);
        Task<ServiceResult<Paciente>> CrearAsync(PacienteCreateDto dto);
        Task<ServiceResult<Paciente>> ActualizarAsync(int id, PacienteUpdateDto dto);
        Task<bool> EliminarAsync(int id);
    }
}