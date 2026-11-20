using ClinicaVitali.DTOs;
using ClinicaVitali.Models;

namespace ClinicaVitali.Services.Interfaces
{
    public interface ICitaMedicaService
    {
        Task<List<CitaMedica>> ObtenerTodosAsync();
        Task<CitaMedica?> ObtenerPorIdAsync(int id);
        Task<ServiceResult<CitaMedica>> CrearAsync(CitaMedicaCreateDto dto);
        Task<ServiceResult<CitaMedica>> ActualizarAsync(int id, CitaMedicaUpdateDto dto);
        Task<bool> EliminarAsync(int id);
    }
}