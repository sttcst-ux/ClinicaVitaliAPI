using ClinicaVitali.DTOs;
using ClinicaVitali.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace ClinicaVitali.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class MedicosController : ControllerBase
    {
        private readonly IMedicoService _medicoService;

        public MedicosController(IMedicoService medicoService)
        {
            _medicoService = medicoService;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var medicos = await _medicoService.ObtenerTodosAsync();
            return Ok(medicos);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var medico = await _medicoService.ObtenerPorIdAsync(id);
            if (medico is null)
            {
                return NotFound(new { mensaje = $"No se encontró un médico con el ID {id}." });
            }

            return Ok(medico);
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] MedicoCreateDto dto)
        {
            var resultado = await _medicoService.CrearAsync(dto);
            if (!resultado.Exito)
            {
                return StatusCode(resultado.StatusCode, new { mensaje = resultado.Mensaje });
            }

            return CreatedAtAction(nameof(ObtenerPorId), new { id = resultado.Datos!.Id }, resultado.Datos);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] MedicoUpdateDto dto)
        {
            var resultado = await _medicoService.ActualizarAsync(id, dto);
            if (!resultado.Exito)
            {
                return StatusCode(resultado.StatusCode, new { mensaje = resultado.Mensaje });
            }

            return Ok(resultado.Datos);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var eliminado = await _medicoService.EliminarAsync(id);
            if (!eliminado)
            {
                return NotFound(new { mensaje = $"No se encontró un médico con el ID {id}." });
            }

            return Ok(new { mensaje = "Médico eliminado correctamente." });
        }
    }
}