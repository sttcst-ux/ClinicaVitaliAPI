using ClinicaVitali.DTOs;
using ClinicaVitali.Models;

namespace ClinicaVitali.Services.Interfaces
{
    public interface IMedicoService
    {
        Task<List<Medico>> ObtenerTodosAsync();
        Task<Medico?> ObtenerPorIdAsync(int id);
        Task<ServiceResult<Medico>> CrearAsync(MedicoCreateDto dto);
        Task<ServiceResult<Medico>> ActualizarAsync(int id, MedicoUpdateDto dto);
        Task<bool> EliminarAsync(int id);
    }
}