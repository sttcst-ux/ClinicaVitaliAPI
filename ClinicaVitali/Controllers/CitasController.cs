using ClinicaVitali.DTOs;
using ClinicaVitali.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace ClinicaVitali.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class CitasController : ControllerBase
    {
        private readonly ICitaMedicaService _citaService;

        public CitasController(ICitaMedicaService citaService)
        {
            _citaService = citaService;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerTodas()
        {
            var citas = await _citaService.ObtenerTodosAsync();
            return Ok(citas);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var cita = await _citaService.ObtenerPorIdAsync(id);
            if (cita is null)
            {
                return NotFound(new { mensaje = $"No se encontró una cita médica con el ID {id}." });
            }

            return Ok(cita);
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] CitaMedicaCreateDto dto)
        {
            var resultado = await _citaService.CrearAsync(dto);
            if (!resultado.Exito)
            {
                return StatusCode(resultado.StatusCode, new { mensaje = resultado.Mensaje });
            }

            return CreatedAtAction(nameof(ObtenerPorId), new { id = resultado.Datos!.Id }, resultado.Datos);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] CitaMedicaUpdateDto dto)
        {
            var resultado = await _citaService.ActualizarAsync(id, dto);
            if (!resultado.Exito)
            {
                return StatusCode(resultado.StatusCode, new { mensaje = resultado.Mensaje });
            }

            return Ok(resultado.Datos);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var eliminado = await _citaService.EliminarAsync(id);
            if (!eliminado)
            {
                return NotFound(new { mensaje = $"No se encontró una cita médica con el ID {id}." });
            }

            return Ok(new { mensaje = "Cita médica eliminada correctamente." });
        }
    }
}