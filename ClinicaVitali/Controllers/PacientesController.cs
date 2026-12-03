using ClinicaVitali.DTOs;
using ClinicaVitali.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace ClinicaVitali.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PacientesController : ControllerBase
    {
        private readonly IPacienteService _pacienteService;

        public PacientesController(IPacienteService pacienteService)
        {
            _pacienteService = pacienteService;
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerTodos()
        {
            var pacientes = await _pacienteService.ObtenerTodosAsync();
            return Ok(pacientes);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObtenerPorId(int id)
        {
            var paciente = await _pacienteService.ObtenerPorIdAsync(id);
            if (paciente is null)
            {
                return NotFound(new { mensaje = $"No se encontró un paciente con el ID {id}." });
            }

            return Ok(paciente);
        }

        [HttpGet("cedula/{cedula}")]
        public async Task<IActionResult> ObtenerPorCedula(string cedula)
        {
            var paciente = await _pacienteService.ObtenerPorCedulaAsync(cedula);
            if (paciente is null)
            {
                return NotFound(new { mensaje = $"No se encontró un paciente con la cédula {cedula}." });
            }

            return Ok(paciente);
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] PacienteCreateDto dto)
        {
            var resultado = await _pacienteService.CrearAsync(dto);
            if (!resultado.Exito)
            {
                return StatusCode(resultado.StatusCode, new { mensaje = resultado.Mensaje });
            }

            return CreatedAtAction(nameof(ObtenerPorId), new { id = resultado.Datos!.Id }, resultado.Datos);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Actualizar(int id, [FromBody] PacienteUpdateDto dto)
        {
            var resultado = await _pacienteService.ActualizarAsync(id, dto);
            if (!resultado.Exito)
            {
                return StatusCode(resultado.StatusCode, new { mensaje = resultado.Mensaje });
            }

            return Ok(resultado.Datos);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var eliminado = await _pacienteService.EliminarAsync(id);
            if (!eliminado)
            {
                return NotFound(new { mensaje = $"No se encontró un paciente con el ID {id}." });
            }

            return Ok(new { mensaje = "Paciente eliminado correctamente." });
        }
    }
}